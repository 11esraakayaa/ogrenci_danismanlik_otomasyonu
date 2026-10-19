using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Domain.Varliklar;

/// <summary>Öğrencinin KVKK açık rıza onayı. Metin değişirse yeni sürüm için yeniden onay istenir.</summary>
public class KvkkOnay
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;
    public string MetinSurumu { get; set; } = null!;
    public DateTime OnayTarihi { get; set; }
    public string? IpAdresi { get; set; }
}

/// <summary>Danışman–öğrenci yüz yüze görüşme kaydı.</summary>
public class Gorusme
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;
    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;
    public DateTime Tarih { get; set; }
    public string Konu { get; set; } = null!;
    public string? Sonuc { get; set; }
}

/// <summary>
/// KVKK için erişim kaydı: kim, hangi öğrencinin kişisel verisine, ne zaman baktı.
/// Bu tabloya sadece ekleme yapılır; kayıtlar güncellenmez ve silinmez.
/// </summary>
public class ErisimKaydi
{
    public long Id { get; set; }
    public int KullaniciId { get; set; }
    public int? OgrenciId { get; set; }
    public string Islem { get; set; } = null!;
    public DateTime Tarih { get; set; }
    public string? IpAdresi { get; set; }
}

/// <summary>Her OBİS senkronizasyonunun sonucu. Yönetici panelinde listelenir.</summary>
public class SenkronKaydi
{
    public int Id { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public SenkronDurumu Durum { get; set; }
    public int Eklenen { get; set; }
    public int Guncellenen { get; set; }
    public int AtamaDegisikligi { get; set; }
    public string? HataMesaji { get; set; }
}
