using Danismanlik.Application.Ortak;

namespace Danismanlik.Application.Raporlar;

/// <summary>
/// Ara sunumda veritabanını göstermek için kullanılan özet ekranın verisi.
/// Arayüz (Web) bu arayüzü kullanır; nasıl sorgulandığını bilmez. Sorgu Infrastructure'dadır.
/// </summary>
public interface IVeritabaniOzetiServisi
{
    Task<VeritabaniOzetiDto> GetirAsync(CancellationToken ct = default);

    /// <summary>Bilgi formu doldurma durumu: bölüm ve sınıf bazında SAYILAR (kişi bilgisi yok).</summary>
    Task<IReadOnlyList<FormDurumuSatiriDto>> FormDurumuAsync(CancellationToken ct = default);

    /// <summary>Danışmanı en az bir kez değişmiş öğrenciler ve danışmanlık geçmişleri.</summary>
    Task<SayfaliSonuc<DanismanDegisikligiDto>> DanismanDegisiklikleriAsync(string? arama, int? bolumId, int sayfa, CancellationToken ct = default);

    Task<IReadOnlyList<BolumSecenegiDto>> BolumleriListeleAsync(CancellationToken ct = default);
}

public sealed record FormDurumuSatiriDto(string Fakulte, string Bolum, byte Sinif, int OgrenciSayisi, int FormuDolduran, int KvkkOnayli, int SonAltiAydaGuncellenen)
{
    public double Oran => OgrenciSayisi == 0 ? 0 : (double)FormuDolduran / OgrenciSayisi;
}

/// <summary>Yönetici ekranı için: öğrencinin sadece numarası (adı ve not sayısı yok — veri en aza indirme).</summary>
public sealed record DanismanDegisikligiDto(
    string OgrenciNo,
    string Bolum,
    byte Sinif,
    IReadOnlyList<AtamaGecmisiDto> Gecmis);

public sealed record BolumSecenegiDto(int Id, string Ad);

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
    byte Sinif,
    IReadOnlyList<AtamaGecmisiDto> DanismanGecmisi);
