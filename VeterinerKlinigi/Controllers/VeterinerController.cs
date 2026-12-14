using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Veteriner")]
public class VeterinerController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Randevularim() => View();

    [HttpGet]
    public IActionResult RandevuOnaylama() => View();

    [HttpGet]
    public IActionResult MusaitlikSaatlerim() => View();

    [HttpGet]
    public IActionResult MuayeneNotlari() => View();
}
