using System.Security.Claims;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Application.Kimlik;

public sealed record RolKapsami(string Rol, KapsamTuru? KapsamTuru, int? KapsamId);

/// <summary>
/// Giriş yapmış kullanıcının kim olduğu ve neyi görmeye yetkili olduğu.
/// Servisler yetki kararını bu nesneye bakarak verir; böylece yetki kuralları tek yerde toplanır.
/// </summary>
public sealed class KullaniciBaglami
{
    public required int KullaniciId { get; init; }
    public required string AdSoyad { get; init; }
    public int? PersonelId { get; init; }
    public int? OgrenciId { get; init; }
    /// <summary>AKTİF roldeki yetkiler. Çoklu rolü olan kullanıcıda sadece seçtiği rol buradadır.</summary>
    public required IReadOnlyList<RolKapsami> Roller { get; init; }

    /// <summary>Kullanıcının sahip olduğu tüm rol adları (rol değiştirme menüsü için). Yetki kararında KULLANILMAZ.</summary>
    public IReadOnlyList<string> TumRoller { get; init; } = [];

    public bool BirdenFazlaRolVar => TumRoller.Count > 1;

    public bool RolVarMi(string rol) => Roller.Any(r => r.Rol == rol);

    /// <summary>Örn. bölüm başkanının başkanı olduğu bölümlerin Id'leri.</summary>
    public List<int> KapsamIdleri(string rol, KapsamTuru tur) =>
        Roller.Where(r => r.Rol == rol && r.KapsamTuru == tur && r.KapsamId != null)
              .Select(r => r.KapsamId!.Value)
              .ToList();

    /// <summary>Bölüm veya fakülte çapında öğrenci görebilen bir yönetici rolü var mı?</summary>
    public bool KapsamliYoneticiMi => RolVarMi(Domain.Sabitler.Roller.BolumBaskani) || RolVarMi(Domain.Sabitler.Roller.FakulteYoneticisi);
}

public interface IKullaniciBaglamiSaglayici
{
    /// <summary>Oturumdaki kullanıcının bağlamı; giriş yapılmamışsa null. Aynı istek içinde bir kez sorgulanır.</summary>
    Task<KullaniciBaglami?> GetirAsync(ClaimsPrincipal kullanici, CancellationToken ct = default);
}

public interface IErisimKaydiServisi
{
    /// <summary>KVKK erişim kaydı: kim, hangi öğrenci için, ne yaptı.</summary>
    Task KaydetAsync(int kullaniciId, int? ogrenciId, string islem, string? ipAdresi, CancellationToken ct = default);
}
