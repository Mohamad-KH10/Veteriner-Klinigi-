using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class AdminController(AppDbContext db, ClinicService clinic, UserManager<IdentityUser> users) : Controller
{
    [HttpGet] public IActionResult Index() => View();
    private IActionResult Done(string action, string message = "İşlem başarılı.") { TempData["Success"]=message;return RedirectToAction(action); }
    private IActionResult Error(string action, string message) { TempData["Error"]=message;return RedirectToAction(action); }
    [HttpGet]
    public async Task<IActionResult> Klinik()
    {
        ViewBag.Saatler=await db.KlinikSaatleri.OrderBy(x=>x.Gun).ToListAsync();
        return View(await db.Klinikler.SingleAsync(x=>x.Id==1));
    }
    [HttpPost]
    public async Task<IActionResult> KlinikKaydet([Bind("Ad,Adres,Telefon,Eposta")] Klinik input)
    {
        if(!ModelState.IsValid) { ViewBag.Saatler=await db.KlinikSaatleri.OrderBy(x=>x.Gun).ToListAsync();return View("Klinik",input); }
        var k=await db.Klinikler.SingleAsync(x=>x.Id==1);k.Ad=input.Ad;k.Adres=input.Adres;k.Telefon=input.Telefon;k.Eposta=input.Eposta;await db.SaveChangesAsync();return Done(nameof(Klinik));
    }
    [HttpPost]
    public async Task<IActionResult> SaatKaydet(SaatForm form)
    {
        var target=form.HekimId==0?nameof(Klinik):nameof(Veterinerler);
        if(!ModelState.IsValid)return Error(target,"Saat bilgileri geçersiz.");
        try { if(!await clinic.SaatKaydet(form))return NotFound();TempData["Success"]="Çalışma saatleri kaydedildi.";return form.HekimId==0?RedirectToAction(nameof(Klinik)):RedirectToAction(nameof(Veterinerler),new { id=form.HekimId }); }
        catch(ClinicRuleException e){ TempData["Error"]=e.Message;return form.HekimId==0?RedirectToAction(nameof(Klinik)):RedirectToAction(nameof(Veterinerler),new { id=form.HekimId }); }
    }
    private async Task HizmetList() => ViewBag.Items=await db.Hizmetler.OrderBy(x=>x.HizmetAdi).ToListAsync();
    [HttpGet]
    public async Task<IActionResult> Hizmetler(int? id)
    {
        await HizmetList();if(id==null)return View(new Hizmet());
        var item=await db.Hizmetler.FindAsync(id);return item==null?NotFound():View(item);
    }
    [HttpPost]
    public async Task<IActionResult> HizmetKaydet([Bind("Id,HizmetAdi,Sure,Ucret,Aciklama,AktifMi")] Hizmet form)
    {
        if(!ModelState.IsValid){await HizmetList();return View("Hizmetler",form);}
        try
        {
            await clinic.Locked(async()=>{
                var item=form.Id==0?new Hizmet():await db.Hizmetler.FindAsync(form.Id)??throw new ClinicRuleException("Hizmet bulunamadı.");
                var now=ClinicService.Now;
                if(!form.AktifMi && await clinic.AktifRandevular().AnyAsync(x=>x.HizmetId==form.Id && x.Bitis>now))throw new ClinicRuleException("Gelecekteki randevular nedeniyle hizmet kapatılamaz.");
                item.HizmetAdi=form.HizmetAdi.Trim();item.Sure=form.Sure;item.Ucret=form.Ucret;item.Aciklama=form.Aciklama;item.AktifMi=form.AktifMi;
                if(form.Id==0)db.Hizmetler.Add(item);await db.SaveChangesAsync();return true;});
            return Done(nameof(Hizmetler));
        } catch(ClinicRuleException e){ModelState.AddModelError("",e.Message);await HizmetList();return View("Hizmetler",form);}
    }
    [HttpPost]
    public async Task<IActionResult> HizmetSil(int id)
    {
        try{var result=await clinic.Locked(async()=>{var h=await db.Hizmetler.FindAsync(id);if(h==null)return false;if(await db.Randevular.AnyAsync(x=>x.HizmetId==id))throw new ClinicRuleException("Randevusu bulunan hizmet silinemez; pasif yapabilirsiniz.");db.Hizmetler.Remove(h);await db.SaveChangesAsync();return true;});return result?Done(nameof(Hizmetler)):NotFound();}
        catch(ClinicRuleException e){return Error(nameof(Hizmetler),e.Message);}catch(DbUpdateException){return Error(nameof(Hizmetler),"İlişkili kayıt nedeniyle hizmet silinemedi.");}
    }
    private async Task HekimLists(int id=0)
    {
        ViewBag.Items=await db.Hekimler.Include(x=>x.User).Include(x=>x.Hizmetler).OrderBy(x=>x.AdSoyad).ToListAsync();
        ViewBag.Hizmetler=await db.Hizmetler.OrderBy(x=>x.HizmetAdi).ToListAsync();
        var linked=await db.Hekimler.Select(x=>x.UserId).ToListAsync();
        ViewBag.Hesaplar=new SelectList((await users.GetUsersInRoleAsync("Veteriner")).Where(x=>!linked.Contains(x.Id)),"Id","Email");
        ViewBag.Saatler=await db.HekimSaatleri.Where(x=>x.HekimId==id).OrderBy(x=>x.Gun).ToListAsync();
    }
    [HttpGet]
    public async Task<IActionResult> Veterinerler(int? id)
    {
        await HekimLists(id??0);if(id==null)return View(new HekimForm());
        var h=await db.Hekimler.Include(x=>x.Hizmetler).SingleOrDefaultAsync(x=>x.Id==id);
        return h==null?NotFound():View(new HekimForm{Id=h.Id,AdSoyad=h.AdSoyad,Uzmanlik=h.Uzmanlik,AktifMi=h.AktifMi,HizmetIds=h.Hizmetler.Select(x=>x.Id).ToArray()});
    }
    [HttpPost]
    public async Task<IActionResult> VeterinerKaydet(HekimForm form)
    {
        if(!ModelState.IsValid){await HekimLists(form.Id);return View("Veterinerler",form);}
        try
        {
            await clinic.Locked(async()=>{
                var ids=(form.HizmetIds ?? []).Distinct().ToArray();var services=await db.Hizmetler.Where(x=>ids.Contains(x.Id)).ToListAsync();
                if(services.Count!=ids.Length)throw new ClinicRuleException("Hizmet seçimi geçersiz.");
                Hekim h;
                if(form.Id==0)
                {
                    IdentityUser user;
                    if(!string.IsNullOrWhiteSpace(form.UserId))
                    {
                        user=await users.FindByIdAsync(form.UserId)??throw new ClinicRuleException("Hesap bulunamadı.");
                        if(!await users.IsInRoleAsync(user,"Veteriner") || await db.Hekimler.AnyAsync(x=>x.UserId==user.Id))throw new ClinicRuleException("Hesap uygun değil.");
                    }
                    else
                    {
                        if(string.IsNullOrWhiteSpace(form.Email)||string.IsNullOrWhiteSpace(form.Password))throw new ClinicRuleException("Yeni hesap için e-posta ve şifre giriniz veya mevcut veteriner hesabı seçiniz.");
                        if(await users.FindByEmailAsync(form.Email.Trim())!=null)throw new ClinicRuleException("E-posta zaten kullanılıyor.");
                        user=new IdentityUser{UserName=form.Email.Trim(),Email=form.Email.Trim(),EmailConfirmed=true};
                        var result=await users.CreateAsync(user,form.Password);if(!result.Succeeded)throw new ClinicRuleException(string.Join("; ",result.Errors.Select(e=>e.Description)));
                        result=await users.AddToRoleAsync(user,"Veteriner");if(!result.Succeeded)throw new ClinicRuleException("Veteriner rolü atanamadı.");
                    }
                    h=new Hekim{UserId=user.Id};
                    // Çalışma saatleri başlangıçta kapalı: yönetici veya hekim açıkça tanımlar.
                    for(int g=0;g<7;g++)h.Saatler.Add(new HekimSaat{Gun=g,AcikMi=false});
                    db.Hekimler.Add(h);
                }
                else
                {
                    h=await db.Hekimler.Include(x=>x.Hizmetler).SingleOrDefaultAsync(x=>x.Id==form.Id)??throw new ClinicRuleException("Hekim bulunamadı.");
                    var now=ClinicService.Now;
                    if(await clinic.AktifRandevular().AnyAsync(x=>x.HekimId==h.Id && x.Bitis>now && (!form.AktifMi || !ids.Contains(x.HizmetId))))throw new ClinicRuleException("Mevcut randevularla çelişen hizmet veya durum değişikliği.");
                }
                h.AdSoyad=form.AdSoyad.Trim();h.Uzmanlik=form.Uzmanlik.Trim();h.AktifMi=form.AktifMi;h.Hizmetler.Clear();foreach(var s in services)h.Hizmetler.Add(s);
                await db.SaveChangesAsync();return true;});
            return Done(nameof(Veterinerler));
        }catch(ClinicRuleException e){db.ChangeTracker.Clear();ModelState.AddModelError("",e.Message);await HekimLists(form.Id);return View("Veterinerler",form);}
        catch(DbUpdateException){db.ChangeTracker.Clear();ModelState.AddModelError("","Kayıt yapılamadı. Bilgileri kontrol ediniz.");await HekimLists(form.Id);return View("Veterinerler",form);}
    }
    [HttpPost]
    public async Task<IActionResult> VeterinerSil(int id)
    {
        try{var ok=await clinic.Locked(async()=>{var h=await db.Hekimler.Include(x=>x.Hizmetler).SingleOrDefaultAsync(x=>x.Id==id);if(h==null)return false;if(await db.Randevular.AnyAsync(x=>x.HekimId==id))throw new ClinicRuleException("Randevusu bulunan hekim silinemez; pasif yapabilirsiniz.");db.Hekimler.Remove(h);await db.SaveChangesAsync();return true;});return ok?Done(nameof(Veterinerler),"Hekim profili silindi. Giriş hesabı korunmuştur."):NotFound();}catch(ClinicRuleException e){return Error(nameof(Veterinerler),e.Message);}catch(DbUpdateException){return Error(nameof(Veterinerler),"İlişkili kayıt nedeniyle silinemedi.");}
    }
    [HttpGet]
    public async Task<IActionResult> Kullanicilar()
    {
        var list=new List<KullaniciDto>();foreach(var u in await users.Users.OrderBy(x=>x.Email).ToListAsync())list.Add(new KullaniciDto(u.Email??u.UserName??"",string.Join(", ",await users.GetRolesAsync(u))));return View(list);
    }
    private async Task RandevuLists()
    {
        ViewBag.Hayvanlar=new SelectList(await db.Hayvanlar.Include(x=>x.Sahip).OrderBy(x=>x.Name).Select(x=>new {x.Id,Name=x.Name+" ("+x.Sahip.Email+")"}).ToListAsync(),"Id","Name");
        ViewBag.Hizmetler=new SelectList(await clinic.HizmetListesi(),"Id","Ad");ViewBag.Hekimler=new SelectList(await clinic.HekimListesi(),"Id","AdSoyad");
        ViewBag.Items=await clinic.Randevular().OrderByDescending(x=>x.Baslangic).ToListAsync();
    }
    [HttpGet]
    public async Task<IActionResult> Randevular(int? id)
    {
        await RandevuLists();if(id==null)return View(new RandevuForm());var r=await clinic.Randevular().SingleOrDefaultAsync(x=>x.Id==id);return r==null?NotFound():View(new RandevuForm{Id=r.Id,HayvanId=r.HayvanId,HizmetId=r.HizmetId,HekimId=r.HekimId,Tarih=DateOnly.FromDateTime(r.Baslangic),Saat=TimeOnly.FromDateTime(r.Baslangic)});
    }
    [HttpPost]
    public async Task<IActionResult> RandevuKaydet(RandevuForm form)
    {
        if(ModelState.IsValid){try{await clinic.RandevuKaydet(form,null);return Done(nameof(Randevular));}catch(ClinicRuleException e){ModelState.AddModelError("",e.Message);}}
        await RandevuLists();return View("Randevular",form);
    }
    [HttpPost]
    public async Task<IActionResult> RandevuDurum(int id, RandevuDurumu durum)
    {
        if(!ModelState.IsValid)return BadRequest();try{return await clinic.DurumDegistir(id,durum)?Done(nameof(Randevular)):NotFound();}catch(ClinicRuleException e){return Error(nameof(Randevular),e.Message);}
    }
    [HttpPost]
    public async Task<IActionResult> RandevuSil(int id)
    {
        try{return await clinic.RandevuSil(id)?Done(nameof(Randevular)):NotFound();}catch(ClinicRuleException e){return Error(nameof(Randevular),e.Message);}
    }
    [HttpGet]
    public async Task<IActionResult> Raporlar(DateOnly? baslangic, DateOnly? bitis, int? hizmetId)
    {
        if(baslangic.HasValue && bitis.HasValue && baslangic>bitis){TempData["Error"]="Tarih aralığı geçersiz.";return RedirectToAction(nameof(Raporlar));}
        ViewBag.Hizmetler=new SelectList(await db.Hizmetler.ToListAsync(),"Id","HizmetAdi",hizmetId);return View(await clinic.Rapor(baslangic,bitis,hizmetId));
    }
}
