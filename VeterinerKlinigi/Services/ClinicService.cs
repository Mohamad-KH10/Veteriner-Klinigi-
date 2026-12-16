using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.ViewModels;

namespace VeterinerKlinigi.Services;

public class ClinicRuleException(string message) : Exception(message) { }

// MVC, API ve MCP aynı iş kurallarını kullanır.
public class ClinicService(AppDbContext db)
{
    public static DateTime Now => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "Europe/Istanbul").DateTime;
    public static DateOnly Today => DateOnly.FromDateTime(Now);
    public static string DurumAdi(RandevuDurumu d) => d switch { RandevuDurumu.Onaylandi => "Onaylandı", RandevuDurumu.Reddedildi => "Reddedildi", RandevuDurumu.Tamamlandi => "Tamamlandı", RandevuDurumu.IptalEdildi => "İptal Edildi", _ => "Bekliyor" };
    public static string GunAdi(int gun) => new[] { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" }[gun];
    public IQueryable<Randevu> Randevular(string? sahipId = null, string? hekimUserId = null)
    {
        var q = db.Randevular.Include(x => x.Hayvan).Include(x => x.Hizmet).Include(x => x.Hekim).AsQueryable();
        if (sahipId != null) q = q.Where(x => x.Hayvan.SahipId == sahipId);
        if (hekimUserId != null) q = q.Where(x => x.Hekim.UserId == hekimUserId);
        return q;
    }
    public IQueryable<Randevu> AktifRandevular() => db.Randevular.Where(x => x.Durum == RandevuDurumu.Bekliyor || x.Durum == RandevuDurumu.Onaylandi);
    public Task<List<HizmetDto>> HizmetListesi() => db.Hizmetler.Where(x => x.AktifMi).OrderBy(x => x.HizmetAdi).Select(x => new HizmetDto(x.Id, x.HizmetAdi, x.Sure, x.Ucret)).ToListAsync();
    public Task<List<HekimDto>> HekimListesi(int? hizmetId = null)
    {
        var q=db.Hekimler.Where(x=>x.AktifMi);
        if(hizmetId.HasValue) { var id=hizmetId.Value; q=q.Where(x=>x.Hizmetler.Any(h=>h.Id==id&&h.AktifMi)); }
        return q.OrderBy(x=>x.AdSoyad).Select(x=>new HekimDto(x.Id,x.AdSoyad,x.Uzmanlik)).ToListAsync();
    }
    public Task<List<AsiDto>> AsiTakvimi(string sahipId,int? hayvanId=null,string? hayvanAdi=null)
    {
        var q=db.AsiKayitlari.Where(x=>x.Hayvan.SahipId==sahipId);
        if(hayvanId.HasValue){var id=hayvanId.Value;q=q.Where(x=>x.HayvanId==id);}
        if(hayvanAdi!=null)q=q.Where(x=>x.Hayvan.Name==hayvanAdi);
        return q.OrderByDescending(x=>x.YapildigiTarih).Select(x=>new AsiDto(x.Id,x.Hayvan.Name,x.AsiAdi,x.YapildigiTarih,x.SonrakiDoz)).ToListAsync();
    }
    public static RandevuDto Dto(Randevu x) => new(x.Id,x.Hayvan.Name,x.Hizmet.HizmetAdi,x.Hekim.AdSoyad,x.Baslangic,x.Bitis,x.Sure,x.Ucret,DurumAdi(x.Durum),x.MuayeneNotu);

    // Tüm randevu yazmaları aynı PostgreSQL transaction kilidini alır.
    // Böylece iki eşzamanlı istek aynı boş saati birlikte kaydedemez.
    public async Task<T> Locked<T>(Func<Task<T>> action)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(7202601)");
        var result = await action();
        await tx.CommitAsync();
        return result;
    }
    public async Task<List<SlotDto>> UygunSaatler(int hizmetId, DateOnly tarih)
    {
        if (tarih < Today || tarih > Today.AddYears(1)) throw new ClinicRuleException("Geçerli bir randevu tarihi seçiniz.");
        var h = await db.Hizmetler.SingleOrDefaultAsync(x=>x.Id==hizmetId && x.AktifMi) ?? throw new ClinicRuleException("Hizmet bulunamadı.");
        var gun = (int)tarih.DayOfWeek;
        var klinik = await db.KlinikSaatleri.SingleOrDefaultAsync(x=>x.Gun==gun && x.AcikMi);
        if (klinik == null) return [];
        var hekimler = await db.Hekimler.Include(x=>x.Saatler).Where(x=>x.AktifMi && x.Hizmetler.Any(y=>y.Id==hizmetId)).ToListAsync();
        var day = tarih.ToDateTime(TimeOnly.MinValue);
        var endDay = day.AddDays(1);
        var reserved = await AktifRandevular().Where(x=>x.Baslangic<endDay && x.Bitis>day).ToListAsync();
        List<SlotDto> result = [];
        foreach (var hekim in hekimler)
        {
            var hs = hekim.Saatler.SingleOrDefault(x=>x.Gun==gun && x.AcikMi);
            if(hs==null) continue;
            var start = tarih.ToDateTime(klinik.Baslangic > hs.Baslangic ? klinik.Baslangic : hs.Baslangic);
            var end = tarih.ToDateTime(klinik.Bitis < hs.Bitis ? klinik.Bitis : hs.Bitis);
            for (var t=start; t.AddMinutes(h.Sure)<=end; t=t.AddMinutes(15))
            {
                if(t<=Now || reserved.Any(x=>x.HekimId==hekim.Id && x.Baslangic<t.AddMinutes(h.Sure) && x.Bitis>t)) continue;
                result.Add(new(hekim.Id,hekim.AdSoyad,t.ToString("HH:mm"),h.Sure,h.Ucret));
            }
        }
        return result.OrderBy(x=>x.Saat).ThenBy(x=>x.Hekim).ToList();
    }
    public Task<Randevu> RandevuKaydet(RandevuForm form, string? sahipId) => Locked(async () =>
    {
        Randevu? existing=null;
        if(form.Id!=0)
        {
            existing=await Randevular(sahipId).SingleOrDefaultAsync(x=>x.Id==form.Id)??throw new ClinicRuleException("Randevu bulunamadı.");
            if((existing.Durum!=RandevuDurumu.Bekliyor && existing.Durum!=RandevuDurumu.Onaylandi) || existing.Baslangic<=Now)throw new ClinicRuleException("Bu randevu değiştirilemez.");
        }
        var pet = await db.Hayvanlar.SingleOrDefaultAsync(x=>x.Id==form.HayvanId && (sahipId==null || x.SahipId==sahipId)) ?? throw new ClinicRuleException("Hayvan bulunamadı.");
        var service = await db.Hizmetler.SingleOrDefaultAsync(x=>x.Id==form.HizmetId && x.AktifMi) ?? throw new ClinicRuleException("Hizmet bulunamadı.");
        var vet = await db.Hekimler.SingleOrDefaultAsync(x=>x.Id==form.HekimId && x.AktifMi && x.Hizmetler.Any(h=>h.Id==form.HizmetId)) ?? throw new ClinicRuleException("Hekim bu hizmeti sunmuyor.");
        if(form.Tarih<Today || form.Tarih>Today.AddYears(1)) throw new ClinicRuleException("Geçerli bir tarih seçiniz.");
        var start = form.Tarih.ToDateTime(form.Saat); var end = start.AddMinutes(service.Sure);
        if(start<=Now || end.Date!=start.Date) throw new ClinicRuleException("Randevu zamanı geçersiz.");
        var gun=(int)form.Tarih.DayOfWeek;
        var ks=await db.KlinikSaatleri.SingleOrDefaultAsync(x=>x.Gun==gun && x.AcikMi);
        var hs=await db.HekimSaatleri.SingleOrDefaultAsync(x=>x.HekimId==vet.Id && x.Gun==gun && x.AcikMi);
        if(ks==null || hs==null || form.Saat<ks.Baslangic || form.Saat<hs.Baslangic || TimeOnly.FromDateTime(end)>ks.Bitis || TimeOnly.FromDateTime(end)>hs.Bitis) throw new ClinicRuleException("Seçilen saat klinik veya hekimin çalışma aralığına uygun değil.");
        if(await AktifRandevular().AnyAsync(x=>x.Id!=form.Id && (x.HekimId==vet.Id || x.HayvanId==pet.Id) && x.Baslangic<end && x.Bitis>start)) throw new ClinicRuleException("Randevu çakışması: bu saat aralığı dolu.");
        var r=existing??new Randevu();
        if(existing==null) db.Randevular.Add(r);
        r.Hayvan=pet; r.Hizmet=service; r.Hekim=vet; r.Baslangic=start; r.Bitis=end; r.Sure=service.Sure; r.Ucret=service.Ucret; r.Durum=RandevuDurumu.Bekliyor;
        await db.SaveChangesAsync(); return r;
    });
    public Task<bool> DurumDegistir(int id, RandevuDurumu durum, string? sahipId = null, string? hekimUserId = null) => Locked(async () =>
    {
        var r=await Randevular(sahipId,hekimUserId).SingleOrDefaultAsync(x=>x.Id==id);
        if(r==null) return false;
        var allowed = sahipId!=null ? (durum==RandevuDurumu.IptalEdildi && r.Baslangic>Now && (r.Durum==RandevuDurumu.Bekliyor || r.Durum==RandevuDurumu.Onaylandi)) :
            (r.Durum==RandevuDurumu.Bekliyor && (durum==RandevuDurumu.Reddedildi || (durum==RandevuDurumu.Onaylandi && r.Baslangic>Now))) ||
            (r.Durum==RandevuDurumu.Onaylandi && ((durum==RandevuDurumu.Tamamlandi && r.Bitis<=Now) || durum==RandevuDurumu.IptalEdildi));
        if (!allowed)
        {
            if (sahipId == null && r.Durum == RandevuDurumu.Onaylandi && durum == RandevuDurumu.Tamamlandi && r.Bitis > Now)
                throw new ClinicRuleException($"Randevu {r.Bitis:dd.MM.yyyy HH:mm} sonrasında tamamlanabilir.");
            throw new ClinicRuleException("Bu durum geçişine izin verilmiyor.");
        }
        r.Durum=durum; await db.SaveChangesAsync(); return true;
    });
    // Kalıcı silme yalnızca AdminController üzerinden yapılabilir.
    public Task<bool> RandevuSil(int id) => Locked(async()=>
    {
        var r=await Randevular().SingleOrDefaultAsync(x=>x.Id==id); if(r==null)return false;
        db.Randevular.Remove(r); await db.SaveChangesAsync(); return true;
    });
    public Task<bool> NotKaydet(int id, string hekimUserId, string not) => Locked(async()=>
    {
        var r=await Randevular(hekimUserId:hekimUserId).SingleOrDefaultAsync(x=>x.Id==id); if(r==null)return false;
        if(r.Durum!=RandevuDurumu.Tamamlandi || string.IsNullOrWhiteSpace(not) || not.Length>2000) throw new ClinicRuleException("Tamamlanan randevu için 1–2000 karakter not giriniz.");
        r.MuayeneNotu=not.Trim(); await db.SaveChangesAsync(); return true;
    });
    public Task<bool> SaatKaydet(SaatForm f, string? hekimUserId = null) => Locked(async()=>
    {
        if(f.Gun<0 || f.Gun>6 || (f.AcikMi && f.Baslangic>=f.Bitis)) throw new ClinicRuleException("Saat aralığı geçersiz.");
        if(f.HekimId==0 && hekimUserId!=null) return false;
        if(f.HekimId!=0 && !await db.Hekimler.AnyAsync(x=>x.Id==f.HekimId && (hekimUserId==null || x.UserId==hekimUserId)))return false;
        var now=Now;
        var q=AktifRandevular().Where(x=>x.Bitis>now); if(f.HekimId!=0) q=q.Where(x=>x.HekimId==f.HekimId);
        var upcoming=await q.ToListAsync();
        if(upcoming.Any(x=>(int)x.Baslangic.DayOfWeek==f.Gun && (!f.AcikMi || TimeOnly.FromDateTime(x.Baslangic)<f.Baslangic || TimeOnly.FromDateTime(x.Bitis)>f.Bitis))) throw new ClinicRuleException("Mevcut randevular yeni çalışma saatleri dışında kalıyor.");
        if(f.HekimId==0)
        {
            var x=await db.KlinikSaatleri.SingleOrDefaultAsync(x=>x.Gun==f.Gun); if(x==null){x=new KlinikSaat{Gun=f.Gun};db.KlinikSaatleri.Add(x);} x.AcikMi=f.AcikMi;x.Baslangic=f.Baslangic;x.Bitis=f.Bitis;
        }
        else
        {
            var x=await db.HekimSaatleri.SingleOrDefaultAsync(x=>x.HekimId==f.HekimId&&x.Gun==f.Gun);if(x==null){x=new HekimSaat{HekimId=f.HekimId,Gun=f.Gun};db.HekimSaatleri.Add(x);} x.AcikMi=f.AcikMi;x.Baslangic=f.Baslangic;x.Bitis=f.Bitis;
        }
        await db.SaveChangesAsync(); return true;
    });
    public async Task<List<RaporDto>> Rapor(DateOnly? baslangic, DateOnly? bitis, int? hizmetId)
    {
        var q=db.Randevular.AsQueryable();
        if(baslangic.HasValue){var d=baslangic.Value.ToDateTime(TimeOnly.MinValue);q=q.Where(x=>x.Baslangic>=d);}
        if(bitis.HasValue && bitis.Value<DateOnly.MaxValue){var d=bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);q=q.Where(x=>x.Baslangic<d);}
        if(hizmetId.HasValue)q=q.Where(x=>x.HizmetId==hizmetId);
        var rows = await q.GroupBy(x => x.Hizmet.HizmetAdi)
            .Select(g => new
            {
                Hizmet = g.Key,
                Adet = g.Count(),
                Ciro = g.Sum(x => x.Durum == RandevuDurumu.Tamamlandi ? x.Ucret : 0m)
            })
            .OrderBy(x => x.Hizmet)
            .ToListAsync();
        return rows.Select(x => new RaporDto(x.Hizmet, x.Adet, x.Ciro)).ToList();
    }
}
