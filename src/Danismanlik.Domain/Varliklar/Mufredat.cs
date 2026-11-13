using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

// Kaynak: OBİS (salt okunur). Müfredat ve öğrencinin aldığı dersler senkronizasyonla gelir.

/// <summary>Bölümün ders planındaki bir ders. Örn. 3301354 Veri Yapıları ve Uygulamaları, 3. yarıyıl, zorunlu.</summary>
public class Ders
{
    public int Id { get; set; }
    public string Kod { get; set; } = null!;
    public string Ad { get; set; } = null!;

    public int BolumId { get; set; }
    public Bolum Bolum { get; set; } = null!;

    /// <summary>Ders planında hangi yarıyılda olduğu (1–8).</summary>
    public byte Yariyil { get; set; }
    public DersTuru Tur { get; set; }

    public byte Teorik { get; set; }
    public byte Uygulama { get; set; }
    public decimal Kredi { get; set; }
    public byte Akts { get; set; }

    public ICollection<OgrenciDers> Alanlar { get; set; } = new List<OgrenciDers>();
}

/// <summary>
/// "5. yarıyılda teknik seçmeli havuzundan 3 ders alınmalı" gibi kurallar.
/// Hangi seçmeliyi aldığı serbest olduğu için kontrol ders bazında değil ADET bazında yapılır.
/// </summary>
public class SecmeliKurali
{
    public int Id { get; set; }
    public int BolumId { get; set; }
    public Bolum Bolum { get; set; } = null!;

    public byte Yariyil { get; set; }
    public DersTuru Tur { get; set; }
    public byte GerekenAdet { get; set; }
}

/// <summary>
/// Öğrencinin bir dersi bir dönemde alması (transkript satırı). Aynı ders tekrar alındığında
/// yeni bir satır eklenir; geçmiş denemeler silinmez.
/// </summary>
public class OgrenciDers
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;

    /// <summary>Örn. "2025-2026".</summary>
    public string AkademikYil { get; set; } = null!;
    public Donem Donem { get; set; }

    /// <summary>AA, BA, BB, CB, CC, DC, DD, FD, FF, DZ... Ders devam ediyorsa boş.</summary>
    public string? HarfNotu { get; set; }
    public DersDurumu Durum { get; set; }
}
