using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers
{
    public class KlinikController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

    }
}
