using Danismanlik.Application.Raporlar;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Raporlar;

public sealed class VeritabaniOzetiServisi(DanismanlikDbContext db) : IVeritabaniOzetiServisi
{
    public async Task<VeritabaniOzetiDto> GetirAsync(CancellationToken ct = default)
    {
        // Not: DbContext aynı anda tek sorgu çalıştırabilir; bu yüzden sorgular sırayla (await) yapılır.
        var tablolar = new List<TabloSayisiDto>
        {
            new("Fakulte", "OBİS", await db.Fakulteler.CountAsync(ct)),
            new("Bolum", "OBİS", await db.Bolumler.CountAsync(ct)),
            new("Personel", "OBİS", await db.Personeller.CountAsync(ct)),
            new("Ogrenci", "OBİS", await db.Ogrenciler.CountAsync(ct)),
            new("DanismanAtama", "OBİS", await db.DanismanAtamalari.CountAsync(ct)),
            new("Ders", "OBİS", await db.Dersler.CountAsync(ct)),
            new("SecmeliKurali", "OBİS", await db.SecmeliKurallari.CountAsync(ct)),
            new("OgrenciDers", "OBİS", await db.OgrenciDersleri.CountAsync(ct)),
            new("OgrenciBilgiFormu", "Sistem", await db.OgrenciBilgiFormlari.CountAsync(ct)),
            new("KvkkOnay", "Sistem", await db.KvkkOnaylari.CountAsync(ct)),
            new("DanismanNotu", "Sistem", await db.DanismanNotlari.CountAsync(ct)),
            new("Gorusme", "Sistem", await db.Gorusmeler.CountAsync(ct)),
            new("Kullanici", "Sistem", await db.Users.CountAsync(ct)),
            new("ErisimKaydi", "Kayıt", await db.ErisimKayitlari.CountAsync(ct)),
            new("SenkronKaydi", "Kayıt", await db.SenkronKayitlari.CountAsync(ct)),
        };

        // LINQ sorgusu SQL'e çevrilir; veritabanından sadece sayılar gelir, kayıtların kendisi gelmez.
        var bolumler = await db.Bolumler
            .OrderBy(b => b.Fakulte.Ad).ThenBy(b => b.Ad)
            .Select(b => new BolumOzetiDto(
                b.Fakulte.Ad,
                b.Ad,
                b.Ogrenciler.Count,
                b.Personeller.Count,
                b.Ogrenciler.Count(o => o.BilgiFormu != null)))
            .ToListAsync(ct);

        var degisenSayisi = await db.Ogrenciler.CountAsync(o => o.DanismanAtamalari.Count > 1, ct);

        // Sunum senaryosu: danışmanı değişmiş birkaç öğrenci ve geçmişleri.
        var ornekler = await db.Ogrenciler
            .Where(o => o.DanismanAtamalari.Count > 1)
            .OrderBy(o => o.OgrenciNo)
            .Take(5)
            .Select(o => new
            {
                o.OgrenciNo,
                o.Ad,
                o.Soyad,
                o.Sinif,
                NotSayisi = o.Notlar.Count,
                Gecmis = o.DanismanAtamalari
                    .OrderBy(a => a.BaslangicTarihi)
                    .Select(a => new { a.Personel.Unvan, a.Personel.Ad, a.Personel.Soyad, a.BaslangicTarihi, a.BitisTarihi })
                    .ToList()
            })
            .ToListAsync(ct);

        var ornekDtolar = ornekler
            .Select(o => new OrnekOgrenciDto(
                o.OgrenciNo,
                $"{o.Ad} {o.Soyad}",
                o.Sinif,
                o.Gecmis.Select(g => new AtamaGecmisiDto($"{g.Unvan} {g.Ad} {g.Soyad}", g.BaslangicTarihi, g.BitisTarihi)).ToList(),
                o.NotSayisi))
            .ToList();

        return new VeritabaniOzetiDto(tablolar, bolumler, degisenSayisi, ornekDtolar);
    }
}
