using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string HizmetAdi { get; set; } = "";

        [Range(1, 1440)]
        public int Sure { get; set; }

        [Range(typeof(decimal), "0", "1000000")]
        public decimal Ucret { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; } = "";

        public bool AktifMi { get; set; } = true;
    }
}