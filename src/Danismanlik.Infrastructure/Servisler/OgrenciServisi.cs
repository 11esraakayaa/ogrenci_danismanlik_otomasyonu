using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Application.OgrenciPaneli;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Application.Ortak;
using Danismanlik.Application.Raporlar;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Servisler;

public sealed class OgrenciServisi(DanismanlikDbContext db, IErisimKaydiServisi erisim) : IOgrenciServisi
{
    public async Task<SayfaliSonuc<OgrenciListeDto>> ListeleAsync(
        KullaniciBaglami k, OgrenciFiltre f, int sayfaBoyutu = 24, CancellationToken ct = default)
    {
        var q = Filtrele(OgrenciErisimi.Erisilebilir(db, k, f.Kapsam).AsNoTracking(), f);
        var esik = DateTime.Now.AddDays(-Oncelik.DevamsizlikGunSiniri);
        var ek = Application.Akademik.AkademikTakvim.YariyilEki(Application.Akademik.AkademikTakvim.Simdiki(DateTime.Now).Donem);
        // tinyint sütunlarla negatif sayı toplanamaz: eki iki tarafa pozitif dağıt (bkz. OgrenciErisimi.ZorunluDersEksikMi).
        var geri = (byte)Math.Max(0, -ek);
        var ileri = (byte)Math.Max(0, ek);

        var toplam = await q.CountAsync(ct);
        var sayfa = Math.Clamp(f.Sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)sayfaBoyutu)));

        var kayitlar = await q
            .OrderBy(o => o.Sinif).ThenBy(o => o.Ad).ThenBy(o => o.Soyad)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(o => new OgrenciListeDto(
                o.Id,
                o.OgrenciNo,
                o.Ad + " " + o.Soyad,
                o.Sinif,
                o.Bolum.Ad,
                o.BilgiFormu != null,
                o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci,
                o.BilgiFormu != null && o.BilgiFormu.EkIsteCalisiyor,
                o.BilgiFormu != null && o.BilgiFormu.FotografYolu != null,
                o.BilgiFormu != null ? o.BilgiFormu.CepTelefonu : null,
                o.DanismanAtamalari
                    .Where(a => a.BitisTarihi == null)
                    .Select(a => a.Personel.Unvan + " " + a.Personel.Ad + " " + a.Personel.Soyad)
                    .FirstOrDefault(),
                o.Notlar.Count(),
                // Öncelikli takip kuralı (OgrenciErisimi.OncelikliMi ile aynı kural; EF bir ifadeyi
                // projeksiyon içinde yeniden kullanamadığı için burada açık yazılmıştır).
                (o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci
                    && (o.BilgiFormu.GelirAraligi == GelirAraligi.AsgariUcretinAltinda || o.BilgiFormu.EkIsteCalisiyor))
                || o.Notlar.Any(n => n.Kategori == NotKategorisi.Devamsizlik && n.OlusturmaTarihi >= esik),
                // Müfredat kontrolü (OgrenciErisimi.ZorunluDersEksikMi ile aynı kural).
                o.Bolum.Dersler.Any(d => d.Tur == DersTuru.Zorunlu && d.Yariyil + geri < o.Sinif * 2 + ileri
                    && !o.Dersler.Any(od => od.DersId == d.Id
                        && (od.Durum == DersDurumu.Gecti || od.Durum == DersDurumu.KosulluGecti || od.Durum == DersDurumu.DevamEdiyor)))))
            .ToListAsync(ct);

        return new SayfaliSonuc<OgrenciListeDto>(kayitlar, toplam, sayfa, sayfaBoyutu);
    }

    public async Task<IReadOnlyList<string>> EpostaListesiAsync(KullaniciBaglami k, OgrenciFiltre f, CancellationToken ct = default)
    {
        var numaralar = await Filtrele(OgrenciErisimi.Erisilebilir(db, k, f.Kapsam).AsNoTracking(), f)
            .OrderBy(o => o.OgrenciNo)
            .Select(o => o.OgrenciNo)
            .ToListAsync(ct);
        return numaralar.Select(OgrenciEpostasi.Uret).ToList();
    }

    /// <summary>Liste, e-posta listesi ve dışa aktarma aynı filtre kurallarını kullanır.</summary>
    private static IQueryable<Ogrenci> Filtrele(IQueryable<Ogrenci> q, OgrenciFiltre f)
    {
        if (!string.IsNullOrWhiteSpace(f.Arama))
        {
            var a = f.Arama.Trim();
            q = q.Where(o => o.OgrenciNo.Contains(a) || (o.Ad + " " + o.Soyad).Contains(a));
        }

        if (f.Sinif is byte sinif) q = q.Where(o => o.Sinif == sinif);

        if (f.DanismanId is int danismanId)
            q = q.Where(o => o.DanismanAtamalari.Any(a => a.BitisTarihi == null && a.PersonelId == danismanId));

        return f.Durum switch
        {
            "form-eksik" => q.Where(o => o.BilgiFormu == null),
            "burs" => q.Where(o => o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci),
            "ek-is" => q.Where(o => o.BilgiFormu != null && o.BilgiFormu.EkIsteCalisiyor),
            "not-var" => q.Where(o => o.Notlar.Any()),
            "staj" => q.Where(o => o.Notlar.Any(n => n.Kategori == NotKategorisi.StajArayisi)),
            "is" => q.Where(o => o.Notlar.Any(n => n.Kategori == NotKategorisi.IsArayisi)),
            "oncelikli" => q.Where(OgrenciErisimi.OncelikliMi(DateTime.Now.AddDays(-Oncelik.DevamsizlikGunSiniri))),
            "ders-eksik" => q.Where(OgrenciErisimi.ZorunluDersEksikMi()),
            _ => q
        };
    }

    public async Task<OgrenciOzetDto> OzetAsync(KullaniciBaglami k, string? kapsam, int? danismanId = null, CancellationToken ct = default)
    {
        var q = OgrenciErisimi.Erisilebilir(db, k, kapsam);
        if (danismanId is int d)
            q = q.Where(o => o.DanismanAtamalari.Any(a => a.BitisTarihi == null && a.PersonelId == d));
        return new OgrenciOzetDto(
            await q.CountAsync(ct),
            await q.CountAsync(o => o.BilgiFormu == null, ct),
            await q.CountAsync(o => o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci, ct),
            await q.CountAsync(o => o.BilgiFormu != null && o.BilgiFormu.EkIsteCalisiyor, ct),
            await q.CountAsync(OgrenciErisimi.OncelikliMi(DateTime.Now.AddDays(-Oncelik.DevamsizlikGunSiniri)), ct),
            await q.CountAsync(OgrenciErisimi.ZorunluDersEksikMi(), ct));
    }

    public Task<bool> ErisebilirMiAsync(KullaniciBaglami k, int ogrenciId, CancellationToken ct = default) =>
        OgrenciErisimi.Erisilebilir(db, k).AnyAsync(o => o.Id == ogrenciId, ct);

    public async Task<OgrenciDetayDto?> DetayGetirAsync(KullaniciBaglami k, int ogrenciId, string? ipAdresi, CancellationToken ct = default)
    {
        var o = await OgrenciErisimi.Erisilebilir(db, k)
            .AsNoTracking()
            .Where(x => x.Id == ogrenciId)
            .Select(x => new
            {
                x.Id,
                x.OgrenciNo,
                AdSoyad = x.Ad + " " + x.Soyad,
                x.Sinif,
                x.KayitDurumu,
                Bolum = x.Bolum.Ad,
                Fakulte = x.Bolum.Fakulte.Ad,
                Form = x.BilgiFormu,
                Kvkk = x.KvkkOnaylari.OrderByDescending(v => v.OnayTarihi).Select(v => (DateTime?)v.OnayTarihi).FirstOrDefault(),
                Aktif = x.DanismanAtamalari
                    .Where(a => a.BitisTarihi == null)
                    .Select(a => new { a.PersonelId, Ad = a.Personel.Unvan + " " + a.Personel.Ad + " " + a.Personel.Soyad, a.Personel.Eposta })
                    .FirstOrDefault()
            })
            .SingleOrDefaultAsync(ct);

        if (o is null) return null;

        var notlar = await db.DanismanNotlari.AsNoTracking()
            .Where(n => n.OgrenciId == ogrenciId)
            .OrderByDescending(n => n.OlusturmaTarihi)
            .Select(n => new NotDto(n.Id, n.Kategori, n.Icerik, n.OlusturmaTarihi,
                n.YazanPersonel.Unvan + " " + n.YazanPersonel.Ad + " " + n.YazanPersonel.Soyad, n.YazanPersonelId))
            .ToListAsync(ct);

        var gorusmeler = await db.Gorusmeler.AsNoTracking()
            .Where(g => g.OgrenciId == ogrenciId)
            .OrderByDescending(g => g.Tarih)
            .Select(g => new GorusmeDto(g.Id, g.Tarih, g.Konu, g.Sonuc,
                g.Personel.Unvan + " " + g.Personel.Ad + " " + g.Personel.Soyad))
            .ToListAsync(ct);

        var atamalar = await db.DanismanAtamalari.AsNoTracking()
            .Where(a => a.OgrenciId == ogrenciId)
            .OrderByDescending(a => a.BaslangicTarihi)
            .Select(a => new AtamaGecmisiDto(a.Personel.Unvan + " " + a.Personel.Ad + " " + a.Personel.Soyad, a.BaslangicTarihi, a.BitisTarihi))
            .ToListAsync(ct);

        // KVKK: kişisel veriye her bakış kayıt altına alınır.
        await erisim.KaydetAsync(k.KullaniciId, ogrenciId, ErisimIslemleri.OgrenciDetay, ipAdresi, ct);

        return new OgrenciDetayDto(
            o.Id, o.OgrenciNo, o.AdSoyad, o.Sinif, o.KayitDurumu, o.Bolum, o.Fakulte,
            o.Form is null ? null : FormEslestirici.DtoyaCevir(o.Form),
            o.Form?.SonGuncelleme,
            o.Form?.FotografYolu is not null,
            o.Kvkk,
            o.Aktif?.Ad, o.Aktif?.PersonelId, o.Aktif?.Eposta,
            notlar, gorusmeler, atamalar);
    }
}

