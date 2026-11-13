using Danismanlik.Application.Kimlik;
using Danismanlik.Application.OgrenciPaneli;
using Danismanlik.Application.Ortak;
using Danismanlik.Application.Raporlar;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Application.Ogrenciler;

/// <summary>Öğrenci listesi filtreleri. Sorgu dizesinden (?Arama=...&Sinif=2) doğrudan bağlanır.</summary>
public sealed class OgrenciFiltre
{
    public string? Arama { get; set; }
    public byte? Sinif { get; set; }

    /// <summary>"form-eksik", "burs", "ek-is", "not-var", "oncelikli", "staj", "is", "ders-eksik" veya boş.</summary>
    public string? Durum { get; set; }

    /// <summary>Bölüm başkanı için: "tum" (bölümün hepsi) veya "benim" (sadece danışmanı olduğum öğrenciler).</summary>
    public string? Kapsam { get; set; }

    /// <summary>Yöneticiler için: sadece bu danışmanın aktif öğrencileri.</summary>
    public int? DanismanId { get; set; }

    public int Sayfa { get; set; } = 1;
}

public sealed record OgrenciListeDto(
    int Id,
    string OgrenciNo,
    string AdSoyad,
    byte Sinif,
    string Bolum,
    bool FormVar,
    bool BursIhtiyaci,
    bool EkIsteCalisiyor,
    bool FotografVar,
    string? CepTelefonu,
    string? Danisman,
    int NotSayisi,
    bool Oncelikli,
    bool DersEksik);

public sealed record OgrenciOzetDto(int Toplam, int FormEksik, int BursIhtiyaci, int EkIs, int Oncelikli, int DersEksik);

public sealed record NotDto(
    int Id,
    NotKategorisi Kategori,
    string Icerik,
    DateTime Tarih,
    string Yazan,
    int YazanPersonelId);

public sealed record GorusmeDto(int Id, DateTime Tarih, string Konu, string? Sonuc, string Danisman);

public sealed record OgrenciDetayDto(
    int Id,
    string OgrenciNo,
    string AdSoyad,
    byte Sinif,
    KayitDurumu KayitDurumu,
    string Bolum,
    string Fakulte,
    BilgiFormuDto? Form,
    DateTime? FormSonGuncelleme,
    bool FotografVar,
    DateTime? KvkkOnayTarihi,
    string? AktifDanisman,
    int? AktifDanismanId,
    string? AktifDanismanEposta,
    IReadOnlyList<NotDto> Notlar,
    IReadOnlyList<GorusmeDto> Gorusmeler,
    IReadOnlyList<AtamaGecmisiDto> Atamalar);

public interface IOgrenciServisi
{
    Task<SayfaliSonuc<OgrenciListeDto>> ListeleAsync(KullaniciBaglami k, OgrenciFiltre filtre, int sayfaBoyutu = 24, CancellationToken ct = default);
    Task<OgrenciOzetDto> OzetAsync(KullaniciBaglami k, string? kapsam, int? danismanId = null, CancellationToken ct = default);
    Task<bool> ErisebilirMiAsync(KullaniciBaglami k, int ogrenciId, CancellationToken ct = default);

    /// <summary>Filtreye uyan TÜM öğrencilerin (sayfalama olmadan) kurumsal e-posta adresleri.</summary>
    Task<IReadOnlyList<string>> EpostaListesiAsync(KullaniciBaglami k, OgrenciFiltre filtre, CancellationToken ct = default);

    /// <summary>Öğrenci detayını getirir ve KVKK erişim kaydı düşer. Yetki yoksa null.</summary>
    Task<OgrenciDetayDto?> DetayGetirAsync(KullaniciBaglami k, int ogrenciId, string? ipAdresi, CancellationToken ct = default);
}

public interface INotServisi
{
    Task<bool> NotEkleAsync(KullaniciBaglami k, int ogrenciId, NotKategorisi kategori, string icerik, CancellationToken ct = default);

    /// <summary>Sadece notu yazan kişi silebilir. Not gerçekten silinmez, işaretlenir.</summary>
    Task<bool> NotSilAsync(KullaniciBaglami k, int notId, CancellationToken ct = default);

    Task<bool> GorusmeEkleAsync(KullaniciBaglami k, int ogrenciId, DateTime tarih, string konu, string? sonuc, CancellationToken ct = default);
}

public static class OgrenciEpostasi
{
    /// <summary>
    /// Öğrencinin kurumsal e-posta adresi. Biçim varsayımdır: gerçek kurulumda bilgi işlemden doğrulanmalı
    /// (ya da adres OBİS'ten çekilmeli).
    /// </summary>
    public static string Uret(string ogrenciNo) => $"{ogrenciNo}@ogr.selcuk.edu.tr";
}

public static class Oncelik
{
    /// <summary>Devamsızlık notu bu kadar gün içinde yazılmışsa öğrenci öncelikli takibe girer.</summary>
    public const int DevamsizlikGunSiniri = 180;
}
