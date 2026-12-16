using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
namespace VeterinerKlinigi.Controllers;
public class VeterinerlerController(AppDbContext db) : Controller
{
    [HttpGet] public async Task<IActionResult> Index()=>View(await db.Hekimler.AsNoTracking().Include(x=>x.Hizmetler).Where(x=>x.AktifMi).OrderBy(x=>x.AdSoyad).ToListAsync());
}
