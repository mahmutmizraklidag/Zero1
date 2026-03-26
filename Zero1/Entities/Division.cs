using System.ComponentModel.DataAnnotations;

namespace Zero1.Entities
{
    public class Division
    {
        public int Id { get; set; }
        [Display(Name = "Division Adı")]
        [Required(ErrorMessage = "Bu alan zorunludur, Boş geçilemez.")]
        public string Title { get; set; }
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
        [Display(Name = "Kısa Açıklama")]
        public string? ShortDescription { get; set; }
        [Display(Name = "Resim")]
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
    }
}
