using Danismanlik.Domain.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class OgrenciYapilandirmasi : IEntityTypeConfiguration<Ogrenci>
{
    public void Configure(EntityTypeBuilder<Ogrenci> b)
    {
        b.ToTable("Ogrenci");
        b.Property(x => x.OgrenciNo).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        b.Property(x => x.Soyad).HasMaxLength(100).IsRequired();
        b.Property(x => x.KayitDurumu).HasConversion<string>().HasMaxLength(20);

        // Senkronizasyon öğrenciyi numarasıyla eşleştirir; numara benzersiz olmalı.
        b.HasIndex(x => x.OgrenciNo).IsUnique();
        // Danışman/bölüm başkanı listeleri bölüm ve sınıfa göre filtrelenir; bu indeks onu hızlandırır.
        b.HasIndex(x => new { x.BolumId, x.Sinif });

        b.HasOne(x => x.Bolum)
            .WithMany(x => x.Ogrenciler)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OgrenciBilgiFormuYapilandirmasi : IEntityTypeConfiguration<OgrenciBilgiFormu>
{
    public void Configure(EntityTypeBuilder<OgrenciBilgiFormu> b)
    {
        b.ToTable("OgrenciBilgiFormu");

        // 1–1 ilişki: formun anahtarı aynı zamanda öğrencinin anahtarıdır.
        b.HasKey(x => x.OgrenciId);
        b.HasOne(x => x.Ogrenci)
            .WithOne(x => x.BilgiFormu)
            .HasForeignKey<OgrenciBilgiFormu>(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Property(x => x.CepTelefonu).HasMaxLength(20).IsRequired();
        b.Property(x => x.Eposta).HasMaxLength(150);
        b.Property(x => x.Adres).HasMaxLength(500);
        b.Property(x => x.Il).HasMaxLength(50);
        b.Property(x => x.AcilDurumKisi).HasMaxLength(150);
        b.Property(x => x.AcilDurumTelefon).HasMaxLength(20);
        b.Property(x => x.FotografYolu).HasMaxLength(300);
        b.Property(x => x.BarinmaTuru).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.GelirAraligi).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.BursDurumu).HasMaxLength(150);
        b.Property(x => x.EkIsAciklamasi).HasMaxLength(300);
        b.Property(x => x.IlgiAlanlari).HasMaxLength(500);
        b.Property(x => x.KariyerHedefi).HasMaxLength(500);
    }
}

public class KvkkOnayYapilandirmasi : IEntityTypeConfiguration<KvkkOnay>
{
    public void Configure(EntityTypeBuilder<KvkkOnay> b)
    {
        b.ToTable("KvkkOnay");
        b.Property(x => x.MetinSurumu).HasMaxLength(20).IsRequired();
        b.Property(x => x.IpAdresi).HasMaxLength(45); // IPv6 için 45 karakter yeter

        b.HasOne(x => x.Ogrenci)
            .WithMany(x => x.KvkkOnaylari)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
