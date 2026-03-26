using System.ComponentModel.DataAnnotations;

namespace Zero1.Entities
{
    public class References
    {
        public int Id { get; set; }
        [Display(Name = "Firma Adı")]
        public string Name { get; set; }
        [Display(Name = "Resim")]
        public string? Image { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}
