using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
namespace VeterinerKlinigi.Controllers;
public class IletisimController(AppDbContext db) : Controller
{
    [HttpGet] public async Task<IActionResult> Index(){ViewBag.Saatler=await db.KlinikSaatleri.AsNoTracking().OrderBy(x=>x.Gun).ToListAsync();return View(await db.Klinikler.AsNoTracking().SingleAsync(x=>x.Id==1));}
}
