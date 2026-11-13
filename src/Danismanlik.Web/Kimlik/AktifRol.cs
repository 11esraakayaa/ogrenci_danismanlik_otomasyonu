using System.Security.Claims;
using Danismanlik.Domain.Sabitler;
using Microsoft.AspNetCore.Authentication;

namespace Danismanlik.Web.Kimlik;

/// <summary>
/// ROL DEĞİŞTİRME. Bir hoca hem danışman hem bölüm başkanı (hatta dekan) olabilir. Hepsini aynı anda
/// açık tutmak yerine kullanıcı bir "aktif rol" seçer ve sistem onu sadece o rolle tanır:
/// menü, yetki ([Authorize(Roles=...)]) ve görebildiği öğrenciler o role göre belirlenir.
///
/// Nasıl çalışır?
///  1. Seçilen rol küçük bir çerezde tutulur (Danismanlik.AktifRol).
///  2. Her istekte <see cref="AktifRolDonusumu"/> oturumdaki rol listesinden SADECE aktif rolü bırakır.
///  3. Çerez değiştirilse bile kullanıcıya ait olmayan bir rol eklenemez: dönüşüm sadece ÇIKARIR, asla eklemez.
/// </summary>
public static class AktifRol
{
    public const string CerezAdi = "Danismanlik.AktifRol";

    /// <summary>Kullanıcının sahip olduğu TÜM roller bu claim ile taşınır (rol seçici menüsü için).</summary>
    public const string SecenekClaim = "danismanlik:rol-secenegi";

    /// <summary>Çerez yoksa hangi rolle açılır: önce yönetici rolleri.</summary>
    private static readonly string[] Oncelik =
        [Roller.FakulteYoneticisi, Roller.BolumBaskani, Roller.Danisman, Roller.SistemYoneticisi, Roller.Ogrenci];

    public static string Sec(IReadOnlyCollection<string> roller, string? istenen) =>
        istenen is not null && roller.Contains(istenen)
            ? istenen
            : Oncelik.FirstOrDefault(roller.Contains) ?? roller.First();

    public static IReadOnlyList<string> Secenekler(ClaimsPrincipal kullanici) =>
        kullanici.FindAll(SecenekClaim).Select(c => c.Value).Distinct().ToList();

    public static CookieOptions CerezAyarlari(bool https) => new()
    {
        HttpOnly = true,
        Secure = https,
        SameSite = SameSiteMode.Lax,
        IsEssential = true,
        Expires = DateTimeOffset.Now.AddDays(30)
    };
}

public sealed class AktifRolDonusumu(IHttpContextAccessor http) : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        // Aynı istekte birden fazla çağrılabilir; ikinci kez dönüştürülmez.
        if (principal.Identity?.IsAuthenticated != true || principal.HasClaim(c => c.Type == AktifRol.SecenekClaim))
            return Task.FromResult(principal);

        if (principal.Identity is not ClaimsIdentity kaynak) return Task.FromResult(principal);

        var rolTipi = kaynak.RoleClaimType;
        var roller = kaynak.FindAll(rolTipi).Select(c => c.Value).Distinct().ToList();
        if (roller.Count == 0) return Task.FromResult(principal);

        var yeni = principal.Clone();
        var kimlik = (ClaimsIdentity)yeni.Identity!;

        if (roller.Count > 1)
        {
            var aktif = AktifRol.Sec(roller, http.HttpContext?.Request.Cookies[AktifRol.CerezAdi]);
            foreach (var c in kimlik.FindAll(rolTipi).Where(c => c.Value != aktif).ToList())
                kimlik.RemoveClaim(c);
        }

        foreach (var r in roller) kimlik.AddClaim(new Claim(AktifRol.SecenekClaim, r));
        return Task.FromResult(yeni);
    }
}
