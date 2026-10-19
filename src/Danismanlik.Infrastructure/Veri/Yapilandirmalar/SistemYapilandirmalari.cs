using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Kimlik;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class ErisimKaydiYapilandirmasi : IEntityTypeConfiguration<ErisimKaydi>
{
    public void Configure(EntityTypeBuilder<ErisimKaydi> b)
    {
        b.ToTable("ErisimKaydi");
        b.Property(x => x.Islem).HasMaxLength(100).IsRequired();
        b.Property(x => x.IpAdresi).HasMaxLength(45);

        b.HasOne<Kullanici>()
            .WithMany()
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Ogrenci>()
            .WithMany()
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        // "Bu öğrencinin verisine kim baktı?" sorgusu için.
        b.HasIndex(x => new { x.OgrenciId, x.Tarih });
    }
}

public class SenkronKaydiYapilandirmasi : IEntityTypeConfiguration<SenkronKaydi>
{
    public void Configure(EntityTypeBuilder<SenkronKaydi> b)
    {
        b.ToTable("SenkronKaydi");
        b.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.HataMesaji).HasMaxLength(2000);
    }
}

// ---- Identity tabloları: varsayılan "AspNetUsers" gibi adlar yerine Türkçe ve tutarlı adlar ----

public class KullaniciYapilandirmasi : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> b)
    {
        b.ToTable("Kullanici");
        b.Property(x => x.AdSoyad).HasMaxLength(200).IsRequired();

        b.HasOne(x => x.Ogrenci)
            .WithOne()
            .HasForeignKey<Kullanici>(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Personel)
            .WithOne()
            .HasForeignKey<Kullanici>(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bir öğrenci/personel en fazla bir kullanıcı hesabına bağlanabilir.
        b.HasIndex(x => x.OgrenciId).IsUnique().HasFilter("[OgrenciId] IS NOT NULL");
        b.HasIndex(x => x.PersonelId).IsUnique().HasFilter("[PersonelId] IS NOT NULL");

        // Identity'nin kendi ilişkisine gezinme (navigation) özelliği ekliyoruz.
        b.HasMany(x => x.Roller)
            .WithOne(x => x.Kullanici)
            .HasForeignKey(x => x.UserId)
            .IsRequired();
    }
}

public class RolYapilandirmasi : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> b)
    {
        b.ToTable("Rol");
        b.Property(x => x.Aciklama).HasMaxLength(200);

        b.HasMany(x => x.KullaniciRolleri)
            .WithOne(x => x.Rol)
            .HasForeignKey(x => x.RoleId)
            .IsRequired();
    }
}

public class KullaniciRolYapilandirmasi : IEntityTypeConfiguration<KullaniciRol>
{
    public void Configure(EntityTypeBuilder<KullaniciRol> b)
    {
        b.ToTable("KullaniciRol");
        b.Property(x => x.KapsamTuru).HasConversion<string>().HasMaxLength(20);
    }
}

public class KullaniciClaimYapilandirmasi : IEntityTypeConfiguration<IdentityUserClaim<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserClaim<int>> b) => b.ToTable("KullaniciClaim");
}

public class KullaniciLoginYapilandirmasi : IEntityTypeConfiguration<IdentityUserLogin<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserLogin<int>> b) => b.ToTable("KullaniciLogin");
}

public class KullaniciTokenYapilandirmasi : IEntityTypeConfiguration<IdentityUserToken<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserToken<int>> b) => b.ToTable("KullaniciToken");
}

public class RolClaimYapilandirmasi : IEntityTypeConfiguration<IdentityRoleClaim<int>>
{
    public void Configure(EntityTypeBuilder<IdentityRoleClaim<int>> b) => b.ToTable("RolClaim");
}
