using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Zero1.Entities;

namespace Zero1.Models.Admin
{
    public class ProjectAdminFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Proje Adı")]
        [Required(ErrorMessage = "Bu alan zorunludur, Boş geçilemez.")]
        public string Title { get; set; }

        [Display(Name = "Proje Açıklaması")]
        public string? Description { get; set; }

        public string? ExistingMainImage { get; set; }

        [Display(Name = "Slug")]
        public string? Slug { get; set; }

        [Display(Name = "Meta-Keywords")]
        public string? Keywords { get; set; }

        [Display(Name = "Meta-Description")]
        public string? MetaDescription { get; set; }

        [Display(Name = "Meta-Title")]
        public string? MetaTitle { get; set; }

        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }

        [Display(Name = "Proje Resmi")]
        public IFormFile? MainImageFile { get; set; }

        public List<ProjectExistingPhotoItemViewModel> ExistingPhotos { get; set; } = new();

        public List<IFormFile>? NewGalleryFiles { get; set; } = new();

        public List<Language?>? NewGalleryLanguages { get; set; } = new();
    }

    public class ProjectExistingPhotoItemViewModel
    {
        public int Id { get; set; }
        public string? Image { get; set; }
        public Language Language { get; set; }
        public bool IsDeleted { get; set; }
        public IFormFile? ReplaceFile { get; set; }
    }
}