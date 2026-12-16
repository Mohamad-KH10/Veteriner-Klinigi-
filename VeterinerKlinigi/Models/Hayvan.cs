using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Hayvan
    {
        public int Id { get; set; }
        [Required] public string SahipId { get; set; } = "";
        public Microsoft.AspNetCore.Identity.IdentityUser Sahip { get; set; } = null!;

        [Required(ErrorMessage = "Hayvan adı boş bırakılamaz.")]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string Breed { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string Species { get; set; } = string.Empty;        
        public DateTime BirthDate { get; set; }

        [Range(0.01, 1000, ErrorMessage = "Geçersiz kilo.")]
        public double Weight { get; set; }

    }
}
