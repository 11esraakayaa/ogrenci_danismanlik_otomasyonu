using System.Security.Claims;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;

namespace Danismanlik.Infrastructure.Kimlik;

/// <summary>
/// Oturum çerezindeki kullanıcı Id'sinden kullanıcının rol ve kapsamlarını veritabanından okur.
/// Scoped kayıtlıdır: bir HTTP isteği boyunca sonuç saklanır, aynı istekte tekrar sorgulanmaz.
/// </summary>
public sealed class KullaniciBaglamiSaglayici(DanismanlikDbContext db) : IKullaniciBaglamiSaglayici
{
    private KullaniciBaglami? _onbellek;

    public async Task<KullaniciBaglami?> GetirAsync(ClaimsPrincipal kullanici, CancellationToken ct = default)
    {
        if (_onbellek is not null) return _onbellek;

        var idMetni = kullanici.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idMetni, out var id)) return null;

        var k = await db.Users.AsNoTracking()
            .Where(u => u.Id == id && u.Aktif)
            .Select(u => new
            {
                u.Id,
                u.AdSoyad,
                u.PersonelId,
                u.OgrenciId,
                Roller = u.Roller.Select(r => new { Ad = r.Rol.Name, r.KapsamTuru, r.KapsamId }).ToList()
            })
            .SingleOrDefaultAsync(ct);

        if (k is null) return null;

        var tumu = k.Roller.Select(r => new RolKapsami(r.Ad ?? "", r.KapsamTuru, r.KapsamId)).ToList();

        // Rol değiştirme: oturumdaki rol claim'leri aktif role göre süzülmüştür (Web/Kimlik/AktifRolDonusumu).
        // Veritabanındaki rollerden sadece oturumda kalanlar yetki için kullanılır.
        var aktifler = tumu.Where(r => kullanici.IsInRole(r.Rol)).ToList();

        _onbellek = new KullaniciBaglami
        {
            KullaniciId = k.Id,
            AdSoyad = k.AdSoyad,
            PersonelId = k.PersonelId,
            OgrenciId = k.OgrenciId,
            Roller = aktifler.Count > 0 ? aktifler : tumu,
            TumRoller = tumu.Select(r => r.Rol).Distinct().ToList()
        };
        return _onbellek;
    }
}

public sealed class ErisimKaydiServisi(DanismanlikDbContext db) : IErisimKaydiServisi
{
    public async Task KaydetAsync(int kullaniciId, int? ogrenciId, string islem, string? ipAdresi, CancellationToken ct = default)
    {
        db.ErisimKayitlari.Add(new ErisimKaydi
        {
            KullaniciId = kullaniciId,
            OgrenciId = ogrenciId,
            Islem = islem,
            Tarih = DateTime.Now,
            IpAdresi = ipAdresi
        });
        await db.SaveChangesAsync(ct);
    }
}
