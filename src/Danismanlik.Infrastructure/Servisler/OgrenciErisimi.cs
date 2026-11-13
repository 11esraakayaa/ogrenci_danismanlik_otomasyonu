using System.Linq.Expressions;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Veri;

namespace Danismanlik.Infrastructure.Servisler;

/// <summary>
/// "Bu kullanıcı hangi öğrencileri görebilir?" sorusunun TEK cevabı.
/// Liste, detay, fotoğraf ve rapor ekranlarının hepsi bu sorguyu kullanır; böylece bir ekranda
/// yetki kontrolünü unutmak mümkün olmaz.
///
/// Kurallar:
///  - Danışman: aktif danışmanı olduğu öğrenciler (BitisTarihi boş atama).
///  - Bölüm başkanı: kapsamındaki bölümün tüm öğrencileri.
///  - Fakülte yöneticisi: kapsamındaki fakültenin tüm öğrencileri.
///  - Sistem yöneticisi: öğrenci kişisel verisine erişemez (KVKK: iş gereği yok).
/// </summary>
internal static class OgrenciErisimi
{
    public static IQueryable<Ogrenci> Erisilebilir(DanismanlikDbContext db, KullaniciBaglami k, string? kapsam = null)
    {
        var personelId = k.RolVarMi(Roller.Danisman) ? (k.PersonelId ?? -1) : -1;

        // "Sadece benim öğrencilerim" seçildiyse yönetici kapsamı devre dışı kalır.
        var sadeceBenim = kapsam == "benim";
        var bolumler = sadeceBenim ? new List<int>() : k.KapsamIdleri(Roller.BolumBaskani, KapsamTuru.Bolum);
        var fakulteler = sadeceBenim ? new List<int>() : k.KapsamIdleri(Roller.FakulteYoneticisi, KapsamTuru.Fakulte);

        return db.Ogrenciler.Where(o =>
            o.DanismanAtamalari.Any(a => a.BitisTarihi == null && a.PersonelId == personelId)
            || bolumler.Contains(o.BolumId)
            || fakulteler.Contains(o.Bolum.FakulteId));
    }

    /// <summary>Raporlar için: sadece yönetici kapsamı (danışmanlık ilişkisi hariç).</summary>
    public static IQueryable<Ogrenci> YoneticiKapsami(DanismanlikDbContext db, KullaniciBaglami k)
    {
        var bolumler = k.KapsamIdleri(Roller.BolumBaskani, KapsamTuru.Bolum);
        var fakulteler = k.KapsamIdleri(Roller.FakulteYoneticisi, KapsamTuru.Fakulte);
        return db.Ogrenciler.Where(o => bolumler.Contains(o.BolumId) || fakulteler.Contains(o.Bolum.FakulteId));
    }

    /// <summary>
    /// Öncelikli takip edilmesi gereken öğrenci kuralı. Tek yerde tanımlı bir ifade (Expression) olduğu için
    /// EF Core bunu SQL'e çevirir; liste filtresi ve özet sayacı aynı kuralı kullanır.
    ///  - Burs ihtiyacı var VE (aile geliri asgari ücretin altında VEYA ek işte çalışıyor), ya da
    ///  - Son dönemde devamsızlık notu yazılmış.
    /// </summary>
    public static Expression<Func<Ogrenci, bool>> OncelikliMi(DateTime devamsizlikEsigi) => o =>
        (o.BilgiFormu != null && o.BilgiFormu.BursIhtiyaci
            && (o.BilgiFormu.GelirAraligi == GelirAraligi.AsgariUcretinAltinda || o.BilgiFormu.EkIsteCalisiyor))
        || o.Notlar.Any(n => n.Kategori == NotKategorisi.Devamsizlik && n.OlusturmaTarihi >= devamsizlikEsigi);

    /// <summary>
    /// Müfredat kontrolü (liste filtresi ve sayaç için SQL'e çevrilen sürüm): zamanı geçmiş bir ZORUNLU ders var ve
    /// öğrenci bu dersi ya hiç almamış ya da alıp kalmış ve tekrar almıyor.
    /// Ayrıntılı kontrol (seçmeli havuzlar, staj, GANO) AkademikAnaliz sınıfındadır.
    /// </summary>
    public static Expression<Func<Ogrenci, bool>> ZorunluDersEksikMi(int yariyilEki)
    {
        // "d.Yariyil < 2·sınıf + ek" koşulu. Sinif ve Yariyil SQL'de tinyint olduğu için negatif sayı (-1) eklenemez
        // (255'e döner); bu yüzden ek, karşılaştırmanın iki tarafına pozitif olarak dağıtılır.
        var geri = (byte)Math.Max(0, -yariyilEki);
        var ileri = (byte)Math.Max(0, yariyilEki);
        return o => o.Bolum.Dersler.Any(d =>
            d.Tur == DersTuru.Zorunlu
            && d.Yariyil + geri < o.Sinif * 2 + ileri
            && !o.Dersler.Any(od => od.DersId == d.Id
                && (od.Durum == DersDurumu.Gecti || od.Durum == DersDurumu.KosulluGecti || od.Durum == DersDurumu.DevamEdiyor)));
    }

    public static Expression<Func<Ogrenci, bool>> ZorunluDersEksikMi() =>
        ZorunluDersEksikMi(Application.Akademik.AkademikTakvim.YariyilEki(Application.Akademik.AkademikTakvim.Simdiki(DateTime.Now).Donem));
}
