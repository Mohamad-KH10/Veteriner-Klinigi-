using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers
{
    public class HizmetlerController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
