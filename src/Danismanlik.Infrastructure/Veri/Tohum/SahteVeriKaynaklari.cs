using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Infrastructure.Veri.Tohum;

/// <summary>
/// Sahte verinin GERÇEKÇİ görünmesi için sabit listeler.
/// Bogus'un hazır Türkçe isim/adres üreticisi yerine elle seçilmiş listeler kullanılır: üniversite çağındaki
/// gençlerde sık görülen adlar, yaygın soyadları, Konya'nın gerçek ilçe ve mahalleleri, gerçek GSM ön ekleri.
/// Kişiler UYDURMADIR; sadece "olabilir" görünmeleri amaçlanır.
/// </summary>
internal static class SahteVeriKaynaklari
{
    // ---------------- İsimler ----------------
    // 2004–2008 doğumlularda sık görülen adlar.
    public static readonly string[] KizAdlari =
    [
        "Zeynep", "Elif", "Merve", "Büşra", "Esra", "Kübra", "Ayşe", "Fatma", "Rabia", "Sena",
        "Esma", "Beyza", "Nisa", "İrem", "Selin", "Melike", "Hatice", "Sümeyye", "Şevval", "Gizem",
        "Aleyna", "Yağmur", "Damla", "Dilara", "Ceren", "Tuğba", "Hilal", "Ezgi", "Eda", "Buse",
        "Betül", "Zehra", "Meryem", "Gamze", "Özge", "Nur", "Aslı", "İlayda", "Ecrin", "Sude"
    ];

    public static readonly string[] ErkekAdlari =
    [
        "Yusuf", "Mustafa", "Ahmet", "Mehmet", "Emre", "Burak", "Furkan", "Enes", "Ömer", "Muhammed",
        "Berat", "Efe", "Kerem", "Arda", "Emir", "Eren", "Hüseyin", "Ali", "İbrahim", "Halil",
        "Yasin", "Abdullah", "Oğuzhan", "Batuhan", "Mert", "Can", "Onur", "Kaan", "Umut", "Hakan",
        "Serkan", "Tolga", "Yiğit", "Alperen", "Mehmet Ali", "Taha", "Bilal", "Selim", "Doğukan", "Barış"
    ];

    // Velilerin kuşağında sık görülen adlar (acil durumda aranacak kişi için).
    public static readonly string[] AnneAdlari =
    [
        "Fatma", "Ayşe", "Emine", "Hatice", "Zeynep", "Meryem", "Şerife", "Zehra", "Hacer", "Sultan",
        "Hanife", "Havva", "Gülsüm", "Nurten", "Songül", "Aynur", "Hülya", "Serpil", "Leyla", "Nuray"
    ];

    public static readonly string[] BabaAdlari =
    [
        "Mehmet", "Mustafa", "Ahmet", "Ali", "Hüseyin", "Hasan", "İbrahim", "İsmail", "Osman", "Murat",
        "Ramazan", "Halil", "Süleyman", "Yusuf", "Abdullah", "Kemal", "Recep", "Hakan", "Orhan", "Salih"
    ];

    public static readonly string[] Soyadlari =
    [
        "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Yıldırım", "Öztürk", "Aydın", "Özdemir",
        "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek",
        "Polat", "Korkmaz", "Karakaya", "Erdoğan", "Akın", "Güneş", "Bulut", "Aksoy", "Uçar", "Altun",
        "Tekin", "Taş", "Ateş", "Bozkurt", "Karataş", "Keskin", "Ünal", "Yavuz", "Turan", "Kaplan",
        "Ekinci", "Sarı", "Duman", "Gök", "Uysal", "Özer", "Tunç", "Erdem", "Coşkun", "Avcı",
        "Toprak", "Akbulut", "Çakır", "Güler", "Bayram", "Eren", "Sevim", "Acar", "Kocabaş", "Er"
    ];

