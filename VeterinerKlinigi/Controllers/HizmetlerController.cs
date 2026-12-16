using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
namespace VeterinerKlinigi.Controllers;
public class HizmetlerController(AppDbContext db) : Controller
{
    [HttpGet] public async Task<IActionResult> Index()=>View(await db.Hizmetler.AsNoTracking().Where(x=>x.AktifMi).OrderBy(x=>x.Id).ToListAsync());
}
