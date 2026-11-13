namespace Danismanlik.Application.Obis;

// OBİS'ten gelen veriyi temsil eden BİZİM sınıflarımız. Bilgi İşlem'e iletilen API talebiyle (docs/ klasöründeki rapor)
// birebir aynıdır. Gerçek OBİS'in JSON biçimi farklı çıkarsa sadece HttpObisServisi içindeki dönüşüm değişir;
// uygulamanın geri kalanı bu sınıfları kullanmaya devam eder (Adapter deseni).
//
// VERİ EN AZA İNDİRME (KVKK md. 4): Burada sadece danışmanlık işi için GEREKEN alanlar var. T.C. kimlik no, doğum tarihi,
// adres, telefon, veli bilgisi, fotoğraf, sağlık, burs/ödeme, ara sınav notları, disiplin kayıtları İSTENMEZ.
// İletişim bilgileri öğrencinin kendisinden, açık rıza ile (bilgi formu) alınır.

/// <summary>1) Birim ağacı: üniversite → fakülte → bölüm.</summary>
public sealed record ObisBirimDto(string Kod, string Ad, string Tur, string? UstBirimKod);

/// <summary>2) Personel: kim olduğu ve idari görevleri (rol ve kapsam buradan çıkar).</summary>
public sealed record ObisPersonelDto(
    string SicilNo,
    string Unvan,
    string Ad,
    string Soyad,
    string KurumsalEposta,
    string BirimKod,
    IReadOnlyList<ObisIdariGorevDto> IdariGorevler);

/// <summary>Gorev: "BolumBaskani", "Dekan", "DekanYardimcisi"... BirimKod: görevin geçerli olduğu birim.</summary>
public sealed record ObisIdariGorevDto(string Gorev, string BirimKod);

/// <summary>3, 4, 7) Öğrenci temel bilgisi + aktif danışmanı.</summary>
public sealed record ObisOgrenciDto(
    string OgrenciNo,
    string Ad,
    string Soyad,
    string BolumKod,
    byte Sinif,
    byte Yariyil,
    string KayitDurumu,
    string? DanismanSicilNo,
    DateOnly? DanismanlikBaslangic,
    string MufredatKodu);

/// <summary>5) Transkript: sadece ders kodu, dönem, harf notu ve sonuç (ara sınav notları istenmez).</summary>
public sealed record ObisTranskriptDto(
    string OgrenciNo,
    string AktifAkademikYil,
    string AktifDonem,
    decimal? Gano,
    int TamamlananAkts,
    IReadOnlyList<ObisDersKaydiDto> Dersler);

/// <summary>Durum: "Gecti", "KosulluGecti", "Kaldi", "Devamsiz", "DevamEdiyor" — geçme kuralını OBİS uygular.</summary>
public sealed record ObisDersKaydiDto(string DersKodu, string AkademikYil, string Donem, string? HarfNotu, string Durum);

/// <summary>6) Bölümün ders planı (müfredat) ve seçmeli havuz kuralları.</summary>
public sealed record ObisMufredatDto(
    string BolumKod,
    string MufredatKodu,
    int MezuniyetAkts,
    IReadOnlyList<ObisMufredatDersiDto> Dersler,
    IReadOnlyList<ObisSecmeliKuraliDto> SecmeliKurallari);

public sealed record ObisMufredatDersiDto(string Kod, string Ad, byte Yariyil, string Tur, string? HavuzKodu, decimal Kredi, byte Akts);

public sealed record ObisSecmeliKuraliDto(byte Yariyil, string HavuzKodu, string Tur, byte GerekenAdet);
