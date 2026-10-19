using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

/// <summary>
/// Kâğıttaki öğrenci bilgi formunun dijital hâli. Bu veriyi ÖĞRENCİ girer.
/// Öğrenci ile 1–1 ilişkilidir: anahtarı (PK) aynı zamanda OgrenciId'dir.
/// Kişisel veri olduğu için erişimler ErisimKaydi tablosuna loglanacaktır (KVKK).
/// </summary>
public class OgrenciBilgiFormu
{
    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    // İletişim
    public string CepTelefonu { get; set; } = null!;
    public string? Eposta { get; set; }
    public string? Adres { get; set; }
    public string? Il { get; set; }
    public string? AcilDurumKisi { get; set; }
    public string? AcilDurumTelefon { get; set; }

    /// <summary>Fotoğrafın kendisi veritabanında değil dosya sisteminde durur; burada yolu tutulur.</summary>
    public string? FotografYolu { get; set; }

    // Barınma ve maddi durum
    public BarinmaTuru BarinmaTuru { get; set; }
    public GelirAraligi GelirAraligi { get; set; }
    public string? BursDurumu { get; set; }
    public bool BursIhtiyaci { get; set; }
    public bool EkIsteCalisiyor { get; set; }
    public string? EkIsAciklamasi { get; set; }

    // Öğrenciyi tanımak için
    public string? IlgiAlanlari { get; set; }
    public string? KariyerHedefi { get; set; }

    public DateTime SonGuncelleme { get; set; }
}
