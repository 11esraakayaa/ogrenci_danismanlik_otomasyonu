using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;

namespace Danismanlik.Application.Raporlar;

public sealed record DanismanYukuDto(int PersonelId, string Danisman, int OgrenciSayisi, int FormuDolduran, int YazdigiNot)
{
    public double FormOrani => OgrenciSayisi == 0 ? 0 : (double)FormuDolduran / OgrenciSayisi;
}

public sealed record RaporOzetiDto(
    int ToplamOgrenci,
    int FormuDolduran,
    int BursIhtiyaci,
    int EkIs,
    int NotluOgrenci,
    IReadOnlyList<BolumOzetiDto> Bolumler,
    IReadOnlyList<DanismanYukuDto> Danismanlar)
{
    public double FormOrani => ToplamOgrenci == 0 ? 0 : (double)FormuDolduran / ToplamOgrenci;
}

public interface IRaporServisi
{
    /// <summary>Bölüm başkanının bölümü, fakülte yöneticisinin fakültesi için özet rapor.</summary>
    Task<RaporOzetiDto> OzetGetirAsync(KullaniciBaglami k, CancellationToken ct = default);

    /// <summary>Yöneticinin kapsamındaki bir danışmanın bilgisi; kapsam dışındaysa null.</summary>
    Task<DanismanOzetiDto?> DanismanGetirAsync(KullaniciBaglami k, int personelId, CancellationToken ct = default);
}

public sealed record DanismanOzetiDto(int PersonelId, string TamAd, string Eposta, string Bolum, OfisBilgisiDto? Ofis);
