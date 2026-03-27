using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Zero1.Entities;

namespace Zero1.Models.Admin
{
    public class SiteSettingAdminFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Display(Name = "E-Posta")]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Harita Linki")]
        public string? MapLink { get; set; }

        [Display(Name = "Facebook")]
        public string? Facebook { get; set; }

        [Display(Name = "Instagram")]
        public string? Instagram { get; set; }

        [Display(Name = "Twitter")]
        public string? Twitter { get; set; }

        [Display(Name = "LinkedIn")]
        public string? LinkedIn { get; set; }

        [Display(Name = "YouTube")]
        public string? YouTube { get; set; }

        [Display(Name = "YouTube Tanıtım Videosu")]
        public string? YouTubeLink { get; set; }

        public string? ExistingLogo { get; set; }
        public string? ExistingBannerImage { get; set; }

        [Display(Name = "Logo")]
        public IFormFile? LogoFile { get; set; }

        [Display(Name = "Banner Resmi")]
        public IFormFile? BannerImageFile { get; set; }

        [Display(Name = "SMTP Sunucusu")]
        public string? SmtpServer { get; set; }

        [Display(Name = "SMTP Portu")]
        public int? SmtpPort { get; set; }

        [Display(Name = "SMTP Gönderen Mail")]
        public string? SmtpEmail { get; set; }

        [Display(Name = "Mail Şifresi")]
        public string? EmailPassword { get; set; }

        [Display(Name = "Meta-Keywords")]
        public string? Keywords { get; set; }

        [Display(Name = "Meta-Description")]
        public string? MetaDescription { get; set; }

        [Display(Name = "Meta-Title")]
        public string? MetaTitle { get; set; }

        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}