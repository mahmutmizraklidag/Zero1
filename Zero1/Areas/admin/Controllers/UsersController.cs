using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Zero1.Data;
using Zero1.Entities;

namespace Zero1.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin/Users")]
    public class UsersController : Controller
    {
        private readonly DatabaseContext _context;

        public UsersController(DatabaseContext context)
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
            var items = await _context.Set<User>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_UserTablePartial", items);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            User model;

            if (id == null || id == 0)
            {
                model = new User();
            }
            else
            {
                model = await _context.Set<User>().FindAsync(id.Value);
                if (model == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");
            }

            return PartialView("_UserFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(User model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            User entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new User();
                _context.Set<User>().Add(entity);
            }
            else
            {
                entity = await _context.Set<User>().FindAsync(model.Id);
                if (entity == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kayıt bulunamadı."
                    });
                }
            }

            entity.Username = model.Username?.Trim();
            entity.password = model.password?.Trim();

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Kullanıcı başarıyla eklendi." : "Kullanıcı başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<User>().FindAsync(id);
            if (entity == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kayıt bulunamadı."
                });
            }

            _context.Set<User>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Kullanıcı başarıyla silindi."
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