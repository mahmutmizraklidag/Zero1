using System.ComponentModel.DataAnnotations;

namespace Zero1.Entities
{
    public class Project
    {
        public int Id { get; set; }
        [Display(Name = "Proje Adı")]
        [Required(ErrorMessage = "Bu alan zorunludur, Boş geçilemez.")]
        public string Title { get; set; }
        [Display(Name = "Proje Açıklaması")]
        public string? Description { get; set; }
        [Display(Name = "Proje Resmi")]
        public string? Image { get; set; }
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
        public virtual ICollection<ProjectPhoto>? ProjectPhotos { get; set; }
        public Project()
        {
            ProjectPhotos = new List<ProjectPhoto>();
        }
    }
}
