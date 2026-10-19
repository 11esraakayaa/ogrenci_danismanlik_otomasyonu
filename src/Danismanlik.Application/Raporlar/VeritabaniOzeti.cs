namespace Danismanlik.Application.Raporlar;

/// <summary>
/// Ara sunumda veritabanını göstermek için kullanılan özet ekranın verisi.
/// Arayüz (Web) bu arayüzü kullanır; nasıl sorgulandığını bilmez. Sorgu Infrastructure'dadır.
/// </summary>
public interface IVeritabaniOzetiServisi
{
    Task<VeritabaniOzetiDto> GetirAsync(CancellationToken ct = default);
}

public sealed record VeritabaniOzetiDto(
    IReadOnlyList<TabloSayisiDto> Tablolar,
    IReadOnlyList<BolumOzetiDto> Bolumler,
    int DanismaniDegisenOgrenciSayisi,
    IReadOnlyList<OrnekOgrenciDto> DanismaniDegisenOrnekler);

public sealed record TabloSayisiDto(string Tablo, string Grup, int KayitSayisi);

public sealed record BolumOzetiDto(
    string Fakulte,
    string Bolum,
    int OgrenciSayisi,
    int PersonelSayisi,
    int FormuDolduranSayisi)
{
    public double FormDoldurmaOrani => OgrenciSayisi == 0 ? 0 : (double)FormuDolduranSayisi / OgrenciSayisi;
}

public sealed record AtamaGecmisiDto(string Danisman, DateOnly Baslangic, DateOnly? Bitis);

public sealed record OrnekOgrenciDto(
    string OgrenciNo,
    string AdSoyad,
    byte Sinif,
    IReadOnlyList<AtamaGecmisiDto> DanismanGecmisi,
    int NotSayisi);
