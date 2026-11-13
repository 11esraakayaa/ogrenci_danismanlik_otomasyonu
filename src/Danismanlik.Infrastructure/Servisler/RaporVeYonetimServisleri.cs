using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Application.Ortak;
using Danismanlik.Application.Raporlar;
using Danismanlik.Application.Yonetim;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Servisler;

public sealed class RaporServisi(DanismanlikDbContext db) : IRaporServisi
{
    public async Task<RaporOzetiDto> OzetGetirAsync(KullaniciBaglami k, CancellationToken ct = default)
    {
        var kapsam = OgrenciErisimi.YoneticiKapsami(db, k);
        var ogrenciIdleri = kapsam.Select(o => o.Id);

        var toplam = await kapsam.CountAsync(ct);
        var formlu = await kapsam.CountAsync(o => o.BilgiFormu != null, ct);
        var burs = await kapsam.CountAsync(o => o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci, ct);
        var ekIs = await kapsam.CountAsync(o => o.BilgiFormu != null && o.BilgiFormu.EkIsteCalisiyor, ct);
        var notlu = await kapsam.CountAsync(o => o.Notlar.Any(), ct);

        // Kapsam bölüm/fakülte bazlı olduğu için, kapsamdaki bir bölümün tüm öğrencileri kapsamdadır.
        var bolumler = await db.Bolumler.AsNoTracking()
            .Where(b => kapsam.Any(o => o.BolumId == b.Id))
            .OrderBy(b => b.Fakulte.Ad).ThenBy(b => b.Ad)
            .Select(b => new BolumOzetiDto(
                b.Fakulte.Ad,
                b.Ad,
                b.Ogrenciler.Count(),
                b.Personeller.Count(),
                b.Ogrenciler.Count(o => o.BilgiFormu != null)))
            .ToListAsync(ct);

        // Danışman başına yük: aktif atamaları kapsamdaki öğrencilere ait olan personel.
        var danismanlar = await db.Personeller.AsNoTracking()
            .Where(p => p.DanismanAtamalari.Any(a => a.BitisTarihi == null && ogrenciIdleri.Contains(a.OgrenciId)))
            // Sıralama projeksiyondan ÖNCE yapılır: EF Core, record yapıcısına (constructor) çevrilmiş
            // bir alanı SQL'e çeviremez.
            .OrderByDescending(p => p.DanismanAtamalari.Count(a => a.BitisTarihi == null && ogrenciIdleri.Contains(a.OgrenciId)))
            .Select(p => new DanismanYukuDto(
                p.Id,
                p.Unvan + " " + p.Ad + " " + p.Soyad,
                p.DanismanAtamalari.Count(a => a.BitisTarihi == null && ogrenciIdleri.Contains(a.OgrenciId)),
                p.DanismanAtamalari.Count(a => a.BitisTarihi == null && ogrenciIdleri.Contains(a.OgrenciId) && a.Ogrenci.BilgiFormu != null),
                db.DanismanNotlari.Count(n => n.YazanPersonelId == p.Id)))
            .ToListAsync(ct);

        return new RaporOzetiDto(toplam, formlu, burs, ekIs, notlu, bolumler, danismanlar);
    }

    public async Task<DanismanOzetiDto?> DanismanGetirAsync(KullaniciBaglami k, int personelId, CancellationToken ct = default)
    {
        // Yetki: danışmanın bölümü, yöneticinin bölüm/fakülte kapsamında olmalı.
        var bolumler = k.KapsamIdleri(Roller.BolumBaskani, KapsamTuru.Bolum);
        var fakulteler = k.KapsamIdleri(Roller.FakulteYoneticisi, KapsamTuru.Fakulte);

        var p = await db.Personeller.AsNoTracking()
            .Where(x => x.Id == personelId && (bolumler.Contains(x.BolumId) || fakulteler.Contains(x.Bolum.FakulteId)))
            .Select(x => new { x.Id, TamAd = x.Unvan + " " + x.Ad + " " + x.Soyad, x.Eposta, Bolum = x.Bolum.Ad })
            .SingleOrDefaultAsync(ct);

        if (p is null) return null;
        return new DanismanOzetiDto(p.Id, p.TamAd, p.Eposta, p.Bolum, await OfisSorgusu.GetirAsync(db, p.Id, ct));
    }
}

public sealed class YonetimServisi(DanismanlikDbContext db) : IYonetimServisi
{
    private const int SayfaBoyutu = 25;

    public async Task<SayfaliSonuc<KullaniciSatiriDto>> KullanicilariListeleAsync(string? arama, string? rol, int sayfa, CancellationToken ct = default)
    {
        var q = db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var a = arama.Trim();
            q = q.Where(u => u.UserName!.Contains(a) || u.AdSoyad.Contains(a));
        }

        if (!string.IsNullOrWhiteSpace(rol))
            q = q.Where(u => u.Roller.Any(r => r.Rol.Name == rol));

