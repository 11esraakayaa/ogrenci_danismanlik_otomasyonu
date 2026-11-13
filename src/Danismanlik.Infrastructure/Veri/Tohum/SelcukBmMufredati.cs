using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Infrastructure.Veri.Tohum;

/// <summary>
/// Selçuk Üniversitesi Teknoloji Fakültesi Bilgisayar Mühendisliği lisans ders planı (Normal Öğretim, 3301xxx kodları).
///
/// KAYNAK: "Bilgisayar Mühendisliği Bölümü Lisans Dersleri (Normal Öğretim)", Senato'nun 24.07.2026 tarihli
/// 2026-37 sayılı kararıyla güncellenmiş hâli (03.08.2026). 8 yarıyıl, toplam 240 AKTS.
/// Staj 1 ve Staj 2 (toplam 40 iş günü) 4. yarıyıl sonundan itibaren yapılır, değerlendirmesi 8. yarıyılda olur.
///
/// Bu sınıf sadece demo veritabanı içindir; gerçek kurulumda ders planı OBİS API'sinden gelir.
/// </summary>
internal static class SelcukBmMufredati
{
    public sealed record DersTanimi(string Kod, string Ad, byte Yariyil, DersTuru Tur, byte Teorik, byte Uygulama, decimal Kredi, byte Akts);

    private static DersTanimi Z(string kod, string ad, byte yy, byte t, byte u, decimal kredi, byte akts) => new(kod, ad, yy, DersTuru.Zorunlu, t, u, kredi, akts);
    private static DersTanimi T(string kod, string ad, byte yy) => new(kod, ad, yy, DersTuru.TeknikSecmeli, 3, 0, 3, 4);
    private static DersTanimi S(string kod, string ad, byte yy = 4) => new(kod, ad, yy, DersTuru.SosyalSecmeli, 2, 0, 2, 2);

