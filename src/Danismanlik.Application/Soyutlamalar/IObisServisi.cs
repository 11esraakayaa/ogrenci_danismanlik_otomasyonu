using Danismanlik.Application.Obis;

namespace Danismanlik.Application.Soyutlamalar;

/// <summary>
/// Uygulamanın OBİS ile konuştuğu TEK kapı.
///
/// Uygulama OBİS'i doğrudan tanımaz, sadece bu sözleşmeyi bilir. Bugün arkasında bizim
/// sahte OBİS API'miz var; bilgi işlem gerçek API'yi verdiğinde ayar dosyasındaki adres ve
/// anahtar değişir, kodun geri kalanı değişmez.
/// (Uygulaması 2. aşamada Infrastructure katmanına eklenecek: HttpObisServisi.)
/// </summary>
public interface IObisServisi
{
    Task<IReadOnlyList<ObisBolumDto>> BolumleriGetirAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ObisOgrenciDto>> OgrencileriGetirAsync(string bolumKodu, CancellationToken ct = default);
    Task<IReadOnlyList<ObisDanismanDto>> DanismanlariGetirAsync(string bolumKodu, CancellationToken ct = default);
    Task<IReadOnlyList<ObisAtamaDto>> DanismanAtamalariniGetirAsync(string bolumKodu, CancellationToken ct = default);
}
