using Danismanlik.Domain.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class FakulteYapilandirmasi : IEntityTypeConfiguration<Fakulte>
{
    public void Configure(EntityTypeBuilder<Fakulte> b)
    {
        b.ToTable("Fakulte");
        b.Property(x => x.Kod).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ad).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.Kod).IsUnique();
    }
}

public class BolumYapilandirmasi : IEntityTypeConfiguration<Bolum>
{
    public void Configure(EntityTypeBuilder<Bolum> b)
    {
        b.ToTable("Bolum");
        b.Property(x => x.Kod).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ad).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.Kod).IsUnique();

        // Restrict: içinde öğrenci olan bir fakülte/bölüm yanlışlıkla silinemez.
        b.HasOne(x => x.Fakulte)
            .WithMany(x => x.Bolumler)
            .HasForeignKey(x => x.FakulteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PersonelYapilandirmasi : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> b)
    {
        b.ToTable("Personel");
        b.Property(x => x.SicilNo).HasMaxLength(20).IsRequired();
        b.Property(x => x.Unvan).HasMaxLength(50).IsRequired();
        b.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        b.Property(x => x.Soyad).HasMaxLength(100).IsRequired();
        b.Property(x => x.Eposta).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.SicilNo).IsUnique();

        b.HasOne(x => x.Bolum)
            .WithMany(x => x.Personeller)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
