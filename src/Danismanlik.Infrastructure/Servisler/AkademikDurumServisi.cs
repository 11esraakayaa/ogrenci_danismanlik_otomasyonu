using Danismanlik.Application.Akademik;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Servisler;

/// <summary>
/// Öğrencinin müfredatını ve transkriptini veritabanından okur, kontrolü <see cref="AkademikAnaliz"/>'e bırakır.
/// Yetki: danışman/yönetici için OgrenciErisimi; öğrenci sadece kendi kaydını görür.
/// </summary>
public sealed class AkademikDurumServisi(DanismanlikDbContext db) : IAkademikDurumServisi
{
    public async Task<AkademikDurumDto?> GetirAsync(KullaniciBaglami k, int ogrenciId, CancellationToken ct = default)
    {
        var ogr = await OgrenciErisimi.Erisilebilir(db, k)
            .Where(o => o.Id == ogrenciId)
            .Select(o => new { o.Id, o.BolumId, o.Sinif })
            .SingleOrDefaultAsync(ct);

        return ogr is null ? null : await HesaplaAsync(ogr.Id, ogr.BolumId, ogr.Sinif, ct);
    }

    public async Task<AkademikDurumDto?> KendiDurumumAsync(KullaniciBaglami k, CancellationToken ct = default)
    {
        if (k.OgrenciId is not int id) return null;
        var ogr = await db.Ogrenciler
            .Where(o => o.Id == id)
            .Select(o => new { o.Id, o.BolumId, o.Sinif })
            .SingleOrDefaultAsync(ct);

        return ogr is null ? null : await HesaplaAsync(ogr.Id, ogr.BolumId, ogr.Sinif, ct);
    }

    private async Task<AkademikDurumDto> HesaplaAsync(int ogrenciId, int bolumId, byte sinif, CancellationToken ct)
    {
        var (yil, donem) = AkademikTakvim.Simdiki(DateTime.Now);
        var yariyil = AkademikTakvim.SimdikiYariyil(sinif, donem);

        var mufredat = await db.Dersler.AsNoTracking()
            .Where(d => d.BolumId == bolumId)
            .Select(d => new MufredatSatiri(d.Id, d.Kod, d.Ad, d.Yariyil, d.Tur, d.Akts))
            .ToListAsync(ct);

        var kurallar = await db.SecmeliKurallari.AsNoTracking()
            .Where(s => s.BolumId == bolumId)
            .Select(s => new KuralSatiri(s.Yariyil, s.Tur, s.GerekenAdet))
            .ToListAsync(ct);

        var transkript = await db.OgrenciDersleri.AsNoTracking()
            .Where(x => x.OgrenciId == ogrenciId)
            .Select(x => new TranskriptSatiri(x.DersId, x.AkademikYil, x.Donem, x.HarfNotu, x.Durum))
            .ToListAsync(ct);

        return AkademikAnaliz.Hesapla(yariyil, $"{yil} {donem.Ad()}", mufredat, kurallar, transkript);
    }
}
