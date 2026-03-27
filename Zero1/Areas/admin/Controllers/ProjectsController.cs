using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using Zero1.Data;
using Zero1.Entities;
using Zero1.Models.Admin;
using Zero1.Utils;

namespace Zero1.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin/Projects")]
    public class ProjectsController : Controller
    {
        private readonly DatabaseContext _context;

        public ProjectsController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            var items = await _context.Set<Project>()
                .Include(x => x.ProjectPhotos)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_ProjectTablePartial", items);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            ProjectAdminFormViewModel model;

            if (id == null || id == 0)
            {
                model = new ProjectAdminFormViewModel();
            }
            else
            {
                var entity = await _context.Set<Project>()
                    .Include(x => x.ProjectPhotos)
                    .FirstOrDefaultAsync(x => x.Id == id.Value);

                if (entity == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");

                model = new ProjectAdminFormViewModel
                {
                    Id = entity.Id,
                    Title = entity.Title,
                    Description = entity.Description,
                    ExistingMainImage = entity.Image,
                    Slug = entity.Slug,
                    Keywords = entity.Keywords,
                    MetaDescription = entity.MetaDescription,
                    MetaTitle = entity.MetaTitle,
                    Language = entity.Language,
                    ExistingPhotos = entity.ProjectPhotos?
                        .OrderByDescending(x => x.Id)
                        .Select(x => new ProjectExistingPhotoItemViewModel
                        {
                            Id = x.Id,
                            Image = x.Image,
                            Language = x.Language
                        })
                        .ToList() ?? new List<ProjectExistingPhotoItemViewModel>()
                };
            }

            return PartialView("_ProjectFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ProjectAdminFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            Project entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new Project();
                _context.Set<Project>().Add(entity);
            }
            else
            {
                entity = await _context.Set<Project>()
                    .Include(x => x.ProjectPhotos)
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (entity == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kayıt bulunamadı."
                    });
                }
            }

            entity.Title = model.Title?.Trim();
            entity.Description = model.Description?.Trim();
            entity.Keywords = model.Keywords?.Trim();
            entity.MetaDescription = model.MetaDescription?.Trim();
            entity.MetaTitle = model.MetaTitle?.Trim();
            entity.Language = model.Language;
            entity.Slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Title)
                : GenerateSlug(model.Slug);

            if (model.MainImageFile != null && model.MainImageFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(entity.Image))
                {
                    FileHelper.DeleteFile(entity.Image);
                }

                entity.Image = await FileHelper.FileLoaderAsync(model.MainImageFile);
            }

            await _context.SaveChangesAsync();

            if (!isNew)
            {
                var existingPhotoMap = entity.ProjectPhotos?
                    .ToDictionary(x => x.Id, x => x) ?? new Dictionary<int, ProjectPhoto>();

                if (model.ExistingPhotos != null && model.ExistingPhotos.Any())
                {
                    foreach (var item in model.ExistingPhotos)
                    {
                        if (!existingPhotoMap.TryGetValue(item.Id, out var photoEntity))
                            continue;

                        if (item.IsDeleted)
                        {
                            if (!string.IsNullOrWhiteSpace(photoEntity.Image))
                            {
                                FileHelper.DeleteFile(photoEntity.Image);
                            }

                            _context.Set<ProjectPhoto>().Remove(photoEntity);
                            continue;
                        }

                        photoEntity.Language = item.Language;

                        if (item.ReplaceFile != null && item.ReplaceFile.Length > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(photoEntity.Image))
                            {
                                FileHelper.DeleteFile(photoEntity.Image);
                            }

                            photoEntity.Image = await FileHelper.FileLoaderAsync(item.ReplaceFile);
                        }
                    }
                }
            }

            if (model.NewGalleryFiles != null && model.NewGalleryFiles.Any())
            {
                for (int i = 0; i < model.NewGalleryFiles.Count; i++)
                {
                    var file = model.NewGalleryFiles[i];
                    if (file == null || file.Length == 0)
                        continue;

                    var lang = entity.Language;

                    if (model.NewGalleryLanguages != null &&
                        model.NewGalleryLanguages.Count > i &&
                        model.NewGalleryLanguages[i].HasValue)
                    {
                        lang = model.NewGalleryLanguages[i]!.Value;
                    }

                    var fileName = await FileHelper.FileLoaderAsync(file, "/wwwroot/img/project-photos/");

                    var photo = new ProjectPhoto
                    {
                        Image = fileName,
                        Language = lang,
                        ProjectId = entity.Id
                    };

                    _context.Set<ProjectPhoto>().Add(photo);
                }
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Proje başarıyla eklendi." : "Proje başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<Project>()
                .Include(x => x.ProjectPhotos)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kayıt bulunamadı."
                });
            }

            if (!string.IsNullOrWhiteSpace(entity.Image))
            {
                FileHelper.DeleteFile(entity.Image, "/wwwroot/img/projects/");
            }

            if (entity.ProjectPhotos != null && entity.ProjectPhotos.Any())
            {
                foreach (var photo in entity.ProjectPhotos)
                {
                    if (!string.IsNullOrWhiteSpace(photo.Image))
                    {
                        FileHelper.DeleteFile(photo.Image, "/wwwroot/img/project-photos/");
                    }
                }

                _context.Set<ProjectPhoto>().RemoveRange(entity.ProjectPhotos);
            }

            _context.Set<Project>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Proje başarıyla silindi."
            });
        }

        private string GetModelStateErrors(ModelStateDictionary modelState)
        {
            var errors = modelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Geçersiz alan." : e.ErrorMessage)
                .Distinct()
                .ToList();

            return errors.Any()
                ? string.Join("<br>", errors)
                : "Form gönderimi başarısız oldu.";
        }

        private string GenerateSlug(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Trim().ToLower(new CultureInfo("tr-TR"));

            text = text
                .Replace("ı", "i")
                .Replace("ğ", "g")
                .Replace("ü", "u")
                .Replace("ş", "s")
                .Replace("ö", "o")
                .Replace("ç", "c");

            var sb = new StringBuilder();

            foreach (var ch in text)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(ch);
                }
                else if (char.IsWhiteSpace(ch) || ch == '-' || ch == '_' || ch == '/')
                {
                    sb.Append('-');
                }
            }

            var result = sb.ToString();

            while (result.Contains("--"))
                result = result.Replace("--", "-");

            return result.Trim('-');
        }
    }
}