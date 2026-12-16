using Microsoft.AspNetCore.Mvc;
namespace VeterinerKlinigi.Controllers;
public class KlinikController : Controller
{
    [HttpGet] public IActionResult Index()=>RedirectToAction("Index","Iletisim");
}
