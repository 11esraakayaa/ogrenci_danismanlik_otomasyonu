using System.ComponentModel.DataAnnotations;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Application.Ortak;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Web.Models;

public sealed class GirisModel
{
    [Required(ErrorMessage = "Kullanıcı adını yazın.")]
    [Display(Name = "Öğrenci / sicil numarası")]
    public string KullaniciAdi { get; set; } = "";

    [Required(ErrorMessage = "Şifrenizi yazın.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }

    public string? ReturnUrl { get; set; }
}

public sealed class OgrenciListeSayfasi
{
    public required OgrenciFiltre Filtre { get; init; }
    public required SayfaliSonuc<OgrenciListeDto> Sonuc { get; init; }
    public required OgrenciOzetDto Ozet { get; init; }

    /// <summary>Bölüm başkanı gibi kapsamlı yöneticiler "tümü / benim öğrencilerim" arasında geçiş yapabilir.</summary>
    public bool KapsamSecimiVar { get; init; }
    public bool DanismanSutunuGoster { get; init; }

    /// <summary>Bir durum filtresi seçiliyse filtreye uyan tüm öğrencilerin e-posta adresleri.</summary>
    public IReadOnlyList<string>? Epostalar { get; init; }

    /// <summary>Yönetici bir danışmanın öğrencilerine bakıyorsa o danışmanın bilgisi.</summary>
    public Application.Raporlar.DanismanOzetiDto? SeciliDanisman { get; init; }
}

public sealed class OgrenciDetaySayfasi
{
    public required OgrenciDetayDto Ogrenci { get; init; }
    public int? BenimPersonelId { get; init; }
    public bool NotEkleyebilir { get; init; }
    public string Sekme { get; init; } = "bilgiler";
    public Application.Akademik.AkademikDurumDto? Akademik { get; init; }
}

public sealed class NotEkleModel
{
    public int OgrenciId { get; set; }
    public NotKategorisi Kategori { get; set; }

    [Required(ErrorMessage = "Not içeriği boş olamaz.")]
    [StringLength(4000)]
    public string Icerik { get; set; } = "";
}

public sealed class GorusmeEkleModel
{
    public int OgrenciId { get; set; }

    [Required]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Görüşme konusunu yazın.")]
    [StringLength(200)]
    public string Konu { get; set; } = "";

    [StringLength(2000)]
    public string? Sonuc { get; set; }
}

public sealed class HesabimSayfasi
{
    public required Application.Hesap.HesapBilgisiDto Hesap { get; init; }

    /// <summary>Sadece personel (danışman, bölüm başkanı) için doludur.</summary>
    public Application.Hesap.OfisFormu? Ofis { get; set; }
}

public sealed class OgrenciProfilSayfasi
{
    public required Application.OgrenciPaneli.OgrenciProfilDto Profil { get; init; }
    public Application.OgrenciPaneli.BilgiFormuDto? Form { get; init; }
    public Application.Hesap.HesapBilgisiDto? Hesap { get; init; }
    public Application.Akademik.AkademikDurumDto? Akademik { get; init; }
}