    // ---------------- Adresler (Konya) ----------------
    // Gerçek ilçe ve mahalle adları; sokak adları ve numaralar uydurmadır.
    public static readonly (string Ilce, string[] Mahalleler, string[] Caddeler)[] KonyaIlceleri =
    [
        ("Selçuklu",
            ["Bosna Hersek", "Yazır", "Sancak", "Feritpaşa", "Akşemsettin", "Hocacihan", "Işıklar", "Kosova", "Parsana", "Beyhekim", "Malazgirt", "Ferhuniye"],
            ["Yeni İstanbul Cad.", "Ankara Cad.", "Ahmet Hilmi Nalçacı Cad.", "Beyşehir Cad.", "Dr. Ali Rıza Doğan Cad."]),
        ("Meram",
            ["Havzan", "Yaka", "Kozağaç", "Alavardı", "Gödene", "Çaybaşı", "Lalebahçe", "Dere", "Pirebi", "Uluırmak"],
            ["Yeni Meram Cad.", "Meram Yeni Yol Cad.", "Havzan Cad.", "Hacı Fettah Cad."]),
        ("Karatay",
            ["Fetih", "Akabe", "Hamzaoğlu", "Hacıveyiszade", "Aziziye", "Keykubat", "Fevzi Çakmak", "Sedirler", "Esenler"],
            ["Mevlana Cad.", "Fetih Cad.", "Aslım Cad.", "Ankara Yolu Cad."])
    ];

    public static readonly string[] Sokaklar =
    [
        "Lale Sk.", "Gülbahar Sk.", "Papatya Sk.", "Menekşe Sk.", "Karanfil Sk.", "Zambak Sk.", "Çınar Sk.",
        "Ihlamur Sk.", "Kardelen Sk.", "Nergis Sk.", "Söğüt Sk.", "Akasya Sk.", "Fidan Sk.", "Bahar Sk."
    ];

    /// <summary>Kampüse yakın yurt adları (uydurma ama inandırıcı).</summary>
    public static readonly string[] Yurtlar =
    [
        "KYK Selçuklu Kız Öğrenci Yurdu", "KYK Selçuklu Erkek Öğrenci Yurdu", "KYK Meram Öğrenci Yurdu",
        "Özel Bosna Öğrenci Yurdu", "Özel Yazır Kız Öğrenci Yurdu"
    ];

    // Öğrencinin memleketi. Selçuk'a en çok öğrenci gönderen iller ağırlıklıdır.
    public static readonly string[] Iller =
    [
        "Konya", "Konya", "Konya", "Konya", "Karaman", "Aksaray", "Niğde", "Antalya", "Ankara", "İstanbul",
        "Kayseri", "Mersin", "Adana", "Hatay", "Gaziantep", "Şanlıurfa", "Isparta", "Afyonkarahisar",
        "Burdur", "Kahramanmaraş", "Malatya", "Nevşehir", "Kırşehir", "Eskişehir", "Bursa", "İzmir"
    ];

    // ---------------- Telefon ----------------
    // Gerçek GSM ön ekleri: Turkcell 0530–0539, Vodafone 0540–0549, Türk Telekom 0501/0505–0507, 0551–0555.
    public static readonly string[] GsmOnEkleri =
    [
        "0530", "0531", "0532", "0533", "0534", "0535", "0536", "0537", "0538", "0539",
        "0541", "0542", "0543", "0544", "0545", "0546", "0547", "0548", "0549",
        "0505", "0506", "0507", "0551", "0552", "0553", "0554", "0555"
    ];

    public static readonly string[] EpostaAlanlari = ["gmail.com", "gmail.com", "gmail.com", "hotmail.com", "outlook.com", "icloud.com"];

    // ---------------- Akademik personel ----------------
    /// <summary>
    /// Bilgisayar Mühendisliği öğretim üyeleri: bölümün herkese açık "Personel" sayfasındaki ad ve unvanlar
    /// (selcuk.edu.tr/birim/personel/6465, Kasım 2026). Sadece AD ve UNVAN gerçektir; sicil no, ofis, görüşme saati,
    /// danışmanlık atamaları ve notlar UYDURMADIR. Araştırma görevlileri danışman olmadığı için eklenmedi.
    /// </summary>
    public static readonly (string Unvan, string Ad, string Soyad, string? Gorev)[] BmOgretimUyeleri =
    [
        ("Prof. Dr.", "Fatih", "Başçiftçi", "Bölüm Başkanı"),
        ("Prof. Dr.", "Humar", "Kahramanlı Örnek", "Dekan"),
        ("Prof. Dr.", "Adem Alpaslan", "Altun", null),
        ("Prof. Dr.", "Şakir", "Taşdemir", null),
        ("Prof. Dr.", "Nurettin", "Doğan", null),
        ("Doç. Dr.", "İlker Ali", "Özkan", null),
        ("Doç. Dr.", "Tahir", "Sağ", null),
        ("Doç. Dr.", "Adem", "Gölcük", null),
        ("Doç. Dr.", "Murat", "Köklü", null),
        ("Doç. Dr.", "Ahmet Cevahir", "Çınar", null),
        ("Doç. Dr.", "Gül Nihal", "Güğül", null),
        ("Doç. Dr.", "Onur", "İnan", null),
        ("Doç. Dr.", "İlkay", "Çınar", null),
        ("Dr. Öğr. Üyesi", "Sema", "Servi", null),
        ("Dr. Öğr. Üyesi", "Ali", "Çetinkaya", null),
        ("Dr. Öğr. Üyesi", "Selahattin", "Alan", "Bölüm Başkan Yardımcısı"),
        ("Dr. Öğr. Üyesi", "Züleyha", "Yılmaz Acar", "Bölüm Başkan Yardımcısı")
    ];

