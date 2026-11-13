using Danismanlik.Application.Obis;

namespace Danismanlik.Application.Soyutlamalar;

/// <summary>
/// Uygulamanın OBİS ile konuştuğu TEK kapı. Yöntemler, Bilgi İşlem'den istenen 7 API ucuna birebir karşılık gelir
/// (bkz. proje raporu, "Bilgi İşlem'den API Talebi"). Tümü salt okunurdur (GET); kimlik doğrulama X-Api-Key başlığı ile.
///
/// Uygulama OBİS'i doğrudan tanımaz, sadece bu sözleşmeyi bilir. Bilgi işlem gerçek API'yi verdiğinde
/// ayar dosyasındaki adres ve anahtar değişir, kodun geri kalanı değişmez.
/// (Uygulaması sonraki aşamada Infrastructure katmanına eklenecek: HttpObisServisi.)
/// </summary>
public interface IObisServisi
{
    /// <summary>GET /api/v1/birimler — fakülte ve bölümler (birim ağacı).</summary>
    Task<IReadOnlyList<ObisBirimDto>> BirimAgaciniGetirAsync(CancellationToken ct = default);

    /// <summary>GET /api/v1/personel/{sicilNo} — personel ve idari görevleri.</summary>
    Task<ObisPersonelDto?> PersonelGetirAsync(string sicilNo, CancellationToken ct = default);

    /// <summary>GET /api/v1/personel/{sicilNo}/danismanlik-ogrencileri — hocanın aktif danışmanlık öğrencileri.</summary>
    Task<IReadOnlyList<ObisOgrenciDto>> DanismanOgrencileriniGetirAsync(string sicilNo, CancellationToken ct = default);

    /// <summary>GET /api/v1/ogrenciler/{ogrenciNo} — öğrenci girişinde kendi temel bilgisi ve danışmanı.</summary>
    Task<ObisOgrenciDto?> OgrenciGetirAsync(string ogrenciNo, CancellationToken ct = default);

    /// <summary>GET /api/v1/ogrenciler/{ogrenciNo}/transkript — harf notları ve sonuçlar.</summary>
    Task<ObisTranskriptDto?> TranskriptGetirAsync(string ogrenciNo, CancellationToken ct = default);

    /// <summary>GET /api/v1/bolumler/{bolumKodu}/mufredat/{mufredatKodu} — ders planı ve seçmeli kuralları.</summary>
    Task<ObisMufredatDto?> MufredatGetirAsync(string bolumKodu, string mufredatKodu, CancellationToken ct = default);

    /// <summary>
    /// GET /api/v1/bolumler/{bolumKodu}/ogrenciler?degisiklikSonrasi=... — bölüm başkanı kapsamı ve gece senkronizasyonu.
    /// degisiklikSonrasi verilirse sadece o tarihten sonra değişen kayıtlar döner (yük azaltma).
    /// </summary>
    Task<IReadOnlyList<ObisOgrenciDto>> BolumOgrencileriniGetirAsync(string bolumKodu, DateTime? degisiklikSonrasi = null, CancellationToken ct = default);
}