public sealed class NotServisi(DanismanlikDbContext db) : INotServisi
{
    public async Task<bool> NotEkleAsync(KullaniciBaglami k, int ogrenciId, Domain.Sabitler.NotKategorisi kategori, string icerik, CancellationToken ct = default)
    {
        if (k.PersonelId is not int personelId || string.IsNullOrWhiteSpace(icerik)) return false;
        if (!await OgrenciErisimi.Erisilebilir(db, k).AnyAsync(o => o.Id == ogrenciId, ct)) return false;

        db.DanismanNotlari.Add(new DanismanNotu
        {
            OgrenciId = ogrenciId,
            YazanPersonelId = personelId,
            Kategori = kategori,
            Icerik = icerik.Trim(),
            OlusturmaTarihi = DateTime.Now
        });
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> NotSilAsync(KullaniciBaglami k, int notId, CancellationToken ct = default)
    {
        var not = await db.DanismanNotlari.SingleOrDefaultAsync(n => n.Id == notId, ct);
        if (not is null || not.YazanPersonelId != k.PersonelId) return false;

        not.SilindiMi = true;
        not.GuncellemeTarihi = DateTime.Now;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> GorusmeEkleAsync(KullaniciBaglami k, int ogrenciId, DateTime tarih, string konu, string? sonuc, CancellationToken ct = default)
    {
        if (k.PersonelId is not int personelId || string.IsNullOrWhiteSpace(konu)) return false;
        if (!await OgrenciErisimi.Erisilebilir(db, k).AnyAsync(o => o.Id == ogrenciId, ct)) return false;

        db.Gorusmeler.Add(new Gorusme
        {
            OgrenciId = ogrenciId,
            PersonelId = personelId,
            Tarih = tarih,
            Konu = konu.Trim(),
            Sonuc = string.IsNullOrWhiteSpace(sonuc) ? null : sonuc.Trim()
        });
        await db.SaveChangesAsync(ct);
        return true;
    }
}

/// <summary>Veritabanı varlığı ile form modeli arasında alan alan kopyalama.</summary>
internal static class FormEslestirici
{
    public static BilgiFormuDto DtoyaCevir(OgrenciBilgiFormu f) => new()
    {
        CepTelefonu = f.CepTelefonu,
        Eposta = f.Eposta,
        Adres = f.Adres,
        Il = f.Il,
        AcilDurumKisi = f.AcilDurumKisi,
        AcilDurumTelefon = f.AcilDurumTelefon,
        BarinmaTuru = f.BarinmaTuru,
        GelirAraligi = f.GelirAraligi,
        BursDurumu = f.BursDurumu,
        BursIhtiyaci = f.BursIhtiyaci,
        EkIsteCalisiyor = f.EkIsteCalisiyor,
        EkIsAciklamasi = f.EkIsAciklamasi,
        IlgiAlanlari = f.IlgiAlanlari,
        KariyerHedefi = f.KariyerHedefi
    };

    public static void Uygula(BilgiFormuDto d, OgrenciBilgiFormu f)
    {
        f.CepTelefonu = d.CepTelefonu.Trim();
        f.Eposta = Bosalt(d.Eposta);
        f.Adres = Bosalt(d.Adres);
        f.Il = Bosalt(d.Il);
        f.AcilDurumKisi = Bosalt(d.AcilDurumKisi);
        f.AcilDurumTelefon = Bosalt(d.AcilDurumTelefon);
        f.BarinmaTuru = d.BarinmaTuru;
        f.GelirAraligi = d.GelirAraligi;
        f.BursDurumu = Bosalt(d.BursDurumu);
        f.BursIhtiyaci = d.BursIhtiyaci;
        f.EkIsteCalisiyor = d.EkIsteCalisiyor;
        f.EkIsAciklamasi = d.EkIsteCalisiyor ? Bosalt(d.EkIsAciklamasi) : null;
        f.IlgiAlanlari = Bosalt(d.IlgiAlanlari);
        f.KariyerHedefi = Bosalt(d.KariyerHedefi);
        f.SonGuncelleme = DateTime.Now;
    }

    private static string? Bosalt(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
