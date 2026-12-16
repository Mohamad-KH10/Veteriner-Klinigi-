using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public class Klinik
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Ad { get; set; } = "Veteriner Kliniği";
    [StringLength(250)] public string? Adres { get; set; } = "";
    [StringLength(30)] public string? Telefon { get; set; } = "";
    [EmailAddress, StringLength(254)] public string? Eposta { get; set; } = "";
}
public class KlinikSaat
{
    public int Id { get; set; }
    public int Gun { get; set; } // DayOfWeek: Pazar=0
    public TimeOnly Baslangic { get; set; } = new(9, 0);
    public TimeOnly Bitis { get; set; } = new(18, 0);
    public bool AcikMi { get; set; }
}
public class Hekim
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public IdentityUser User { get; set; } = null!;
    [Required, StringLength(100)] public string AdSoyad { get; set; } = "";
    [Required, StringLength(150)] public string Uzmanlik { get; set; } = "";
    public bool AktifMi { get; set; } = true;
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<HekimSaat> Saatler { get; set; } = new List<HekimSaat>();
}
public class HekimSaat
{
    public int Id { get; set; }
    public int HekimId { get; set; }
    public Hekim Hekim { get; set; } = null!;
    public int Gun { get; set; }
    public TimeOnly Baslangic { get; set; } = new(9, 0);
    public TimeOnly Bitis { get; set; } = new(18, 0);
    public bool AcikMi { get; set; }
}
public class AsiKaydi
{
    public int Id { get; set; }
    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;
    [Required, StringLength(100)] public string AsiAdi { get; set; } = "";
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDoz { get; set; }
}
public enum RandevuDurumu { Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi }
public class Randevu
{
    public int Id { get; set; }
    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;
    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; } = null!;
    public int HekimId { get; set; }
    public Hekim Hekim { get; set; } = null!;
    public DateTime Baslangic { get; set; } // Türkiye yerel saati
    public DateTime Bitis { get; set; }
    public int Sure { get; set; }
    public decimal Ucret { get; set; }
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
    [StringLength(2000)] public string MuayeneNotu { get; set; } = "";
}