    public static readonly string[] Unvanlar = ["Prof. Dr.", "Doç. Dr.", "Dr. Öğr. Üyesi", "Dr. Öğr. Üyesi"];

    // ---------------- Bilgi formu içerikleri ----------------
    public static readonly string[] Burslar = ["KYK Bursu", "KYK Öğrenim Kredisi", "Vakıf Bursu", "Belediye Bursu", "TÜBİTAK Bursu"];

    public static readonly string[] EkIsler =
    [
        "Hafta sonu kafede garson (cumartesi–pazar, 10.00–20.00)", "Akşamları market kasiyeri (hafta içi 18.00–23.00)",
        "Lise öğrencilerine özel matematik dersi veriyor", "Kargo şirketinde dağıtım (yarı zamanlı)",
        "Serbest çalışan olarak web sitesi yapıyor", "Çağrı merkezinde yarı zamanlı (hafta içi 4 saat)",
        "Babasının dükkânında çalışıyor", "Kütüphanede kısmi zamanlı öğrenci (haftada 15 saat)"
    ];

    public static readonly string[] IlgiAlanlari =
    [
        "Yazılım geliştirme", "Yapay zekâ", "Siber güvenlik", "Oyun geliştirme", "Robotik", "Mobil uygulama",
        "Girişimcilik", "Fotoğrafçılık", "Müzik", "Futbol", "Basketbol", "E-spor", "Gönüllülük", "Tasarım", "Kitap okumak"
    ];

    public static readonly string[] KariyerHedefleri =
    [
        "Özel sektörde yazılım mühendisi olmak", "Yüksek lisans yapıp akademisyen olmak",
        "Kamu sektöründe çalışmak (KPSS)", "Kendi girişimini kurmak", "Yurt dışında çalışmak",
        "Savunma sanayisinde çalışmak", "Henüz karar vermedi"
    ];

    public static readonly (NotKategorisi Kategori, string Icerik)[] NotSablonlari =
    [
        (NotKategorisi.Devamsizlik, "Dönem başından beri derslere düzenli gelmiyor, devamsızlık sınırına yaklaştı. Görüşmeye çağrıldı."),
        (NotKategorisi.Devamsizlik, "Sağlık sorunu nedeniyle iki hafta derslere katılamadı, raporunu teslim etti."),
        (NotKategorisi.BursMaddiDurum, "Ailesinin maddi durumu kötüleşmiş, burs için yönlendirme yapıldı."),
        (NotKategorisi.BursMaddiDurum, "Vakıf bursu başvurusu için referans mektubu istedi, yazıldı."),
        (NotKategorisi.EkIs, "Hafta içi akşamları ek işte çalışıyor; ders programını buna göre ayarlamak istiyor."),
        (NotKategorisi.EkIs, "Ek işi nedeniyle sabah derslerinde yorgun; iş saatlerini azaltması önerildi."),
        (NotKategorisi.Akademik, "Ortalaması düşük; tekrar alması gereken dersler için plan yapıldı."),
        (NotKategorisi.Akademik, "Başarılı bir öğrenci; TÜBİTAK 2209-A başvurusu için teşvik edildi."),
        (NotKategorisi.Gorusme, "Ders seçimi için görüşme yapıldı, seçmeli dersler konuşuldu."),
        (NotKategorisi.Genel, "Uyum sürecinde zorlanıyor, kampüsteki öğrenci topluluklarına yönlendirildi."),
        (NotKategorisi.StajArayisi, "Yaz stajı için yer arıyor; bölümün staj komisyonu ve kariyer merkezi bilgisi verildi."),
        (NotKategorisi.IsArayisi, "Mezuniyet sonrası iş arıyor; CV'si birlikte gözden geçirildi.")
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
