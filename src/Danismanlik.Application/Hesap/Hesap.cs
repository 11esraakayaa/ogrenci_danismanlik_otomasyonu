using System.ComponentModel.DataAnnotations;
using Danismanlik.Application.Kimlik;

namespace Danismanlik.Application.Hesap;

public sealed record OfisSaatiDto(DayOfWeek Gun, TimeOnly Baslangic, TimeOnly Bitis, string? Aciklama);

public sealed record OfisBilgisiDto(
    string? Bina,
    string? Kat,
    string? OdaNo,
    string? DahiliTelefon,
    string? YolTarifi,
    IReadOnlyList<OfisSaatiDto> Saatler)
{
    /// <summary>Verilen anda danışman görüşme saatindeyse o saati döndürür.</summary>
    public OfisSaatiDto? AcikSaat(DateTime an)
    {
        var saat = TimeOnly.FromDateTime(an);
        return Saatler.FirstOrDefault(s => s.Gun == an.DayOfWeek && saat >= s.Baslangic && saat < s.Bitis);
    }
}

/// <summary>Danışmanın "Ofis ve görüşme saatlerim" formu. Pazartesi–Cuma için birer satır.</summary>
public sealed class OfisFormu
{
    [Required(ErrorMessage = "Bina bilgisini yazın.")]
    [StringLength(150)]
    [Display(Name = "Bina")]
    public string Bina { get; set; } = "";

    [StringLength(20)]
    [Display(Name = "Kat")]
    public string? Kat { get; set; }

    [Required(ErrorMessage = "Oda numarasını yazın.")]
    [StringLength(20)]
    [Display(Name = "Oda no")]
    public string OdaNo { get; set; } = "";

    [StringLength(20)]
    [Display(Name = "Dahili telefon")]
    public string? DahiliTelefon { get; set; }

    [StringLength(300)]
    [Display(Name = "Yol tarifi")]
    public string? YolTarifi { get; set; }

    public List<GunlukSaatSatiri> Saatler { get; set; } = new();
}

public sealed class GunlukSaatSatiri
{
    public DayOfWeek Gun { get; set; }
    public bool Var { get; set; }
    public TimeOnly? Baslangic { get; set; }
    public TimeOnly? Bitis { get; set; }

    [StringLength(150)]
    public string? Aciklama { get; set; }
}

public sealed record RolBilgisiDto(string Rol, string? Kapsam);

public sealed record GirisKaydiDto(DateTime Tarih, string? IpAdresi);

public sealed record HesapBilgisiDto(
    string KullaniciAdi,
    string AdSoyad,
    string? Eposta,
    string? Unvan,
    string? Bolum,
    string? Fakulte,
    IReadOnlyList<RolBilgisiDto> Roller,
    IReadOnlyList<GirisKaydiDto> SonGirisler);

public static class ErisimIslemleri
{
    public const string Giris = "Sisteme giriş yapıldı";
    public const string OgrenciDetay = "Öğrenci detayı görüntülendi";
    public const string DisaAktarim = "Öğrenci listesi dışa aktarıldı";
}

public static class Gunler
{
    public static readonly IReadOnlyList<DayOfWeek> HaftaIci =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    public static string Ad(DayOfWeek g) => g switch
    {
        DayOfWeek.Monday => "Pazartesi",
        DayOfWeek.Tuesday => "Salı",
        DayOfWeek.Wednesday => "Çarşamba",
        DayOfWeek.Thursday => "Perşembe",
        DayOfWeek.Friday => "Cuma",
        DayOfWeek.Saturday => "Cumartesi",
        _ => "Pazar"
    };

    /// <summary>Pazartesi ilk gün olacak şekilde sıralama anahtarı.</summary>
    public static int Sira(DayOfWeek g) => ((int)g + 6) % 7;
}

public interface IHesapServisi
{
    Task<HesapBilgisiDto?> GetirAsync(KullaniciBaglami k, CancellationToken ct = default);
    Task<OfisBilgisiDto?> OfisGetirAsync(int personelId, CancellationToken ct = default);
    Task<OfisFormu> OfisFormuGetirAsync(int personelId, CancellationToken ct = default);
    Task OfisKaydetAsync(int personelId, OfisFormu form, CancellationToken ct = default);
}
