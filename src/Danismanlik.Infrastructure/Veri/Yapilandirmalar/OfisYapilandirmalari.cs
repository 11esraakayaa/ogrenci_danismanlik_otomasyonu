using Danismanlik.Domain.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Danismanlik.Infrastructure.Veri.Yapilandirmalar;

public class DanismanOfisiYapilandirmasi : IEntityTypeConfiguration<DanismanOfisi>
{
    public void Configure(EntityTypeBuilder<DanismanOfisi> b)
    {
        b.ToTable("DanismanOfisi");
        b.HasKey(x => x.PersonelId);
        b.HasOne(x => x.Personel)
            .WithOne(x => x.Ofis)
            .HasForeignKey<DanismanOfisi>(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Property(x => x.Bina).HasMaxLength(150).IsRequired();
        b.Property(x => x.Kat).HasMaxLength(20);
        b.Property(x => x.OdaNo).HasMaxLength(20).IsRequired();
        b.Property(x => x.DahiliTelefon).HasMaxLength(20);
        b.Property(x => x.YolTarifi).HasMaxLength(300);
    }
}

public class OfisSaatiYapilandirmasi : IEntityTypeConfiguration<OfisSaati>
{
    public void Configure(EntityTypeBuilder<OfisSaati> b)
    {
        b.ToTable("OfisSaati");
        b.Property(x => x.Gun).HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.Aciklama).HasMaxLength(150);

        b.HasOne(x => x.Personel)
            .WithMany(x => x.OfisSaatleri)
            .HasForeignKey(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Gün başına tek satır: aynı danışmanın aynı gün için iki kaydı olamaz.
        b.HasIndex(x => new { x.PersonelId, x.Gun }).IsUnique();
    }
}
