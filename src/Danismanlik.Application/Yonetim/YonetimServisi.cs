using Danismanlik.Application.Ortak;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Application.Yonetim;

public sealed record KullaniciSatiriDto(int Id, string KullaniciAdi, string AdSoyad, string? Bolum, IReadOnlyList<string> Roller, bool Aktif);

public sealed record ErisimKaydiDto(DateTime Tarih, string Kullanici, string KullaniciAdi, string? OgrenciNo, string? OgrenciAdSoyad, string Islem, string? IpAdresi);

public sealed record SenkronKaydiDto(DateTime Baslangic, DateTime? Bitis, SenkronDurumu Durum, int Eklenen, int Guncellenen, int AtamaDegisikligi, string? HataMesaji);

public interface IYonetimServisi
{
    Task<SayfaliSonuc<KullaniciSatiriDto>> KullanicilariListeleAsync(string? arama, string? rol, int sayfa, CancellationToken ct = default);
    Task<bool> AktiflikDegistirAsync(int kullaniciId, CancellationToken ct = default);
    Task<ErisimKayitlariSonucu> ErisimKayitlariAsync(ErisimFiltre filtre, CancellationToken ct = default);
    Task<IReadOnlyList<SenkronKaydiDto>> SenkronKayitlariAsync(CancellationToken ct = default);
}

/// <summary>Erişim kayıtları filtresi. Sorgu dizesinden bağlanır (?Islem=giris&Baslangic=2026-10-01...).</summary>
public sealed class ErisimFiltre
{
    public string? Arama { get; set; }

    /// <summary>"giris", "goruntuleme", "disa-aktarma" veya boş.</summary>
    public string? Islem { get; set; }

    /// <summary>İşlemi yapan kullanıcının rolü (Roller sabitlerinden biri) veya boş.</summary>
    public string? Rol { get; set; }

    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public int Sayfa { get; set; } = 1;
}

/// <summary>Sayfalanmış kayıtlar + işlem türüne göre sayılar (işlem filtresi hariç diğer filtreler uygulanmış).</summary>
public sealed record ErisimKayitlariSonucu(
    SayfaliSonuc<ErisimKaydiDto> Kayitlar,
    int GirisSayisi,
    int GoruntulemeSayisi,
    int DisaAktarimSayisi);
