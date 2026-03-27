using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Zero1.Data;
using Zero1.Entities;
using Zero1.Utils;

namespace Zero1.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin/About")]
    public class AboutController : Controller
    {
        private readonly DatabaseContext _context;

        public AboutController(DatabaseContext context)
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
            var abouts = await _context.Set<About>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_AboutTablePartial", abouts);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            About model;

            if (id == null || id == 0)
            {
                model = new About();
            }
            else
            {
                model = await _context.Set<About>().FindAsync(id.Value);
                if (model == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");
            }

            return PartialView("_AboutFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(About model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            About entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new About();
                _context.Set<About>().Add(entity);
            }
            else
            {
                entity = await _context.Set<About>().FindAsync(model.Id);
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

            if (imageFile != null && imageFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(entity.Image))
                {
                    FileHelper.DeleteFile(entity.Image);
                }

                entity.Image = await FileHelper.FileLoaderAsync(imageFile);
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Hakkımızda kaydı başarıyla eklendi." : "Hakkımızda kaydı başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<About>().FindAsync(id);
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
                FileHelper.DeleteFile(entity.Image);
            }

            _context.Set<About>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Hakkımızda kaydı başarıyla silindi."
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
    }
}