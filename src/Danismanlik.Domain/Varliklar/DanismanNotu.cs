using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

/// <summary>
/// Danışmanın öğrenci hakkında aldığı not.
///
/// EN ÖNEMLİ TASARIM KARARI: not DANIŞMANA değil ÖĞRENCİYE bağlıdır (OgrenciId).
/// Yazan kişi ayrıca tutulur (YazanPersonelId). Böylece danışman değiştiğinde yeni danışman
/// öğrencinin bütün geçmiş notlarını, kimin yazdığıyla birlikte görür.
/// </summary>
public class DanismanNotu
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    public int YazanPersonelId { get; set; }
    public Personel YazanPersonel { get; set; } = null!;

    public NotKategorisi Kategori { get; set; }
    public string Icerik { get; set; } = null!;

    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    /// <summary>
    /// Yumuşak silme: not veritabanından silinmez, sadece işaretlenir.
    /// İşaretli notlar sorgularda otomatik gizlenir (global query filter).
    /// </summary>
    public bool SilindiMi { get; set; }
}
