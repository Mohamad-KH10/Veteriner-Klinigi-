using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye")]
public class UyeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Hayvanlarim() => View();

    [HttpGet]
    public IActionResult HayvanEkle() => View();

    [HttpGet]
    public IActionResult AsiKayitlari() => View();

    [HttpGet]
    public IActionResult RandevuAl() => View();

    [HttpGet]
    public IActionResult Randevularim() => View();
}
