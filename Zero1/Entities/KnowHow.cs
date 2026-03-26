using System.ComponentModel.DataAnnotations;

namespace Zero1.Entities
{
    public class KnowHow
    {
        public int Id { get; set; }
        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Bu alan zorunludur, Boş geçilemez.")]
        public string Title { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}
