using System.ComponentModel.DataAnnotations;
using Danismanlik.Application.Hesap;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Application.OgrenciPaneli;

/// <summary>
/// Öğrenci bilgi formu. Hem formun ekrandaki modeli hem de servise giden veridir.
/// Doğrulama kuralları ([Required], [RegularExpression]...) burada tanımlanır; ASP.NET Core
/// form gönderildiğinde bunları otomatik kontrol eder.
/// </summary>
public sealed class BilgiFormuDto
{
    [Required(ErrorMessage = "Cep telefonu zorunludur.")]
    [RegularExpression(@"^05\d{2} ?\d{3} ?\d{2} ?\d{2}$", ErrorMessage = "Telefonu 05xx xxx xx xx biçiminde yazın.")]
    [Display(Name = "Cep telefonu")]
    public string CepTelefonu { get; set; } = "";

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
    [StringLength(150)]
    [Display(Name = "Kişisel e-posta")]
    public string? Eposta { get; set; }

    [StringLength(500)]
    [Display(Name = "İkamet adresi")]
    public string? Adres { get; set; }

    [StringLength(50)]
    [Display(Name = "İl")]
    public string? Il { get; set; }

    [Required(ErrorMessage = "Acil durumda ulaşılacak kişiyi yazın.")]
    [StringLength(150)]
    [Display(Name = "Acil durumda ulaşılacak kişi")]
    public string? AcilDurumKisi { get; set; }

    [Required(ErrorMessage = "Acil durum telefonu zorunludur.")]
    [RegularExpression(@"^0\d{3} ?\d{3} ?\d{2} ?\d{2}$", ErrorMessage = "Telefonu 0xxx xxx xx xx biçiminde yazın.")]
    [Display(Name = "Acil durum telefonu")]
    public string? AcilDurumTelefon { get; set; }

    [Display(Name = "Nerede kalıyorsunuz?")]
    public BarinmaTuru BarinmaTuru { get; set; }

    [Display(Name = "Ailenizin aylık gelir aralığı")]
    public GelirAraligi GelirAraligi { get; set; }

    [StringLength(150)]
    [Display(Name = "Aldığınız burs (varsa)")]
    public string? BursDurumu { get; set; }

    [Display(Name = "Burs ihtiyacım var")]
    public bool BursIhtiyaci { get; set; }

    [Display(Name = "Ek bir işte çalışıyorum")]
    public bool EkIsteCalisiyor { get; set; }

    [StringLength(300)]
    [Display(Name = "Çalıştığınız iş ve saatleri")]
    public string? EkIsAciklamasi { get; set; }

    [StringLength(500)]
    [Display(Name = "İlgi alanlarınız")]
    public string? IlgiAlanlari { get; set; }

    [StringLength(500)]
    [Display(Name = "Kariyer hedefiniz")]
    public string? KariyerHedefi { get; set; }
}

public sealed record DanismanimDto(string TamAd, string Eposta, string Bolum, OfisBilgisiDto? Ofis);

public sealed record OgrenciProfilDto(
    int Id,
    string OgrenciNo,
    string AdSoyad,
    string Bolum,
    string Fakulte,
    byte Sinif,
    DanismanimDto? Danisman,
    bool FormVar,
    DateTime? FormSonGuncelleme,
    bool FotografVar,
    DateTime? KvkkOnayTarihi);

public static class Kvkk
{
    /// <summary>Aydınlatma metni değişince bu sürüm artırılır; öğrencilerden yeniden onay istenir.</summary>
    public const string GuncelSurum = "1.0";
}

public interface IOgrenciPaneliServisi
{
    Task<OgrenciProfilDto?> ProfilGetirAsync(int ogrenciId, CancellationToken ct = default);
    Task<bool> KvkkOnayliMiAsync(int ogrenciId, CancellationToken ct = default);
    Task KvkkOnaylaAsync(int ogrenciId, string? ipAdresi, CancellationToken ct = default);
    Task<BilgiFormuDto?> FormGetirAsync(int ogrenciId, CancellationToken ct = default);
    Task FormKaydetAsync(int ogrenciId, BilgiFormuDto form, CancellationToken ct = default);

    /// <summary>Fotoğraf dosyasının adını kaydeder. Form henüz yoksa false döner.</summary>
    Task<bool> FotografAdiKaydetAsync(int ogrenciId, string dosyaAdi, CancellationToken ct = default);
    Task<string?> FotografAdiGetirAsync(int ogrenciId, CancellationToken ct = default);
}
