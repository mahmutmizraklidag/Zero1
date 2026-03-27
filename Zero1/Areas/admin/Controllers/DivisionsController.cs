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
    [Route("Admin/Divisions")]
    public class DivisionsController : Controller
    {
        private readonly DatabaseContext _context;

        public DivisionsController(DatabaseContext context)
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
            var items = await _context.Set<Division>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_DivisionTablePartial", items);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            Division model;

            if (id == null || id == 0)
            {
                model = new Division();
            }
            else
            {
                model = await _context.Set<Division>().FindAsync(id.Value);
                if (model == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");
            }

            return PartialView("_DivisionFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Division model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            Division entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new Division();
                _context.Set<Division>().Add(entity);
            }
            else
            {
                entity = await _context.Set<Division>().FindAsync(model.Id);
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
            entity.ShortDescription = model.ShortDescription?.Trim();
            entity.Description = model.Description?.Trim();
            entity.Slug = model.Slug?.Trim();
            entity.Keywords = model.Keywords?.Trim();
            entity.MetaDescription = model.MetaDescription?.Trim();
            entity.MetaTitle = model.MetaTitle?.Trim();
            entity.Language = model.Language;

            if (imageFile != null && imageFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(entity.Image))
                {
                    FileHelper.DeleteFile(entity.Image, "/wwwroot/img/division/");
                }

                entity.Image = await FileHelper.FileLoaderAsync(imageFile, "/wwwroot/img/division/");
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Division kaydı başarıyla eklendi." : "Division kaydı başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<Division>().FindAsync(id);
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
                FileHelper.DeleteFile(entity.Image, "/wwwroot/img/division/");
            }

            _context.Set<Division>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Division kaydı başarıyla silindi."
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