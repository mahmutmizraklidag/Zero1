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
    [Route("Admin/References")]
    public class ReferencesController : Controller
    {
        private readonly DatabaseContext _context;

        public ReferencesController(DatabaseContext context)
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
            var references = await _context.Set<References>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_ReferencesTablePartial", references);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            References model;

            if (id == null || id == 0)
            {
                model = new References();
            }
            else
            {
                model = await _context.Set<References>().FindAsync(id.Value);
                if (model == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");
            }

            return PartialView("_ReferencesFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(References model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            References entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new References();
                _context.Set<References>().Add(entity);
            }
            else
            {
                entity = await _context.Set<References>().FindAsync(model.Id);
                if (entity == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kayıt bulunamadı."
                    });
                }
            }

            entity.Name = model.Name?.Trim();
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
                message = isNew ? "Referans başarıyla eklendi." : "Referans başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<References>().FindAsync(id);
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

            _context.Set<References>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Referans başarıyla silindi."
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