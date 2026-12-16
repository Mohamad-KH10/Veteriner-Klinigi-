using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles="Üye")]
[AutoValidateAntiforgeryToken]
public class UyeController(AppDbContext db, ClinicService clinic) : Controller
{
    private string Owner => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
    private IQueryable<Hayvan> Pets => db.Hayvanlar.Where(x=>x.SahipId==Owner);
    private IActionResult Done(string action,string message="İşlem başarılı."){TempData["Success"]=message;return RedirectToAction(action);}
    private IActionResult Error(string action,string message){TempData["Error"]=message;return RedirectToAction(action);}
    [HttpGet] public IActionResult Index()=>View();
    [HttpGet] public async Task<IActionResult> Hayvanlarim()=>View(await Pets.OrderBy(x=>x.Name).ToListAsync());
    [HttpGet]
    public async Task<IActionResult> HayvanEkle(int? id)
    {
        if(id==null)return View(new HayvanForm());var p=await Pets.SingleOrDefaultAsync(x=>x.Id==id);return p==null?NotFound():View(new HayvanForm{Id=p.Id,Name=p.Name,Species=p.Species,Breed=p.Breed,BirthDate=p.BirthDate,Weight=p.Weight});
    }
    [HttpPost]
    public async Task<IActionResult> HayvanKaydet(HayvanForm form)
    {
        if(form.BirthDate.Date>ClinicService.Today.ToDateTime(TimeOnly.MinValue) || form.BirthDate.Year<1900)ModelState.AddModelError(nameof(form.BirthDate),"Doğum tarihi geçersiz.");
        if(!double.IsFinite(form.Weight))ModelState.AddModelError(nameof(form.Weight),"Kilo geçersiz.");
        if(!ModelState.IsValid)return View("HayvanEkle",form);
        var p=form.Id==0?new Hayvan{SahipId=Owner}:await Pets.SingleOrDefaultAsync(x=>x.Id==form.Id);if(p==null)return NotFound();
        p.Name=form.Name.Trim();p.Species=form.Species.Trim();p.Breed=form.Breed.Trim();p.BirthDate=form.BirthDate.Date;p.Weight=form.Weight;if(form.Id==0)db.Hayvanlar.Add(p);await db.SaveChangesAsync();return Done(nameof(Hayvanlarim));
    }
    [HttpPost]
    public async Task<IActionResult> HayvanSil(int id)
    {
        try{var ok=await clinic.Locked(async()=>{var p=await Pets.SingleOrDefaultAsync(x=>x.Id==id);if(p==null)return false;if(await db.Randevular.AnyAsync(x=>x.HayvanId==id))throw new ClinicRuleException("Randevu geçmişi olan hayvan silinemez.");db.Hayvanlar.Remove(p);await db.SaveChangesAsync();return true;});return ok?Done(nameof(Hayvanlarim)):NotFound();}catch(ClinicRuleException e){return Error(nameof(Hayvanlarim),e.Message);}catch(DbUpdateException){return Error(nameof(Hayvanlarim),"İlişkili kayıt nedeniyle silinemedi.");}
    }
    private IQueryable<AsiKaydi> Vaccines => db.AsiKayitlari.Include(x=>x.Hayvan).Where(x=>x.Hayvan.SahipId==Owner);
    private async Task AsiLists(){ViewBag.Hayvanlar=new SelectList(await Pets.OrderBy(x=>x.Name).ToListAsync(),"Id","Name");ViewBag.Items=await clinic.AsiTakvimi(Owner);}
    [HttpGet]
    public async Task<IActionResult> AsiKayitlari(int? id)
    {
        await AsiLists();if(id==null)return View(new AsiForm());var a=await Vaccines.SingleOrDefaultAsync(x=>x.Id==id);return a==null?NotFound():View(new AsiForm{Id=a.Id,HayvanId=a.HayvanId,AsiAdi=a.AsiAdi,YapildigiTarih=a.YapildigiTarih,SonrakiDoz=a.SonrakiDoz});
    }
    [HttpPost]
    public async Task<IActionResult> AsiKaydet(AsiForm form)
    {
        if(!await Pets.AnyAsync(x=>x.Id==form.HayvanId))ModelState.AddModelError(nameof(form.HayvanId),"Hayvan bulunamadı.");
        if(form.YapildigiTarih>ClinicService.Today || form.YapildigiTarih.Year<1900 || form.SonrakiDoz.HasValue && form.SonrakiDoz.Value<form.YapildigiTarih)ModelState.AddModelError("","Aşı tarihlerini kontrol ediniz.");
        if(!ModelState.IsValid){await AsiLists();return View("AsiKayitlari",form);}
        var a=form.Id==0?new AsiKaydi():await Vaccines.SingleOrDefaultAsync(x=>x.Id==form.Id);if(a==null)return NotFound();a.HayvanId=form.HayvanId;a.AsiAdi=form.AsiAdi.Trim();a.YapildigiTarih=form.YapildigiTarih;a.SonrakiDoz=form.SonrakiDoz;if(form.Id==0)db.AsiKayitlari.Add(a);await db.SaveChangesAsync();return Done(nameof(AsiKayitlari));
    }
    [HttpPost]
    public async Task<IActionResult> AsiSil(int id){var a=await Vaccines.SingleOrDefaultAsync(x=>x.Id==id);if(a==null)return NotFound();db.AsiKayitlari.Remove(a);await db.SaveChangesAsync();return Done(nameof(AsiKayitlari));}
    private async Task BookingLists(){ViewBag.Hayvanlar=new SelectList(await Pets.OrderBy(x=>x.Name).ToListAsync(),"Id","Name");ViewBag.Hizmetler=new SelectList(await clinic.HizmetListesi(),"Id","Ad");ViewBag.Hekimler=new SelectList(await clinic.HekimListesi(),"Id","AdSoyad");}
    [HttpGet]
    public async Task<IActionResult> RandevuAl(int? id)
    {
        await BookingLists();if(id==null)return View(new RandevuForm());var r=await clinic.Randevular(Owner).SingleOrDefaultAsync(x=>x.Id==id);if(r==null)return NotFound();if(r.Durum!=RandevuDurumu.Bekliyor&&r.Durum!=RandevuDurumu.Onaylandi||r.Baslangic<=ClinicService.Now)return Error(nameof(Randevularim),"Bu randevu değiştirilemez.");return View(new RandevuForm{Id=r.Id,HayvanId=r.HayvanId,HizmetId=r.HizmetId,HekimId=r.HekimId,Tarih=DateOnly.FromDateTime(r.Baslangic),Saat=TimeOnly.FromDateTime(r.Baslangic)});
    }
    [HttpPost]
    public async Task<IActionResult> RandevuKaydet(RandevuForm form)
    {
        if(ModelState.IsValid){try{await clinic.RandevuKaydet(form,Owner);return Done(nameof(Randevularim),"Randevunuz onay bekliyor.");}catch(ClinicRuleException e){ModelState.AddModelError("",e.Message);}}
        await BookingLists();return View("RandevuAl",form);
    }
    [HttpGet] public async Task<IActionResult> Randevularim()=>View(await clinic.Randevular(Owner).OrderByDescending(x=>x.Baslangic).ToListAsync());
    [HttpPost] public async Task<IActionResult> RandevuIptal(int id){try{return await clinic.DurumDegistir(id,RandevuDurumu.IptalEdildi,Owner)?Done(nameof(Randevularim)):NotFound();}catch(ClinicRuleException e){return Error(nameof(Randevularim),e.Message);}}
    // Üyeler randevularını iptal edebilir, ancak geçmişi kalıcı olarak silemez.
    [HttpPost] public IActionResult RandevuSil() => Forbid();
    [HttpPost]
    public async Task<IActionResult> McpToken([FromServices] Microsoft.AspNetCore.Identity.SignInManager<Microsoft.AspNetCore.Identity.IdentityUser> signIn)
    {
        var user=await signIn.UserManager.GetUserAsync(User);if(user==null || !await signIn.UserManager.IsInRoleAsync(user,"Üye"))return Forbid();
        Response.Headers.CacheControl="no-store";
        var principal=await signIn.CreateUserPrincipalAsync(user);
        return SignIn(principal,"McpBearer");
    }
}
