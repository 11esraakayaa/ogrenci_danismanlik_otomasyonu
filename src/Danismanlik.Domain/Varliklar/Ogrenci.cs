using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

/// <summary>
/// OBİS'ten gelen öğrenci kaydı. Kişisel bilgiler (telefon, adres, maddi durum) burada DEĞİL,
/// <see cref="OgrenciBilgiFormu"/> içindedir. Böylece senkronizasyon bu tabloyu güncellerken
/// öğrencinin kendi girdiği veriye dokunamaz.
/// </summary>
public class Ogrenci
{
    public int Id { get; set; }
    public string OgrenciNo { get; set; } = null!;
    public string Ad { get; set; } = null!;
    public string Soyad { get; set; } = null!;

    public int BolumId { get; set; }
    public Bolum Bolum { get; set; } = null!;

    public byte Sinif { get; set; }
    public KayitDurumu KayitDurumu { get; set; }

    /// <summary>Bu kaydın OBİS'ten en son ne zaman güncellendiği.</summary>
    public DateTime ObisSonGuncelleme { get; set; }

    public OgrenciBilgiFormu? BilgiFormu { get; set; }
    public ICollection<DanismanAtama> DanismanAtamalari { get; set; } = new List<DanismanAtama>();
    public ICollection<DanismanNotu> Notlar { get; set; } = new List<DanismanNotu>();
    public ICollection<KvkkOnay> KvkkOnaylari { get; set; } = new List<KvkkOnay>();
    public ICollection<Gorusme> Gorusmeler { get; set; } = new List<Gorusme>();
    public ICollection<OgrenciDers> Dersler { get; set; } = new List<OgrenciDers>();

    // Setter'ı olmadığı için EF Core bunu tabloya kolon olarak eklemez.
    public string AdSoyad => $"{Ad} {Soyad}";
}
