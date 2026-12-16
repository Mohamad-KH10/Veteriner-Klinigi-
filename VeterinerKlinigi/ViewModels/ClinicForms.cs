using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace VeterinerKlinigi.ViewModels;

public class HayvanForm
{
    public int Id { get; set; }
    [Required, StringLength(50, MinimumLength = 2), Display(Name="Hayvan Adı")] public string Name { get; set; } = "";
    [Required, StringLength(50), Display(Name="Tür")] public string Species { get; set; } = "";
    [Required, StringLength(100), Display(Name="Irk")] public string Breed { get; set; } = "";
    [DataType(DataType.Date), Display(Name="Doğum Tarihi")] public DateTime BirthDate { get; set; } = DateTime.Today;
    [Range(0.01, 1000), Display(Name="Kilo (kg)")] public double Weight { get; set; }
}
public class AsiForm
{
    public int Id { get; set; }
    [Range(1, int.MaxValue), Display(Name="Evcil Hayvan")] public int HayvanId { get; set; }
    [Required, StringLength(100), Display(Name="Aşı Adı")] public string AsiAdi { get; set; } = "";
    [DataType(DataType.Date), Display(Name="Yapıldığı Tarih")] public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [DataType(DataType.Date), Display(Name="Sonraki Doz")] public DateOnly? SonrakiDoz { get; set; }
}
public class RandevuForm
{
    public int Id { get; set; }
    [Range(1, int.MaxValue), Display(Name="Evcil Hayvan")] public int HayvanId { get; set; }
    [Range(1, int.MaxValue), Display(Name="Hizmet")] public int HizmetId { get; set; }
    [Range(1, int.MaxValue), Display(Name="Veteriner Hekim")] public int HekimId { get; set; }
    [BindRequired, JsonRequired, DataType(DataType.Date), Display(Name="Tarih")] public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
    [BindRequired, JsonRequired, DataType(DataType.Time), Display(Name="Saat")] public TimeOnly Saat { get; set; } = new(10, 0);
}
public class HekimForm
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Ad Soyad")] public string AdSoyad { get; set; } = "";
    [Required, StringLength(150), Display(Name="Uzmanlık")] public string Uzmanlik { get; set; } = "";
    [EmailAddress, StringLength(254), Display(Name="Yeni hesap e-postası")] public string? Email { get; set; }
    [DataType(DataType.Password), StringLength(128, MinimumLength=8), Display(Name="Yeni hesap şifresi")] public string? Password { get; set; }
    [Display(Name="Mevcut veteriner hesabı")] public string? UserId { get; set; }
    [Display(Name="Aktif")] public bool AktifMi { get; set; } = true;
    public int[] HizmetIds { get; set; } = [];
}
public class SaatForm
{
    public int HekimId { get; set; }
    [Range(0,6)] public int Gun { get; set; }
    [DataType(DataType.Time)] public TimeOnly Baslangic { get; set; } = new(9,0);
    [DataType(DataType.Time)] public TimeOnly Bitis { get; set; } = new(18,0);
    public bool AcikMi { get; set; }
}
public record SlotDto(int HekimId, string Hekim, string Saat, int Sure, decimal Ucret);
public record AsiDto(int Id, string Hayvan, string AsiAdi, DateOnly YapildigiTarih, DateOnly? SonrakiDoz);
public record RandevuDto(int Id, string Hayvan, string Hizmet, string Hekim, DateTime Baslangic, DateTime Bitis, int Sure, decimal Ucret, string Durum, string MuayeneNotu);
public record HekimDto(int Id, string AdSoyad, string Uzmanlik);
public record HizmetDto(int Id, string Ad, int Sure, decimal Ucret);
public record RaporDto(string Hizmet, int Adet, decimal Ciro);

public record KullaniciDto(string Email, string Roles);
