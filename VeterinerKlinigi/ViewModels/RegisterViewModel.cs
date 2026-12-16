using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "E-posta adresinizi giriniz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifrenizi giriniz.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Şifre 8–128 karakter arasında olmalıdır.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\s]).+$", ErrorMessage = "En az bir büyük harf, küçük harf, rakam ve özel karakter kullanınız.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Şifrenizi tekrar giriniz.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Şifre Tekrarı")]
    public string ConfirmPassword { get; set; } = "";
}