        var toplam = await q.CountAsync(ct);
        sayfa = Math.Clamp(sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu)));

        var ham = await q.OrderBy(u => u.UserName)
            .Skip((sayfa - 1) * SayfaBoyutu).Take(SayfaBoyutu)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.AdSoyad,
                u.Aktif,
                Bolum = u.Personel != null ? u.Personel.Bolum.Ad : u.Ogrenci != null ? u.Ogrenci.Bolum.Ad : null,
                Roller = u.Roller.Select(r => r.Rol.Name).ToList()
            })
            .ToListAsync(ct);

        var satirlar = ham
            .Select(u => new KullaniciSatiriDto(u.Id, u.UserName ?? "", u.AdSoyad, u.Bolum, u.Roller.Select(r => r ?? "").ToList(), u.Aktif))
            .ToList();

        return new SayfaliSonuc<KullaniciSatiriDto>(satirlar, toplam, sayfa, SayfaBoyutu);
    }

    public async Task<bool> AktiflikDegistirAsync(int kullaniciId, CancellationToken ct = default)
    {
        var u = await db.Users.SingleOrDefaultAsync(x => x.Id == kullaniciId, ct);
        if (u is null) return false;

        u.Aktif = !u.Aktif;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ErisimKayitlariSonucu> ErisimKayitlariAsync(ErisimFiltre f, CancellationToken ct = default)
    {
        var q = from e in db.ErisimKayitlari.AsNoTracking()
                join u in db.Users on e.KullaniciId equals u.Id
                join o in db.Ogrenciler on e.OgrenciId equals (int?)o.Id into og
                from o in og.DefaultIfEmpty()
                select new { e, u, o };

        if (!string.IsNullOrWhiteSpace(f.Arama))
        {
            var a = f.Arama.Trim();
            q = q.Where(x => x.u.AdSoyad.Contains(a) || x.u.UserName!.Contains(a) || (x.e.IpAdresi != null && x.e.IpAdresi.Contains(a))
                          || (x.o != null && (x.o.OgrenciNo.Contains(a) || (x.o.Ad + " " + x.o.Soyad).Contains(a))));
        }

        if (!string.IsNullOrWhiteSpace(f.Rol))
            q = q.Where(x => x.u.Roller.Any(r => r.Rol.Name == f.Rol));

        if (f.Baslangic is DateTime bas)
            q = q.Where(x => x.e.Tarih >= bas.Date);

        // Bitiş günü dahil: o günün sonuna kadar olan kayıtlar.
        if (f.Bitis is DateTime bit)
        {
            var sinir = bit.Date.AddDays(1);
            q = q.Where(x => x.e.Tarih < sinir);
        }

        // Özet sayılar işlem filtresinden ÖNCE hesaplanır: kullanıcı türler arasında geçiş yaparken sayıları görür.
        var giris = await q.CountAsync(x => x.e.Islem == ErisimIslemleri.Giris, ct);
        var goruntuleme = await q.CountAsync(x => x.e.Islem == ErisimIslemleri.OgrenciDetay, ct);
        var disa = await q.CountAsync(x => x.e.Islem.StartsWith(ErisimIslemleri.DisaAktarim), ct);

        q = f.Islem switch
        {
            "giris" => q.Where(x => x.e.Islem == ErisimIslemleri.Giris),
            "goruntuleme" => q.Where(x => x.e.Islem == ErisimIslemleri.OgrenciDetay),
            "disa-aktarma" => q.Where(x => x.e.Islem.StartsWith(ErisimIslemleri.DisaAktarim)),
            _ => q
        };

        var toplam = await q.CountAsync(ct);
        var sayfa = Math.Clamp(f.Sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu)));

        var kayitlar = await q.OrderByDescending(x => x.e.Tarih)
            .Skip((sayfa - 1) * SayfaBoyutu).Take(SayfaBoyutu)
            .Select(x => new ErisimKaydiDto(
                x.e.Tarih,
                x.u.AdSoyad,
                x.u.UserName ?? "",
                x.o != null ? x.o.OgrenciNo : null,
                x.o != null ? x.o.Ad + " " + x.o.Soyad : null,
                x.e.Islem,
                x.e.IpAdresi))
            .ToListAsync(ct);

        return new ErisimKayitlariSonucu(
            new SayfaliSonuc<ErisimKaydiDto>(kayitlar, toplam, sayfa, SayfaBoyutu),
            giris, goruntuleme, disa);
    }

    public async Task<IReadOnlyList<SenkronKaydiDto>> SenkronKayitlariAsync(CancellationToken ct = default) =>
        await db.SenkronKayitlari.AsNoTracking()
            .OrderByDescending(s => s.Baslangic)
            .Take(50)
            .Select(s => new SenkronKaydiDto(s.Baslangic, s.Bitis, s.Durum, s.Eklenen, s.Guncellenen, s.AtamaDegisikligi, s.HataMesaji))
            .ToListAsync(ct);
}
