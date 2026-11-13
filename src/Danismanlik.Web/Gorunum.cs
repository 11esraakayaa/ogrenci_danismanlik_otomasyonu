using System.Globalization;
using Danismanlik.Application.OgrenciPaneli;

namespace Danismanlik.Web;

/// <summary>Görünümlerde (cshtml) tekrar eden küçük yardımcılar.</summary>
public static class Gorunum
{
    private static readonly CultureInfo Tr = new("tr-TR");

    /// <summary>"Ayşe Nur Yılmaz" → "AY" (fotoğraf yoksa avatar içinde gösterilir).</summary>
    public static string Basharfler(string adSoyad)
    {
        var parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length == 0) return "?";
        var ilk = parcalar[0][0];
        var son = parcalar.Length > 1 ? parcalar[^1][0] : ' ';
        return $"{ilk}{son}".Trim().ToUpper(Tr);
    }

    /// <summary>Aynı öğrenci her zaman aynı renkte avatar alır (r1…r6).</summary>
    public static string AvatarRengi(int id) => $"r{(id % 6) + 1}";

    public static string Tarih(DateTime t) => t.ToString("d MMMM yyyy", Tr);
    public static string TarihSaat(DateTime t) => t.ToString("d MMMM yyyy HH:mm", Tr);
    public static string Tarih(DateOnly t) => t.ToString("d MMMM yyyy", Tr);

    public static string Yuzde(double oran) => $"%{Math.Round(oran * 100):0}";

    public static string Saat(TimeOnly t) => t.ToString("HH:mm", Tr);

    /// <summary>"3 gün önce", "2 ay önce" gibi göreli zaman.</summary>
    public static string Gecen(DateTime t)
    {
        var fark = DateTime.Now - t;
        if (fark.TotalMinutes < 1) return "az önce";
        if (fark.TotalHours < 1) return $"{(int)fark.TotalMinutes} dakika önce";
        if (fark.TotalDays < 1) return $"{(int)fark.TotalHours} saat önce";
        if (fark.TotalDays < 30) return $"{(int)fark.TotalDays} gün önce";
        if (fark.TotalDays < 365) return $"{(int)(fark.TotalDays / 30)} ay önce";
        return $"{(int)(fark.TotalDays / 365)} yıl önce";
    }

    /// <summary>Bilgi formunda doldurulmuş alan sayısı ve eksik alanların adları.</summary>
    public static (int Dolu, int Toplam, List<string> Eksikler) FormDolulugu(BilgiFormuDto? f)
    {
        var alanlar = new (string Ad, string? Deger)[]
        {
            ("Cep telefonu", f?.CepTelefonu),
            ("Kişisel e-posta", f?.Eposta),
            ("İkamet adresi", f?.Adres),
            ("İl", f?.Il),
            ("Acil durum kişisi", f?.AcilDurumKisi),
            ("Acil durum telefonu", f?.AcilDurumTelefon),
            ("İlgi alanları", f?.IlgiAlanlari),
            ("Kariyer hedefi", f?.KariyerHedefi)
        };
        var eksikler = alanlar.Where(a => string.IsNullOrWhiteSpace(a.Deger)).Select(a => a.Ad).ToList();
        return (alanlar.Length - eksikler.Count, alanlar.Length, eksikler);
    }
}
