using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

/// <summary>
/// Öğrenci–danışman ataması, TARİHÇESİYLE birlikte.
///
/// Neden "Ogrenci.DanismanId" gibi tek bir alan değil de ayrı bir tablo?
/// Çünkü danışman sınıf seviyesine göre değişebiliyor ve hoca "eski danışman kimdi?"
/// sorusunun cevabını görmek istiyor. Danışman değişince eski satır silinmez; sadece
/// BitisTarihi doldurulur ve yeni bir satır açılır.
///
/// Kural: bir öğrencinin aynı anda tek AKTİF ataması olur (BitisTarihi == null).
/// Bu kural veritabanında filtreli benzersiz indeksle de korunur.
/// </summary>
public class DanismanAtama
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;

    /// <summary>Atama başladığında öğrencinin sınıf seviyesi.</summary>
    public byte SinifSeviyesi { get; set; }

    /// <summary>Örn. "2026-2027".</summary>
    public string AkademikYil { get; set; } = null!;

    public DateOnly BaslangicTarihi { get; set; }

    /// <summary>Boşsa atama hâlâ aktiftir.</summary>
    public DateOnly? BitisTarihi { get; set; }

    public AtamaKaynagi Kaynak { get; set; }

    public bool AktifMi => BitisTarihi is null;
}