    public static readonly DersTanimi[] Dersler =
    [
        // ---- 1. yarıyıl (30 AKTS) ----
        Z("3301151", "Matematik-1", 1, 4, 0, 4, 6),
        Z("3301152", "Fizik-1", 1, 3, 1, 3.5m, 6),
        Z("3301153", "Türk Dili-1", 1, 2, 0, 2, 2),
        Z("3301154", "Atatürk İlkeleri ve İnkılap Tarihi-1", 1, 2, 0, 2, 2),
        Z("3301155", "Yabancı Dil-1", 1, 2, 0, 2, 2),
        Z("3301156", "Bilgisayar Mühendisliğine Giriş", 1, 3, 0, 3, 4),
        Z("3301157", "İş Sağlığı ve Güvenliği-1", 1, 2, 0, 2, 2),
        Z("3301158", "Lineer Cebir", 1, 3, 0, 3, 6),

        // ---- 2. yarıyıl (30 AKTS) ----
        Z("3301251", "Matematik-2", 2, 4, 0, 4, 6),
        Z("3301252", "Fizik-2", 2, 3, 1, 3.5m, 6),
        Z("3301253", "Türk Dili-2", 2, 2, 0, 2, 2),
        Z("3301254", "Atatürk İlkeleri ve İnkılap Tarihi-2", 2, 2, 0, 2, 2),
        Z("3301255", "Yabancı Dil-2", 2, 2, 0, 2, 2),
        Z("3301256", "Programlama Dili-1", 2, 3, 1, 3.5m, 4),
        Z("3301257", "İş Sağlığı ve Güvenliği-2", 2, 2, 0, 2, 2),
        Z("3301258", "Ayrık Matematik", 2, 3, 0, 3, 6),

        // ---- 3. yarıyıl (30 AKTS) ----
        Z("3301351", "Nesneye Yönelik Programlama Dili", 3, 3, 1, 3.5m, 4),
        Z("3301352", "İşletim Sistemleri", 3, 3, 1, 3.5m, 4),
        Z("3301353", "Mantık Devreleri-1", 3, 3, 1, 3.5m, 4),
        Z("3301354", "Veri Yapıları ve Uygulamaları", 3, 3, 1, 3.5m, 4),
        Z("3301355", "Elektronik Devre Elemanları ve Ölçme", 3, 3, 1, 3.5m, 4),
        Z("3301356", "Sayısal Yöntemler", 3, 3, 0, 3, 5),
        Z("3301357", "İstatistik ve Olasılık", 3, 3, 0, 3, 5),

        // ---- 4. yarıyıl (28 AKTS zorunlu + 1 sosyal seçmeli) ----
        Z("3301451", "Mühendislik Matematiği", 4, 3, 0, 3, 7),
        Z("3301452", "Programlama Dili-2", 4, 3, 1, 3.5m, 4),
        Z("3301453", "Mantık Devreleri-2", 4, 3, 1, 3.5m, 4),
        Z("3301454", "Veri Tabanı Yönetim Sistemleri", 4, 3, 1, 3.5m, 5),
        Z("3301455", "Yazılım Mühendisliği", 4, 3, 1, 3.5m, 4),
        Z("3301456", "Mobil Programlama", 4, 3, 1, 3.5m, 4),
        S("3301461", "Teknoloji Tarihi"),
        S("3301462", "İş Hukuku ve Etik"),
        S("3301463", "İletişim Becerileri ve Akademik Raporlama"),
        S("3301464", "Sosyal Sorumluluk ve Değerler Eğitimi"),
        S("3301465", "Etkili İletişim ve Beden Dili"),
        S("3301466", "Medya Okuryazarlığı"),
        S("3301467", "Yönetim ve Organizasyon"),
        S("3301468", "Çevre ve Ekoloji"),
        S("3301469", "Yaşam Boyu Öğrenme"),
        S("3301470", "İletişim ve Stres Yönetimi"),
        S("3301471", "Gönüllülük Çalışmaları"),
        S("3301472", "Dijital Dönüşüm"),
        S("3301473", "Sosyal İngilizce"),

        // ---- 5. yarıyıl (18 AKTS zorunlu + 3 teknik seçmeli) ----
        Z("3301551", "Mikroişlemciler ve Mikrodenetleyiciler", 5, 3, 1, 3.5m, 5),
        Z("3301552", "Programlama Dili-3", 5, 3, 1, 3.5m, 5),
        Z("3301553", "Veri Haberleşmesi ve Ağlar", 5, 3, 1, 3.5m, 5),
        Z("3301554", "Teknik İngilizce", 5, 3, 0, 3, 3),
        T("3301561", "Sinyal İşleme", 5),
        T("3301562", "Tasarım Desenleri", 5),
        T("3301563", "İnsan Bilgisayar Etkileşimi", 5),
        T("3301564", "Biyomedikal Sistemler", 5),
        T("3301565", "Simülasyon ve Modelleme", 5),
        T("3301566", "Bilgisayar Donanımı", 5),
        T("3301567", "Web Tasarımı", 5),
        T("3301568", "Veri Madenciliği", 5),
        T("3301569", "Adli Bilişim", 5),
        T("3301570", "Veri Tabanı Programlama", 5),
        T("3301571", "Makine Öğrenmesi", 5),
        T("3301572", "Algoritma Analizi", 5),
        T("3301573", "Doğal Dil İşleme Temelleri", 5),
        T("3301574", "Nesnelerin İnterneti", 5),
        T("3301575", "İleri Dijital Sistemler", 5),
        T("3301576", "Bilgisayar Mühendisliğinde Özel Konular", 5),
        T("3301577", "Siber Sistemler ve Bilgi Güvenliği", 5),
        T("3301578", "Sürdürülebilir Yazılım Mühendisliği", 5),

        // ---- 6. yarıyıl (22 AKTS zorunlu + 2 teknik seçmeli) ----
        Z("3301651", "Yapay Zeka", 6, 3, 1, 3.5m, 4),
        Z("3301652", "Otomata Teorisi ve Biçimsel Diller", 6, 3, 1, 3.5m, 4),
        Z("3301653", "Görüntü İşleme", 6, 3, 1, 3.5m, 4),
        Z("3301654", "Mühendislik Tasarımı", 6, 0, 2, 1, 6),
        Z("3301669", "Mesleki İngilizce", 6, 3, 0, 3, 4),
        T("3301661", "Sistem Programlama", 6),
        T("3301662", "Bilgisayar ve Ağ Güvenliği", 6),
        T("3301663", "Gömülü Sistemler", 6),
        T("3301664", "İş Zekası", 6),
        T("3301665", "Robotik", 6),
        T("3301666", "İşletim Sistemleri Yönetimi", 6),
        T("3301667", "Web Servisleri", 6),
        T("3301668", "Mikrobilgisayarlı Sistem Tasarımı", 6),
        T("3301670", "Kriptoloji", 6),
        T("3301671", "Bilgisayar Bilimlerinde İnovasyon ve Araştırma Teknikleri", 6),
        T("3301672", "Disiplinlerarası Çalışma", 6),
        T("3301673", "Gerçekçi Modelleme ve Simülasyon Tasarımı", 6),
        T("3301674", "Web Programlama", 6),
        T("3301675", "Sürdürülebilir Bilişim Teknolojileri", 6),
        T("3301676", "Steganografi", 6),

        // ---- 7. yarıyıl (16 AKTS zorunlu + 3 teknik + 1 sosyal seçmeli) ----
        Z("3301751", "Bilgisayar Mühendisliği Uygulamaları", 7, 0, 2, 1, 4),
        Z("3301752", "Bilgisayar Mimarisi ve Organizasyonu", 7, 3, 1, 3.5m, 4),
        Z("3301753", "Veri Bilimi", 7, 3, 0, 3, 4),
        Z("3301754", "Girişimcilik Uygulamaları", 7, 2, 1, 2.5m, 4),
        T("3301761", "Programlanabilir Mantık Kontrollör", 7),
        T("3301762", "Paralel İşlemcili Sistemler", 7),
        T("3301763", "Kontrol Sistemleri", 7),
        T("3301764", "Bilgisayar Destekli Tasarım", 7),
        T("3301765", "Yöneylem Araştırması", 7),
        T("3301766", "Kablosuz Ağlar", 7),
        T("3301767", "Bulut Bilişim", 7),
        T("3301768", "Paket Programlar", 7),
        T("3301769", "Bilgisayar Grafikleri", 7),
        T("3301770", "Veri İletişim Teknikleri", 7),
        T("3301771", "Oyun Programlama", 7),
        T("3301772", "E-Ticaret ve Uygulamaları", 7),
        T("3301773", "Paralel Programlama", 7),
        T("3301774", "MVC Tabanlı Web Mimarisi", 7),
        T("3301775", "Yeşil Bilişim", 7),
        T("3301776", "Çevre ve Enerji", 7),
        T("3301777", "Blokzincir Temelleri", 7),
        T("3301778", "Büyük Veri Analitiği", 7),
        T("3301779", "Bilgisayarla Görme", 7),
        S("3301782", "Kalite ve Güvence Sistemleri", 7),
        S("3301783", "Mühendislik Ekonomisi", 7),
        S("3301784", "İşaret Dili", 7),
        S("3301785", "Dış Ticaret", 7),
        S("3301786", "Topluma Hizmet Uygulamaları", 7),
        S("3301787", "Reklamcılık ve Stratejileri", 7),
        S("3301788", "Araştırma ve Rapor Yazma Teknikleri", 7),
        S("3301789", "Mühendislik Etiği", 7),

        // ---- 8. yarıyıl (30 AKTS) ----
        Z("3301851", "İşletmede Mesleki Eğitim", 8, 5, 15, 12.5m, 20),

        // Staj: 4. yarıyıl sonundan itibaren yaz dönemlerinde yapılır (toplam 40 iş günü), 8. yarıyılda değerlendirilir.
        new("3301852", "Staj 1", 8, DersTuru.Staj, 0, 2, 1, 5),
        new("3301853", "Staj 2", 8, DersTuru.Staj, 0, 2, 1, 5)
    ];

    /// <summary>Seçmeli havuz kuralları: ders planında her yarıyıl için ayrılan seçmeli ders sayısı.</summary>
    public static readonly (byte Yariyil, DersTuru Tur, byte Adet)[] SecmeliKurallari =
    [
        (4, DersTuru.SosyalSecmeli, 1),
        (5, DersTuru.TeknikSecmeli, 3),
        (6, DersTuru.TeknikSecmeli, 2),
        (7, DersTuru.TeknikSecmeli, 3),
        (7, DersTuru.SosyalSecmeli, 1)
    ];
}
