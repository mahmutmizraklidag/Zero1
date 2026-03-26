using System.ComponentModel.DataAnnotations;

namespace Zero1.Entities
{
    public class ProjectPhoto
    {
        public int Id { get; set; }
        [Display(Name = "Proje Resmi")]
        public string? Image { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
        [Required(ErrorMessage = "Lütfen uygun bir proje seçiniz.")]
        public int? ProjectId { get; set; }
        [Display(Name = "Proje")]
        public virtual Project? Project { get; set; }
    }
}
