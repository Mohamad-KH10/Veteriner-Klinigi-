using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Klinik() => View();

    [HttpGet]
    public IActionResult Hizmetler(string? islem) => Preview(islem);

    [HttpGet]
    public IActionResult Veterinerler(string? islem) => Preview(islem);

    [HttpGet]
    public IActionResult Kullanicilar(string? islem) => Preview(islem);

    [HttpGet]
    public IActionResult Randevular(string? islem) => Preview(islem);

    [HttpGet]
    public IActionResult Raporlar() => View();

    // Only selects a UI preview; never changes database records.
    private IActionResult Preview(string? islem)
    {
        ViewData["Islem"] = islem is "ekle" or "duzenle" or "sil" or "detay" ? islem : "liste";
        return View();
    }
}
