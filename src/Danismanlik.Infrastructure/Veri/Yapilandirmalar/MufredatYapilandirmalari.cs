using Danismanlik.Domain.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class DersYapilandirmasi : IEntityTypeConfiguration<Ders>
{
    public void Configure(EntityTypeBuilder<Ders> b)
    {
        b.ToTable("Ders");
        b.Property(x => x.Kod).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ad).HasMaxLength(150).IsRequired();
        b.Property(x => x.Tur).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Kredi).HasPrecision(4, 1); // 3,5 gibi değerler

        // Aynı ders kodu aynı bölümde bir kez bulunur.
        b.HasIndex(x => new { x.BolumId, x.Kod }).IsUnique();

        b.HasOne(x => x.Bolum)
            .WithMany(x => x.Dersler)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SecmeliKuraliYapilandirmasi : IEntityTypeConfiguration<SecmeliKurali>
{
    public void Configure(EntityTypeBuilder<SecmeliKurali> b)
    {
        b.ToTable("SecmeliKurali");
        b.Property(x => x.Tur).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => new { x.BolumId, x.Yariyil, x.Tur }).IsUnique();

        b.HasOne(x => x.Bolum)
            .WithMany(x => x.SecmeliKurallari)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OgrenciDersYapilandirmasi : IEntityTypeConfiguration<OgrenciDers>
{
    public void Configure(EntityTypeBuilder<OgrenciDers> b)
    {
        b.ToTable("OgrenciDers");
        b.Property(x => x.AkademikYil).HasMaxLength(9).IsRequired();
        b.Property(x => x.Donem).HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.HarfNotu).HasMaxLength(4);
        b.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);

        // Bir ders aynı dönemde bir kez alınır; tekrar alma yeni dönemde yeni satırdır.
        b.HasIndex(x => new { x.OgrenciId, x.DersId, x.AkademikYil, x.Donem }).IsUnique();

        b.HasOne(x => x.Ogrenci)
            .WithMany(x => x.Dersler)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Ders)
            .WithMany(x => x.Alanlar)
            .HasForeignKey(x => x.DersId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
