using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<KlinikSaat> KlinikSaatleri => Set<KlinikSaat>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Hekim> Hekimler => Set<Hekim>();
    public DbSet<HekimSaat> HekimSaatleri => Set<HekimSaat>();
    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Hizmet>().Property(x => x.Id).HasIdentityOptions(startValue: 100);
        b.Entity<KlinikSaat>().Property(x => x.Id).HasIdentityOptions(startValue: 100);
        b.Entity<Hizmet>().Property(x => x.Ucret).HasPrecision(12, 2);
        b.Entity<Randevu>().Property(x => x.Ucret).HasPrecision(12, 2);
        b.Entity<Randevu>().Property(x => x.Baslangic).HasColumnType("timestamp without time zone");
        b.Entity<Randevu>().Property(x => x.Bitis).HasColumnType("timestamp without time zone");
        b.Entity<Hayvan>().Property(x => x.BirthDate).HasColumnType("date");
        b.Entity<Hayvan>().HasOne(x => x.Sahip).WithMany().HasForeignKey(x => x.SahipId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Hekim>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Hekim>().HasIndex(x => x.UserId).IsUnique();
        b.Entity<Hekim>().HasMany(x => x.Hizmetler).WithMany().UsingEntity<Dictionary<string,object>>(
            "HekimHizmet", r => r.HasOne<Hizmet>().WithMany().HasForeignKey("HizmetId"),
            l => l.HasOne<Hekim>().WithMany().HasForeignKey("HekimId"), j => j.HasKey("HekimId", "HizmetId"));
        b.Entity<HekimSaat>().HasIndex(x => new { x.HekimId, x.Gun }).IsUnique();
        b.Entity<KlinikSaat>().HasIndex(x => x.Gun).IsUnique();
        b.Entity<Randevu>().HasIndex(x => new { x.HekimId, x.Baslangic });
        b.Entity<Randevu>().HasOne(x => x.Hayvan).WithMany().HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Randevu>().HasOne(x => x.Hekim).WithMany().HasForeignKey(x => x.HekimId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Randevu>().HasOne(x => x.Hizmet).WithMany().HasForeignKey(x => x.HizmetId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Klinik>().HasData(new Klinik { Id = 1 });
        b.Entity<Hizmet>().HasData(
            new Hizmet{Id=1,HizmetAdi="Genel Muayene",Sure=30,Ucret=750,Aciklama="Genel sağlık kontrolü"},
            new Hizmet{Id=2,HizmetAdi="Aşılama",Sure=15,Ucret=450,Aciklama="Aşı planı ve takibi"},
            new Hizmet{Id=3,HizmetAdi="Kısırlaştırma",Sure=120,Ucret=4000,Aciklama="Cerrahi değerlendirme ve işlem"},
            new Hizmet{Id=4,HizmetAdi="Diş Sağlığı",Sure=60,Ucret=1500,Aciklama="Ağız ve diş bakımı"},
            new Hizmet{Id=5,HizmetAdi="Laboratuvar",Sure=30,Ucret=600,Aciklama="Tahlil ve tanı desteği"},
            new Hizmet{Id=6,HizmetAdi="Yatılı Tedavi",Sure=60,Ucret=1000,Aciklama="Klinik gözlem ve takip"},
            new Hizmet{Id=7,HizmetAdi="Bakım ve Kuaför",Sure=45,Ucret=650,Aciklama="Temizlik ve bakım"},
            new Hizmet{Id=8,HizmetAdi="Beslenme Danışmanlığı",Sure=30,Ucret=500,Aciklama="Beslenme planı ve kilo takibi"});
        b.Entity<KlinikSaat>().HasData(Enumerable.Range(0, 7).Select(g => new KlinikSaat { Id = g + 1, Gun = g, AcikMi = g != 0 }).ToArray());
    }
}
