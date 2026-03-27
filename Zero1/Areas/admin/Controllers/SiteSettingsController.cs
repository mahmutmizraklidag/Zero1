using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Zero1.Data;
using Zero1.Entities;
using Zero1.Models.Admin;
using Zero1.Utils;

namespace Zero1.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin/SiteSettings")]
    public class SiteSettingsController : Controller
    {
        private readonly DatabaseContext _context;

        public SiteSettingsController(DatabaseContext context)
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
            var items = await _context.Set<SiteSetting>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return PartialView("_SiteSettingTablePartial", items);
        }

        [HttpGet("Form")]
        [HttpGet("Form/{id:int}")]
        public async Task<IActionResult> Form(int? id)
        {
            SiteSettingAdminFormViewModel model;

            if (id == null || id == 0)
            {
                model = new SiteSettingAdminFormViewModel();
            }
            else
            {
                var entity = await _context.Set<SiteSetting>().FindAsync(id.Value);
                if (entity == null)
                    return Content("<div class='message-alert error'>Kayıt bulunamadı.</div>");

                model = new SiteSettingAdminFormViewModel
                {
                    Id = entity.Id,
                    Phone = entity.Phone,
                    Email = entity.Email,
                    Address = entity.Address,
                    MapLink = entity.mapLink,
                    Facebook = entity.Facebook,
                    Instagram = entity.Instagram,
                    Twitter = entity.Twitter,
                    LinkedIn = entity.LinkedIn,
                    YouTube = entity.YouTube,
                    YouTubeLink = entity.YouTubeLink,
                    ExistingLogo = entity.Logo,
                    ExistingBannerImage = entity.BannerImage,
                    SmtpServer = entity.SmtpServer,
                    SmtpPort = entity.SmtpPort,
                    SmtpEmail = entity.SmtpEmail,
                    EmailPassword = entity.EmailPassword,
                    Keywords = entity.Keywords,
                    MetaDescription = entity.MetaDescription,
                    MetaTitle = entity.MetaTitle,
                    Language = entity.Language
                };
            }

            return PartialView("_SiteSettingFormPartial", model);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SiteSettingAdminFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = GetModelStateErrors(ModelState)
                });
            }

            SiteSetting entity;
            bool isNew = model.Id == 0;

            if (isNew)
            {
                entity = new SiteSetting();
                _context.Set<SiteSetting>().Add(entity);
            }
            else
            {
                entity = await _context.Set<SiteSetting>().FindAsync(model.Id);
                if (entity == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kayıt bulunamadı."
                    });
                }
            }

            entity.Phone = model.Phone?.Trim();
            entity.Email = model.Email?.Trim();
            entity.Address = model.Address?.Trim();
            entity.mapLink = model.MapLink?.Trim();
            entity.Facebook = model.Facebook?.Trim();
            entity.Instagram = model.Instagram?.Trim();
            entity.Twitter = model.Twitter?.Trim();
            entity.LinkedIn = model.LinkedIn?.Trim();
            entity.YouTube = model.YouTube?.Trim();
            entity.YouTubeLink = model.YouTubeLink?.Trim();
            entity.SmtpServer = model.SmtpServer?.Trim();
            entity.SmtpPort = model.SmtpPort;
            entity.SmtpEmail = model.SmtpEmail?.Trim();
            entity.EmailPassword = model.EmailPassword?.Trim();
            entity.Keywords = model.Keywords?.Trim();
            entity.MetaDescription = model.MetaDescription?.Trim();
            entity.MetaTitle = model.MetaTitle?.Trim();
            entity.Language = model.Language;

            if (model.LogoFile != null && model.LogoFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(entity.Logo))
                {
                    FileHelper.DeleteFile(entity.Logo);
                }

                entity.Logo = await FileHelper.FileLoaderAsync(model.LogoFile);
            }

            if (model.BannerImageFile != null && model.BannerImageFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(entity.BannerImage))
                {
                    FileHelper.DeleteFile(entity.BannerImage);
                }

                entity.BannerImage = await FileHelper.FileLoaderAsync(model.BannerImageFile);
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = isNew ? "Site ayarı başarıyla eklendi." : "Site ayarı başarıyla güncellendi."
            });
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Set<SiteSetting>().FindAsync(id);
            if (entity == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kayıt bulunamadı."
                });
            }

            if (!string.IsNullOrWhiteSpace(entity.Logo))
            {
                FileHelper.DeleteFile(entity.Logo);
            }

            if (!string.IsNullOrWhiteSpace(entity.BannerImage))
            {
                FileHelper.DeleteFile(entity.BannerImage);
            }

            _context.Set<SiteSetting>().Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Site ayarı başarıyla silindi."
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