using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Servisler;

public sealed class HesapServisi(DanismanlikDbContext db) : IHesapServisi
{
    public async Task<HesapBilgisiDto?> GetirAsync(KullaniciBaglami k, CancellationToken ct = default)
    {
        var u = await db.Users.AsNoTracking()
            .Where(x => x.Id == k.KullaniciId)
            .Select(x => new
            {
                x.UserName,
                x.AdSoyad,
                x.Email,
                Unvan = x.Personel != null ? x.Personel.Unvan : null,
                Bolum = x.Personel != null ? x.Personel.Bolum.Ad : x.Ogrenci != null ? x.Ogrenci.Bolum.Ad : null,
                Fakulte = x.Personel != null ? x.Personel.Bolum.Fakulte.Ad : x.Ogrenci != null ? x.Ogrenci.Bolum.Fakulte.Ad : null
            })
            .SingleOrDefaultAsync(ct);

        if (u is null) return null;

        // Rol kapsamlarının Id'lerini okunur adlara çevir: "Bölüm Başkanı — Bilgisayar Mühendisliği".
        var bolumIdleri = k.Roller.Where(r => r.KapsamTuru == KapsamTuru.Bolum && r.KapsamId != null).Select(r => r.KapsamId!.Value).ToList();
        var fakulteIdleri = k.Roller.Where(r => r.KapsamTuru == KapsamTuru.Fakulte && r.KapsamId != null).Select(r => r.KapsamId!.Value).ToList();
        var bolumAdlari = await db.Bolumler.Where(b => bolumIdleri.Contains(b.Id)).ToDictionaryAsync(b => b.Id, b => b.Ad, ct);
        var fakulteAdlari = await db.Fakulteler.Where(f => fakulteIdleri.Contains(f.Id)).ToDictionaryAsync(f => f.Id, f => f.Ad, ct);

        var roller = k.Roller.Select(r => new RolBilgisiDto(
            Roller.GorunenAd(r.Rol),
            r.KapsamTuru switch
            {
                KapsamTuru.Bolum when r.KapsamId is int b && bolumAdlari.TryGetValue(b, out var ad) => ad,
                KapsamTuru.Fakulte when r.KapsamId is int f && fakulteAdlari.TryGetValue(f, out var ad) => ad,
                KapsamTuru.Universite => "Tüm üniversite",
                _ => null
            })).ToList();

        var girisler = await db.ErisimKayitlari.AsNoTracking()
            .Where(e => e.KullaniciId == k.KullaniciId && e.Islem == ErisimIslemleri.Giris)
            .OrderByDescending(e => e.Tarih)
            .Take(5)
            .Select(e => new GirisKaydiDto(e.Tarih, e.IpAdresi))
            .ToListAsync(ct);

        return new HesapBilgisiDto(u.UserName ?? "", u.AdSoyad, u.Email, u.Unvan, u.Bolum, u.Fakulte, roller, girisler);
    }

    public Task<OfisBilgisiDto?> OfisGetirAsync(int personelId, CancellationToken ct = default) =>
        OfisSorgusu.GetirAsync(db, personelId, ct);

    public async Task<OfisFormu> OfisFormuGetirAsync(int personelId, CancellationToken ct = default)
    {
        var ofis = await db.DanismanOfisleri.AsNoTracking().SingleOrDefaultAsync(o => o.PersonelId == personelId, ct);
        var saatler = await db.OfisSaatleri.AsNoTracking().Where(s => s.PersonelId == personelId).ToListAsync(ct);

        return new OfisFormu
        {
            Bina = ofis?.Bina ?? "",
            Kat = ofis?.Kat,
            OdaNo = ofis?.OdaNo ?? "",
            DahiliTelefon = ofis?.DahiliTelefon,
            YolTarifi = ofis?.YolTarifi,
            Saatler = Gunler.HaftaIci.Select(g =>
            {
                var s = saatler.FirstOrDefault(x => x.Gun == g);
                return new GunlukSaatSatiri
                {
                    Gun = g,
                    Var = s is not null,
                    Baslangic = s?.Baslangic,
                    Bitis = s?.Bitis,
                    Aciklama = s?.Aciklama
                };
            }).ToList()
        };
    }

    public async Task OfisKaydetAsync(int personelId, OfisFormu form, CancellationToken ct = default)
    {
        var ofis = await db.DanismanOfisleri.SingleOrDefaultAsync(o => o.PersonelId == personelId, ct);
        if (ofis is null)
        {
            ofis = new DanismanOfisi { PersonelId = personelId };
            db.DanismanOfisleri.Add(ofis);
        }

        ofis.Bina = form.Bina.Trim();
        ofis.Kat = Bosalt(form.Kat);
        ofis.OdaNo = form.OdaNo.Trim();
        ofis.DahiliTelefon = Bosalt(form.DahiliTelefon);
        ofis.YolTarifi = Bosalt(form.YolTarifi);
        ofis.SonGuncelleme = DateTime.Now;

        // Var olan satırlar yerinde güncellenir (silip yeniden eklemek yerine):
        // böylece (PersonelId, Gun) benzersiz indeksiyle çakışma riski olmaz.
        var mevcut = await db.OfisSaatleri.Where(s => s.PersonelId == personelId).ToListAsync(ct);
        foreach (var satir in form.Saatler.Where(s => Gunler.HaftaIci.Contains(s.Gun)))
        {
            var kayit = mevcut.FirstOrDefault(m => m.Gun == satir.Gun);
            var gecerli = satir.Var && satir.Baslangic is not null && satir.Bitis is not null && satir.Bitis > satir.Baslangic;

            if (!gecerli)
            {
                if (kayit is not null) db.OfisSaatleri.Remove(kayit);
                continue;
            }

            if (kayit is null)
            {
                kayit = new OfisSaati { PersonelId = personelId, Gun = satir.Gun };
                db.OfisSaatleri.Add(kayit);
            }
            kayit.Baslangic = satir.Baslangic!.Value;
            kayit.Bitis = satir.Bitis!.Value;
            kayit.Aciklama = Bosalt(satir.Aciklama);
        }

        await db.SaveChangesAsync(ct);
    }

    private static string? Bosalt(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

/// <summary>Ofis bilgisini okuyan ortak sorgu: hem "Hesabım" hem öğrencinin "Danışmanım" kartı kullanır.</summary>
internal static class OfisSorgusu
{
    public static async Task<OfisBilgisiDto?> GetirAsync(DanismanlikDbContext db, int personelId, CancellationToken ct)
    {
        var ofis = await db.DanismanOfisleri.AsNoTracking().SingleOrDefaultAsync(o => o.PersonelId == personelId, ct);
        var saatler = await db.OfisSaatleri.AsNoTracking().Where(s => s.PersonelId == personelId).ToListAsync(ct);

        if (ofis is null && saatler.Count == 0) return null;

        // Gün metin olarak saklandığı için veritabanında alfabetik sıralanır; Pazartesi'den başlatmak için bellekte sıralanır.
        var siraliSaatler = saatler
            .OrderBy(s => Gunler.Sira(s.Gun))
            .Select(s => new OfisSaatiDto(s.Gun, s.Baslangic, s.Bitis, s.Aciklama))
            .ToList();

        return new OfisBilgisiDto(ofis?.Bina, ofis?.Kat, ofis?.OdaNo, ofis?.DahiliTelefon, ofis?.YolTarifi, siraliSaatler);
    }
}
