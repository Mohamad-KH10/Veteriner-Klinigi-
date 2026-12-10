using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
namespace VeterinerKlinigi.Controllers
{
    public class HayvanController : Controller
    {
        public IActionResult Index()
        {
            Hayvan H = new Hayvan();
            H.Id = 1;
            H.Name = "Max   ";
            H.Breed = "Golden Retriever";
            H.Species = "Canis lupus familiaris";
            H.BirthDate = new DateTime(2020, 5, 15);
            H.Weight = 30.5;

            return View(H);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Hayvan H)
        {
            if (!ModelState.IsValid)
            {
                return View(H);
            }

            return View("Index", H);
        }

    }
}




