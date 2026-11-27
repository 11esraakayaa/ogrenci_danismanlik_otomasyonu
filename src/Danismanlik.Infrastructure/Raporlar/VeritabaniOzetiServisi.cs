using Danismanlik.Application.Ortak;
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
                o.Sinif,
                Gecmis = o.DanismanAtamalari
                    .OrderBy(a => a.BaslangicTarihi)
                    .Select(a => new { a.Personel.Unvan, a.Personel.Ad, a.Personel.Soyad, a.BaslangicTarihi, a.BitisTarihi })
                    .ToList()
            })
            .ToListAsync(ct);

        var ornekDtolar = ornekler
            .Select(o => new OrnekOgrenciDto(
                o.OgrenciNo,
                o.Sinif,
                o.Gecmis.Select(g => new AtamaGecmisiDto($"{g.Unvan} {g.Ad} {g.Soyad}", g.BaslangicTarihi, g.BitisTarihi)).ToList()))
            .ToList();

        return new VeritabaniOzetiDto(tablolar, bolumler, degisenSayisi, ornekDtolar);
    }

    public async Task<IReadOnlyList<FormDurumuSatiriDto>> FormDurumuAsync(CancellationToken ct = default)
    {
        var esik = DateTime.Now.AddMonths(-6);

        // Her öğrenci için sadece 3 evet/hayır bilgisi okunur, gruplama bellekte yapılır.
        // (Kişisel veri ekrana gelmez: yönetici sadece sayıları görür.)
        var satirlar = await db.Ogrenciler.AsNoTracking()
            .Select(o => new
            {
                Fakulte = o.Bolum.Fakulte.Ad,
                Bolum = o.Bolum.Ad,
                o.Sinif,
                Form = o.BilgiFormu != null,
                Kvkk = o.KvkkOnaylari.Any(),
                Guncel = o.BilgiFormu != null && o.BilgiFormu.SonGuncelleme >= esik
            })
            .ToListAsync(ct);

        return satirlar
            .GroupBy(x => (x.Fakulte, x.Bolum, x.Sinif))
            .OrderBy(g => g.Key.Fakulte).ThenBy(g => g.Key.Bolum).ThenBy(g => g.Key.Sinif)
            .Select(g => new FormDurumuSatiriDto(g.Key.Fakulte, g.Key.Bolum, g.Key.Sinif,
                g.Count(), g.Count(x => x.Form), g.Count(x => x.Kvkk), g.Count(x => x.Guncel)))
            .ToList();
    }

    public async Task<SayfaliSonuc<DanismanDegisikligiDto>> DanismanDegisiklikleriAsync(string? arama, int? bolumId, int sayfa, CancellationToken ct = default)
    {
        const int sayfaBoyutu = 20;
        var q = db.Ogrenciler.AsNoTracking().Where(o => o.DanismanAtamalari.Count > 1);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var a = arama.Trim();
            q = q.Where(o => o.OgrenciNo.Contains(a)); // sadece numarayla: yönetici ada göre öğrenci aramaz
        }
        if (bolumId is int b) q = q.Where(o => o.BolumId == b);

        var toplam = await q.CountAsync(ct);
        sayfa = Math.Clamp(sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)sayfaBoyutu)));

        var ham = await q.OrderBy(o => o.OgrenciNo)
            .Skip((sayfa - 1) * sayfaBoyutu).Take(sayfaBoyutu)
            .Select(o => new
            {
                o.OgrenciNo,
                Bolum = o.Bolum.Ad,
                o.Sinif,
                Gecmis = o.DanismanAtamalari
                    .OrderBy(x => x.BaslangicTarihi)
                    .Select(x => new { x.Personel.Unvan, x.Personel.Ad, x.Personel.Soyad, x.BaslangicTarihi, x.BitisTarihi })
                    .ToList()
            })
            .ToListAsync(ct);

        var kayitlar = ham.Select(o => new DanismanDegisikligiDto(o.OgrenciNo, o.Bolum, o.Sinif,
                o.Gecmis.Select(g => new AtamaGecmisiDto($"{g.Unvan} {g.Ad} {g.Soyad}", g.BaslangicTarihi, g.BitisTarihi)).ToList()))
            .ToList();

        return new SayfaliSonuc<DanismanDegisikligiDto>(kayitlar, toplam, sayfa, sayfaBoyutu);
    }

    public async Task<IReadOnlyList<BolumSecenegiDto>> BolumleriListeleAsync(CancellationToken ct = default) =>
        await db.Bolumler.AsNoTracking().OrderBy(b => b.Ad).Select(b => new BolumSecenegiDto(b.Id, b.Ad)).ToListAsync(ct);
}
