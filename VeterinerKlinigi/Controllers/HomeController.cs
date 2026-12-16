using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
namespace VeterinerKlinigi.Controllers;
public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(){ViewBag.Hekimler=await db.Hekimler.AsNoTracking().Where(x=>x.AktifMi).OrderBy(x=>x.AdSoyad).ToListAsync();return View(await db.Hizmetler.AsNoTracking().Where(x=>x.AktifMi).OrderBy(x=>x.Id).ToListAsync());}
    public IActionResult Privacy()=>View();
    [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)]
    public IActionResult Error()=>View(new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});
}
