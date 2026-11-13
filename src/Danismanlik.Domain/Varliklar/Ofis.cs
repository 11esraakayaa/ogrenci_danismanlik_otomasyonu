namespace Danismanlik.Domain.Varliklar;

/// <summary>
/// Danışmanın ofis bilgisi. OBİS'te bu bilgi yok; danışman kendisi girer ("Hesabım" sayfası).
/// Personel ile 1–1 ilişkilidir: anahtarı (PK) aynı zamanda PersonelId'dir.
/// Personel tablosundan ayrı tutulur, çünkü Personel'i OBİS senkronizasyonu yazar;
/// danışmanın girdiği veri senkronizasyonla ezilmemelidir.
/// </summary>
public class DanismanOfisi
{
    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;

    /// <summary>Örn. "Mühendislik Fakültesi, Bilgisayar Mühendisliği Binası".</summary>
    public string Bina { get; set; } = null!;

    public string? Kat { get; set; }
    public string OdaNo { get; set; } = null!;
    public string? DahiliTelefon { get; set; }

    /// <summary>Öğrencinin odayı kolay bulması için kısa tarif: "Girişten sağdaki merdivenle 2. kat, koridor sonu".</summary>
    public string? YolTarifi { get; set; }

    public DateTime SonGuncelleme { get; set; }
}

/// <summary>
/// Danışmanın haftalık öğrenci görüşme saati. Gün başına bir satır.
/// Öğrenci "Danışmanım" kartında bu saatleri ve "şu an ofis saatinde" bilgisini görür.
/// </summary>
public class OfisSaati
{
    public int Id { get; set; }
    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;

    public DayOfWeek Gun { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }

    /// <summary>Örn. "Randevusuz gelinebilir" veya "Önceden e-posta atınız".</summary>
    public string? Aciklama { get; set; }
}
