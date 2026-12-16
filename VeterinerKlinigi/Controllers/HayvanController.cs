using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace VeterinerKlinigi.Controllers;
// Eski örnek rotalar artık gerçek, kullanıcıya özel modüle yönlendirilir.
[Authorize(Roles="Üye")]
public class HayvanController : Controller
{
    [HttpGet] public IActionResult Index()=>RedirectToAction("Hayvanlarim","Uye");
    [HttpGet] public IActionResult Create()=>RedirectToAction("HayvanEkle","Uye");
}
