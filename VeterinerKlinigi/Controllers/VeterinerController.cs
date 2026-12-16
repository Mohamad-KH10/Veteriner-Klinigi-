using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles="Veteriner")]
[AutoValidateAntiforgeryToken]
public class VeterinerController(AppDbContext db, ClinicService clinic) : Controller
{
    private string UserId=>User.FindFirstValue(ClaimTypes.NameIdentifier)??throw new UnauthorizedAccessException();
    private IQueryable<Randevu> Mine=>clinic.Randevular(hekimUserId:UserId);
    private IActionResult Done(string action){TempData["Success"]="İşlem başarılı.";return RedirectToAction(action);}
    private IActionResult Error(string action,string message){TempData["Error"]=message;return RedirectToAction(action);}
    [HttpGet] public IActionResult Index()=>View();
    [HttpGet] public async Task<IActionResult> Randevularim()=>View(await Mine.OrderByDescending(x=>x.Baslangic).ToListAsync());
    [HttpGet] public async Task<IActionResult> RandevuOnaylama()=>View(await Mine.Where(x=>x.Durum==RandevuDurumu.Bekliyor).OrderBy(x=>x.Baslangic).ToListAsync());
    [HttpPost]
    public async Task<IActionResult> RandevuDurum(int id,RandevuDurumu durum)
    {
        if(!ModelState.IsValid)return BadRequest();try{return await clinic.DurumDegistir(id,durum,hekimUserId:UserId)?Done(nameof(Randevularim)):NotFound();}catch(ClinicRuleException e){return Error(nameof(Randevularim),e.Message);}
    }
    [HttpGet]
    public async Task<IActionResult> MusaitlikSaatlerim()=>View(await db.Hekimler.Include(x=>x.Saatler).SingleOrDefaultAsync(x=>x.UserId==UserId));
    [HttpPost]
    public async Task<IActionResult> SaatKaydet(SaatForm form)
    {
        if(!ModelState.IsValid)return Error(nameof(MusaitlikSaatlerim),"Geçersiz saat bilgisi.");try{return await clinic.SaatKaydet(form,UserId)?Done(nameof(MusaitlikSaatlerim)):NotFound();}catch(ClinicRuleException e){return Error(nameof(MusaitlikSaatlerim),e.Message);}
    }
    [HttpGet] public async Task<IActionResult> MuayeneNotlari()=>View(await Mine.Where(x=>x.Durum==RandevuDurumu.Tamamlandi).OrderByDescending(x=>x.Baslangic).ToListAsync());
    [HttpPost] public async Task<IActionResult> NotKaydet(int id,string? not){try{return await clinic.NotKaydet(id,UserId,not??"")?Done(nameof(MuayeneNotlari)):NotFound();}catch(ClinicRuleException e){return Error(nameof(MuayeneNotlari),e.Message);}}
}
