namespace Danismanlik.Domain.Varliklar;

// Kaynak: OBİS (salt okunur). Bu tabloları sadece senkronizasyon yazar.

public class Fakulte
{
    public int Id { get; set; }
    public string Kod { get; set; } = null!;
    public string Ad { get; set; } = null!;

    public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
}

public class Bolum
{
    public int Id { get; set; }
    public string Kod { get; set; } = null!;
    public string Ad { get; set; } = null!;

    public int FakulteId { get; set; }
    public Fakulte Fakulte { get; set; } = null!;

    public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    public ICollection<Personel> Personeller { get; set; } = new List<Personel>();
    public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
    public ICollection<SecmeliKurali> SecmeliKurallari { get; set; } = new List<SecmeliKurali>();
}
