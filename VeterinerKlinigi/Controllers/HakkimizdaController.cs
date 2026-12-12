using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers
{
    public class HakkimizdaController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
