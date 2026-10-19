namespace Danismanlik.Application.Obis;

// OBİS'ten gelen veriyi temsil eden BİZİM sınıflarımız.
// Gerçek OBİS'in JSON biçimi farklı çıkarsa sadece HttpObisServisi içindeki dönüşüm değişir;
// uygulamanın geri kalanı bu sınıfları kullanmaya devam eder (Adapter deseni).

public sealed record ObisBolumDto(string Kod, string Ad, string FakulteKod, string FakulteAd);

public sealed record ObisOgrenciDto(
    string OgrenciNo,
    string Ad,
    string Soyad,
    string BolumKod,
    byte Sinif,
    string KayitDurumu);

public sealed record ObisDanismanDto(
    string SicilNo,
    string Unvan,
    string Ad,
    string Soyad,
    string Eposta,
    string BolumKod);

public sealed record ObisAtamaDto(
    string OgrenciNo,
    string DanismanSicilNo,
    string AkademikYil,
    DateOnly BaslangicTarihi);
