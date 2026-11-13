using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Kimlik;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Veri;

/// <summary>
/// Veritabanının koddaki karşılığı. Her DbSet bir tabloya karşılık gelir.
/// Identity tabloları (Kullanici, Rol, KullaniciRol...) IdentityDbContext'ten gelir.
/// </summary>
public class DanismanlikDbContext(DbContextOptions<DanismanlikDbContext> options)
    : IdentityDbContext<Kullanici, Rol, int,
        IdentityUserClaim<int>, KullaniciRol, IdentityUserLogin<int>,
        IdentityRoleClaim<int>, IdentityUserToken<int>>(options)
{
    // OBİS'ten gelen (salt okunur) tablolar
    public DbSet<Fakulte> Fakulteler => Set<Fakulte>();
    public DbSet<Bolum> Bolumler => Set<Bolum>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<DanismanAtama> DanismanAtamalari => Set<DanismanAtama>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<SecmeliKurali> SecmeliKurallari => Set<SecmeliKurali>();
    public DbSet<OgrenciDers> OgrenciDersleri => Set<OgrenciDers>();

    // Bizim sistemde üretilen tablolar
    public DbSet<OgrenciBilgiFormu> OgrenciBilgiFormlari => Set<OgrenciBilgiFormu>();
    public DbSet<KvkkOnay> KvkkOnaylari => Set<KvkkOnay>();
    public DbSet<DanismanNotu> DanismanNotlari => Set<DanismanNotu>();
    public DbSet<Gorusme> Gorusmeler => Set<Gorusme>();
    public DbSet<DanismanOfisi> DanismanOfisleri => Set<DanismanOfisi>();
    public DbSet<OfisSaati> OfisSaatleri => Set<OfisSaati>();

    // Sistem kayıtları
    public DbSet<ErisimKaydi> ErisimKayitlari => Set<ErisimKaydi>();
    public DbSet<SenkronKaydi> SenkronKayitlari => Set<SenkronKaydi>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Önce Identity kendi tablolarını tanımlar...
        base.OnModelCreating(builder);

        // ...sonra Yapilandirmalar klasöründeki tüm IEntityTypeConfiguration sınıfları uygulanır.
        // Her tablonun kuralları kendi dosyasında durur; bu dosya kısa ve okunur kalır.
        builder.ApplyConfigurationsFromAssembly(typeof(DanismanlikDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // Uzunluğu belirtilmemiş tüm metin kolonları nvarchar(max) yerine nvarchar(200) olur.
        // Türkçe karakterler için nvarchar (Unicode) kullanılır.
        builder.Properties<string>().HaveMaxLength(200);
    }
}
