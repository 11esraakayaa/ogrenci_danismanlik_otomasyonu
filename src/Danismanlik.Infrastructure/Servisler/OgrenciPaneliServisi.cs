using Danismanlik.Application.OgrenciPaneli;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Servisler;

/// <summary>Öğrencinin kendi verisi üzerindeki işlemler. Her metot sadece öğrencinin kendi Id'siyle çağrılır.</summary>
public sealed class OgrenciPaneliServisi(DanismanlikDbContext db) : IOgrenciPaneliServisi
{
    public async Task<OgrenciProfilDto?> ProfilGetirAsync(int ogrenciId, CancellationToken ct = default)
    {
        var o = await db.Ogrenciler.AsNoTracking()
            .Where(x => x.Id == ogrenciId)
            .Select(x => new
            {
                x.Id,
                x.OgrenciNo,
                AdSoyad = x.Ad + " " + x.Soyad,
                Bolum = x.Bolum.Ad,
                Fakulte = x.Bolum.Fakulte.Ad,
                x.Sinif,
                Danisman = x.DanismanAtamalari
                    .Where(a => a.BitisTarihi == null)
                    .Select(a => new { a.PersonelId, TamAd = a.Personel.Unvan + " " + a.Personel.Ad + " " + a.Personel.Soyad, a.Personel.Eposta, Bolum = a.Personel.Bolum.Ad })
                    .FirstOrDefault(),
                FormVar = x.BilgiFormu != null,
                FormTarihi = x.BilgiFormu != null ? (DateTime?)x.BilgiFormu.SonGuncelleme : null,
                FotoVar = x.BilgiFormu != null && x.BilgiFormu.FotografYolu != null,
                Kvkk = x.KvkkOnaylari.OrderByDescending(v => v.OnayTarihi).Select(v => (DateTime?)v.OnayTarihi).FirstOrDefault()
            })
            .SingleOrDefaultAsync(ct);

        if (o is null) return null;

        // Danışmanın ofisi ve görüşme saatleri: öğrenci danışmanını kolayca bulabilsin.
        var ofis = o.Danisman is null ? null : await OfisSorgusu.GetirAsync(db, o.Danisman.PersonelId, ct);

        return new OgrenciProfilDto(
            o.Id, o.OgrenciNo, o.AdSoyad, o.Bolum, o.Fakulte, o.Sinif,
            o.Danisman is null ? null : new DanismanimDto(o.Danisman.TamAd, o.Danisman.Eposta, o.Danisman.Bolum, ofis),
            o.FormVar, o.FormTarihi, o.FotoVar, o.Kvkk);
    }

    public Task<bool> KvkkOnayliMiAsync(int ogrenciId, CancellationToken ct = default) =>
        db.KvkkOnaylari.AnyAsync(v => v.OgrenciId == ogrenciId && v.MetinSurumu == Kvkk.GuncelSurum, ct);

    public async Task KvkkOnaylaAsync(int ogrenciId, string? ipAdresi, CancellationToken ct = default)
    {
        if (await KvkkOnayliMiAsync(ogrenciId, ct)) return;

        db.KvkkOnaylari.Add(new KvkkOnay
        {
            OgrenciId = ogrenciId,
            MetinSurumu = Kvkk.GuncelSurum,
            OnayTarihi = DateTime.Now,
            IpAdresi = ipAdresi
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<BilgiFormuDto?> FormGetirAsync(int ogrenciId, CancellationToken ct = default)
    {
        var f = await db.OgrenciBilgiFormlari.AsNoTracking().SingleOrDefaultAsync(x => x.OgrenciId == ogrenciId, ct);
        return f is null ? null : FormEslestirici.DtoyaCevir(f);
    }

    public async Task FormKaydetAsync(int ogrenciId, BilgiFormuDto form, CancellationToken ct = default)
    {
        var f = await db.OgrenciBilgiFormlari.SingleOrDefaultAsync(x => x.OgrenciId == ogrenciId, ct);
        if (f is null)
        {
            f = new OgrenciBilgiFormu { OgrenciId = ogrenciId };
            db.OgrenciBilgiFormlari.Add(f);
        }

        FormEslestirici.Uygula(form, f);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> FotografAdiKaydetAsync(int ogrenciId, string dosyaAdi, CancellationToken ct = default)
    {
        var f = await db.OgrenciBilgiFormlari.SingleOrDefaultAsync(x => x.OgrenciId == ogrenciId, ct);
        if (f is null) return false;

        f.FotografYolu = dosyaAdi;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public Task<string?> FotografAdiGetirAsync(int ogrenciId, CancellationToken ct = default) =>
        db.OgrenciBilgiFormlari.Where(x => x.OgrenciId == ogrenciId).Select(x => x.FotografYolu).SingleOrDefaultAsync(ct);
}
