namespace Danismanlik.Domain.Varliklar;

/// <summary>OBİS'ten gelen akademik personel: danışmanlar ve bölüm başkanları.</summary>
public class Personel
{
    public int Id { get; set; }
    public string SicilNo { get; set; } = null!;
    public string Unvan { get; set; } = null!;
    public string Ad { get; set; } = null!;
    public string Soyad { get; set; } = null!;
    public string Eposta { get; set; } = null!;

    public int BolumId { get; set; }
    public Bolum Bolum { get; set; } = null!;

    public ICollection<DanismanAtama> DanismanAtamalari { get; set; } = new List<DanismanAtama>();

    // Bizim sistemde üretilen bilgiler (OBİS'ten gelmez)
    public DanismanOfisi? Ofis { get; set; }
    public ICollection<OfisSaati> OfisSaatleri { get; set; } = new List<OfisSaati>();

    public string TamAd => $"{Unvan} {Ad} {Soyad}";
}
