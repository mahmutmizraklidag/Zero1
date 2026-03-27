using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Zero1.Data;
using Zero1.Entities;

namespace Zero1.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin/KnowHow")]
    public class KnowHowController : Controller
    {
        private readonly DatabaseContext _context;

        public KnowHowController(DatabaseContext context)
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
            var items = await _context.Set<KnowHow>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_KnowHowTablePartial", items);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            KnowHow model;

            if (id == null || id == 0)
            {
                model = new KnowHow();
            }
            else
            {
                model = await _context.Set<KnowHow>().FindAsync(id.Value);
                if (model == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");
            }

            return PartialView("_KnowHowFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(KnowHow model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            KnowHow entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new KnowHow();
                _context.Set<KnowHow>().Add(entity);
            }
            else
            {
                entity = await _context.Set<KnowHow>().FindAsync(model.Id);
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
            entity.Language = model.Language;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Kayıt başarıyla eklendi." : "Kayıt başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<KnowHow>().FindAsync(id);
            if (entity == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kayıt bulunamadı."
                });
            }

            _context.Set<KnowHow>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Kayıt başarıyla silindi."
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