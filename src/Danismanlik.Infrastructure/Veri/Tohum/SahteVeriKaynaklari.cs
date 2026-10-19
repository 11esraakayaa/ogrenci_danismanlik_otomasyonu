using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Infrastructure.Veri.Tohum;

/// <summary>Sahte verinin gerçekçi görünmesi için kullanılan sabit listeler.</summary>
internal static class SahteVeriKaynaklari
{
    public static readonly string[] Iller =
    [
        "Konya", "Ankara", "İstanbul", "İzmir", "Antalya", "Karaman", "Aksaray", "Niğde",
        "Kayseri", "Mersin", "Adana", "Hatay", "Gaziantep", "Şanlıurfa", "Diyarbakır",
        "Bursa", "Eskişehir", "Afyonkarahisar", "Isparta", "Burdur", "Kahramanmaraş", "Malatya"
    ];

    public static readonly string[] Unvanlar = ["Prof. Dr.", "Doç. Dr.", "Dr. Öğr. Üyesi"];

    public static readonly string[] Burslar = ["KYK Bursu", "Vakıf Bursu", "Belediye Bursu", "TÜBİTAK Bursu"];

    public static readonly string[] EkIsler =
    [
        "Kafede yarı zamanlı garson", "Hafta sonu market kasiyeri", "Özel ders veriyor",
        "Kargo şirketinde dağıtım", "Serbest yazılım işleri", "Çağrı merkezinde yarı zamanlı",
        "Ailesinin işletmesinde çalışıyor", "Kütüphanede kısmi zamanlı öğrenci"
    ];

    public static readonly string[] IlgiAlanlari =
    [
        "Yazılım geliştirme", "Yapay zekâ", "Siber güvenlik", "Oyun geliştirme", "Robotik",
        "Girişimcilik", "Fotoğrafçılık", "Müzik", "Spor", "E-spor", "Gönüllülük", "Tasarım"
    ];

    public static readonly string[] KariyerHedefleri =
    [
        "Özel sektörde yazılım mühendisi olmak", "Yüksek lisans ve akademik kariyer",
        "Kamu sektöründe çalışmak (KPSS)", "Kendi girişimini kurmak", "Yurt dışında çalışmak",
        "Henüz karar vermedi"
    ];

    public static readonly (NotKategorisi Kategori, string Icerik)[] NotSablonlari =
    [
        (NotKategorisi.Devamsizlik, "Dönem başından beri derslere düzenli gelmiyor, devamsızlık sınırına yaklaştı. Görüşmeye çağrıldı."),
        (NotKategorisi.Devamsizlik, "Sağlık sorunu nedeniyle iki hafta derslere katılamadı, raporunu teslim etti."),
        (NotKategorisi.BursMaddiDurum, "Ailesinin maddi durumu kötüleşmiş, burs için yönlendirme yapıldı."),
        (NotKategorisi.BursMaddiDurum, "Vakıf bursu başvurusu için referans mektubu istedi, yazıldı."),
        (NotKategorisi.EkIs, "Hafta içi akşamları ek işte çalışıyor; ders programını buna göre ayarlamak istiyor."),
        (NotKategorisi.EkIs, "Ek işi nedeniyle sabah derslerinde yorgun; iş saatlerini azaltması önerildi."),
        (NotKategorisi.Akademik, "Ortalaması düşük; tekrar alması gereken iki ders için plan yapıldı."),
        (NotKategorisi.Akademik, "Başarılı bir öğrenci; TÜBİTAK 2209-A başvurusu için teşvik edildi."),
        (NotKategorisi.Gorusme, "Ders seçimi için görüşme yapıldı, seçmeli dersler konuşuldu."),
        (NotKategorisi.Genel, "Uyum sürecinde zorlanıyor, kampüs topluluklarına yönlendirildi."),
        (NotKategorisi.Genel, "Staj yeri arıyor; bölümün staj komisyonu bilgisi verildi.")
    ];

    public static readonly (string Konu, string Sonuc)[] GorusmeSablonlari =
    [
        ("Ders seçimi", "Dönem ders planı birlikte hazırlandı."),
        ("Staj planlaması", "Staj başvuru takvimi ve yerleri konuşuldu."),
        ("Burs ihtiyacı", "Burs kaynakları hakkında bilgi verildi."),
        ("Akademik başarı", "Çalışma planı önerildi, iki hafta sonra tekrar görüşülecek."),
        ("Kariyer planı", "Yüksek lisans ve sektör seçenekleri konuşuldu.")
    ];

    /// <summary>Türkçe karakterleri e-posta için ASCII'ye çevirir: "Şükrü" → "sukru".</summary>
    public static string Sadelestir(string metin)
    {
        var harfler = metin.ToLowerInvariant()
            .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i').Replace('ö', 'o')
            .Replace('ş', 's').Replace('ü', 'u').Replace("i̇", "i")
            .Where(char.IsLetterOrDigit);
        return new string(harfler.ToArray());
    }
}
