using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Microsoft.AspNetCore.Identity;

namespace Danismanlik.Infrastructure.Kimlik;

// ASP.NET Core Identity sınıflarını genişletiyoruz. Identity bize şifre hash'leme, kilitleme,
// rol yönetimi gibi güvenlik işlerini hazır verir; biz sadece kendi alanlarımızı ekliyoruz.
// Bu sınıflar Domain'de değil burada durur, çünkü Identity paketine bağımlıdırlar.

public class Kullanici : IdentityUser<int>
{
    public string AdSoyad { get; set; } = null!;
    public bool Aktif { get; set; } = true;

    /// <summary>Kullanıcı bir öğrenciyse dolu.</summary>
    public int? OgrenciId { get; set; }
    public Ogrenci? Ogrenci { get; set; }

    /// <summary>Kullanıcı bir personelse (danışman, bölüm başkanı) dolu.</summary>
    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public ICollection<KullaniciRol> Roller { get; set; } = new List<KullaniciRol>();
}

public class Rol : IdentityRole<int>
{
    public Rol() { }
    public Rol(string ad) : base(ad) { }

    public string? Aciklama { get; set; }
    public ICollection<KullaniciRol> KullaniciRolleri { get; set; } = new List<KullaniciRol>();
}

/// <summary>
/// Kullanıcı–rol eşleşmesi + KAPSAM. Örnek: "Ahmet Hoca, Bilgisayar Mühendisliği bölümünün
/// (KapsamTuru = Bolum, KapsamId = 1) BolumBaskani'dır."
/// Kapsamı olmayan roller (Ogrenci, Danisman) için KapsamTuru boş bırakılır.
/// </summary>
public class KullaniciRol : IdentityUserRole<int>
{
    public KapsamTuru? KapsamTuru { get; set; }
    public int? KapsamId { get; set; }

    public Kullanici Kullanici { get; set; } = null!;
    public Rol Rol { get; set; } = null!;
}
