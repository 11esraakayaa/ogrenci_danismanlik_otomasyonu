using Danismanlik.Domain.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class DanismanAtamaYapilandirmasi : IEntityTypeConfiguration<DanismanAtama>
{
    public void Configure(EntityTypeBuilder<DanismanAtama> b)
    {
        b.ToTable("DanismanAtama");
        b.Property(x => x.AkademikYil).HasMaxLength(9).IsRequired();
        b.Property(x => x.Kaynak).HasConversion<string>().HasMaxLength(20);

        b.HasOne(x => x.Ogrenci)
            .WithMany(x => x.DanismanAtamalari)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Personel)
            .WithMany(x => x.DanismanAtamalari)
            .HasForeignKey(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Restrict);

        // İŞ KURALI VERİTABANINDA: bir öğrencinin aynı anda yalnızca BİR aktif ataması olabilir.
        // Filtreli benzersiz indeks: sadece BitisTarihi boş olan satırlar arasında OgrenciId tekrar edemez.
        // Kodda bir hata olsa bile veritabanı ikinci aktif atamayı reddeder.
        b.HasIndex(x => x.OgrenciId)
            .IsUnique()
            .HasFilter("[BitisTarihi] IS NULL")
            .HasDatabaseName("UX_DanismanAtama_TekAktifAtama");

        // "Bu danışmanın aktif öğrencileri" sorgusu için.
        b.HasIndex(x => new { x.PersonelId, x.BitisTarihi });
    }
}

public class DanismanNotuYapilandirmasi : IEntityTypeConfiguration<DanismanNotu>
{
    public void Configure(EntityTypeBuilder<DanismanNotu> b)
    {
        b.ToTable("DanismanNotu");
        b.Property(x => x.Kategori).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Icerik).HasMaxLength(4000).IsRequired();

        // Not öğrenciye bağlıdır (danışman değişse de kaybolmaz).
        b.HasOne(x => x.Ogrenci)
            .WithMany(x => x.Notlar)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Yazan danışman ayrı tutulur.
        b.HasOne(x => x.YazanPersonel)
            .WithMany()
            .HasForeignKey(x => x.YazanPersonelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Yumuşak silme: silinmiş notlar her sorguda otomatik olarak gizlenir.
        // Gerekirse (ör. denetim) .IgnoreQueryFilters() ile görülebilir.
        b.HasQueryFilter(x => !x.SilindiMi);

        b.HasIndex(x => new { x.OgrenciId, x.OlusturmaTarihi });
    }
}

public class GorusmeYapilandirmasi : IEntityTypeConfiguration<Gorusme>
{
    public void Configure(EntityTypeBuilder<Gorusme> b)
    {
        b.ToTable("Gorusme");
        b.Property(x => x.Konu).HasMaxLength(200).IsRequired();
        b.Property(x => x.Sonuc).HasMaxLength(2000);

        b.HasOne(x => x.Ogrenci)
            .WithMany(x => x.Gorusmeler)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Personel)
            .WithMany()
            .HasForeignKey(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
