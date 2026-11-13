using Bogus;
using Danismanlik.Application.Akademik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Kimlik;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static Danismanlik.Infrastructure.Veri.Tohum.SahteVeriKaynaklari;

namespace Danismanlik.Infrastructure.Veri.Tohum;

/// <summary>
/// Geliştirme ve demo için gerçekçi sahte veri üretir.
///
/// - Bilgisayar Mühendisliği öğretim üyelerinin AD ve UNVANLARI bölümün herkese açık sayfasından alınmıştır;
///   ders planı Selçuk BM'nin gerçek müfredatıdır (bkz. SelcukBmMufredati). Öğrenciler, notlar, adresler,
///   telefonlar, danışmanlık atamaları ve danışman notları tamamen UYDURMADIR.
/// - İsim, adres ve telefonlar elle seçilmiş listelerden üretilir (SahteVeriKaynaklari): yaygın Türkçe adlar,
///   Konya'nın gerçek mahalleleri, gerçek GSM ön ekleri.
///
/// - Sadece veritabanı BOŞSA çalışır; mevcut veriyi asla ezmez.
/// - Rastgelelik sabit bir tohumla (seed) başlatılır: her çalıştırmada AYNI veri üretilir.
///   Böylece sunumda gösterdiğin öğrenci her kurulumda aynı kişi olur.
/// - Gerçek kurulumda appsettings'te "SahteVeri:Yukle" = false yapılır ve bu sınıf hiç çalışmaz.
/// </summary>
public sealed class SahteVeriUretici(DanismanlikDbContext db, ILogger<SahteVeriUretici> log)
{
    public const string DemoSifre = "Demo123!";

    // Verinin "bugünü": 2026-2027 akademik yılı. Sınıf 1 = 2026 girişli.
    private const int AkademikYilBaslangic = 2026;
    private const int SinifBasinaOgrenci = 80;
    private const int BolumBasinaPersonel = 10;

    // Faker, tohum (seed) ayarlandıktan SONRA oluşturulmalı; yoksa her çalıştırmada farklı veri üretir.
    private Faker _f = null!;

    public async Task UretAsync(CancellationToken ct = default)
    {
        if (await db.Fakulteler.AnyAsync(ct))
        {
            log.LogInformation("Veritabanında zaten veri var, sahte veri üretimi atlandı.");
            // Sonradan eklenen tablolar (ör. ofis bilgileri) mevcut veritabanında boşsa onları doldur.
            await EksikleriTamamlaAsync(ct);
            return;
        }

        Randomizer.Seed = new Random(2026);
        _f = new Faker("tr");
        log.LogInformation("Sahte veri üretiliyor...");

        // 1) Akademik veri (OBİS'te bulunan kısım)
        var (fakulteler, bolumler) = BirimleriUret();
        var personeller = PersonelUret(bolumler);
        var ogrenciler = OgrencileriVeAtamalariUret(bolumler, personeller);
        db.Fakulteler.AddRange(fakulteler);
        await db.SaveChangesAsync(ct);

        // 2) Bizim sistemde üretilen veri
        BilgiFormlariniUret(ogrenciler);
        NotlariVeGorusmeleriUret(ogrenciler);
        await db.SaveChangesAsync(ct);

        // 3) Kullanıcılar ve roller (kapsam için bölüm/fakülte Id'leri artık belli)
        await KullanicilariUretAsync(fakulteler, bolumler, personeller, ogrenciler, ct);
        await db.SaveChangesAsync(ct);

        await EksikleriTamamlaAsync(ct);

        log.LogInformation("Sahte veri hazır: {Bolum} bölüm, {Personel} personel, {Ogrenci} öğrenci.",
            bolumler.Count, personeller.Count, ogrenciler.Count);
    }

    /// <summary>
    /// Projeye sonradan eklenen tabloları doldurur. Her tablo ayrı kontrol edilir; doluysa dokunulmaz.
    /// Böylece veritabanını silip baştan kurmaya gerek kalmaz.
    /// </summary>
    private async Task EksikleriTamamlaAsync(CancellationToken ct)
    {
        await OfisleriTamamlaAsync(ct);
        await KariyerNotlariniTamamlaAsync(ct);
        await MufredatVeNotlariTamamlaAsync(ct);
    }

    /// <summary>
    /// 3. sınıfların bir kısmına "staj arıyor", 4. sınıfların bir kısmına "iş arıyor" notu ekler.
    /// Bölüm başkanının "staj/iş arayanlar" listesi demo için boş kalmasın diye.
    /// </summary>
    private async Task KariyerNotlariniTamamlaAsync(CancellationToken ct)
    {
        var varMi = await db.DanismanNotlari.AnyAsync(
            n => n.Kategori == NotKategorisi.StajArayisi || n.Kategori == NotKategorisi.IsArayisi, ct);
        if (varMi) return;

        var f = new Faker("tr") { Random = new Randomizer(2027) };
        var adaylar = await db.Ogrenciler
            .Where(o => o.Sinif >= 3)
            .Select(o => new
            {
                o.Id,
                o.Sinif,
                DanismanId = o.DanismanAtamalari.Where(a => a.BitisTarihi == null).Select(a => (int?)a.PersonelId).FirstOrDefault()
            })
            .ToListAsync(ct);

        foreach (var o in adaylar.Where(a => a.DanismanId is not null))
        {
            var (kategori, oran, metin) = o.Sinif == 3
                ? (NotKategorisi.StajArayisi, 0.3f, f.PickRandom(
                    "Yaz stajı için yer arıyor; kariyer merkezinin ilanlarına yönlendirildi.",
                    "Yazılım alanında staj arıyor; bölümün anlaşmalı firma listesi paylaşıldı.",
                    "Zorunlu stajını henüz yapmadı, staj yeri bulmakta zorlanıyor."))
                : (NotKategorisi.IsArayisi, 0.35f, f.PickRandom(
                    "Mezuniyet sonrası iş arıyor; CV'si birlikte gözden geçirildi.",
                    "Kamu sektöründe çalışmak istiyor; KPSS hazırlığı konuşuldu.",
                    "Özel sektörde yazılım geliştirici olarak iş arıyor; referans mektubu istedi."));

            if (!f.Random.Bool(oran)) continue;

            db.DanismanNotlari.Add(new DanismanNotu
            {
                OgrenciId = o.Id,
                YazanPersonelId = o.DanismanId!.Value,
                Kategori = kategori,
                Icerik = metin,
                OlusturmaTarihi = DateTime.Now.AddDays(-f.Random.Int(1, 90)).AddHours(-f.Random.Int(0, 8))
            });
        }

        await db.SaveChangesAsync(ct);
        log.LogInformation("Staj / iş arayışı notları eklendi.");
    }

    /// <summary>
    /// Bilgisayar Mühendisliği ders planını (gerçek müfredat) ve BM öğrencilerinin transkriptlerini (uydurma notlar) üretir.
    /// Gerçekçi senaryolar bilerek eklenir: kalıp tekrar alan, yaz okulunda geçen, kalıp hiç tekrar almayan,
    /// bir zorunlu dersi tamamen unutan, seçmeli havuzunu eksik bırakan, stajını yapmamış öğrenciler.
    /// </summary>
    private async Task MufredatVeNotlariTamamlaAsync(CancellationToken ct)
    {
        if (await db.Dersler.AnyAsync(ct)) return;
        var bm = await db.Bolumler.SingleOrDefaultAsync(b => b.Kod == "BM", ct);
        if (bm is null) return;

        var dersler = SelcukBmMufredati.Dersler.Select(d => new Ders
        {
            Kod = d.Kod, Ad = d.Ad, BolumId = bm.Id, Yariyil = d.Yariyil, Tur = d.Tur,
            Teorik = d.Teorik, Uygulama = d.Uygulama, Kredi = d.Kredi, Akts = d.Akts
        }).ToList();
        db.Dersler.AddRange(dersler);
        foreach (var (yy, tur, adet) in SelcukBmMufredati.SecmeliKurallari)
            db.SecmeliKurallari.Add(new SecmeliKurali { BolumId = bm.Id, Yariyil = yy, Tur = tur, GerekenAdet = adet });
        await db.SaveChangesAsync(ct);

        var f = new Faker("tr") { Random = new Randomizer(2028) };

        // Verinin "bugünü": 2026-2027 akademik yılı; dönem (güz/bahar) gerçek takvimden.
        var simdikiDonem = AkademikTakvim.Simdiki(DateTime.Now).Donem;

        var ogrenciler = await db.Ogrenciler.Where(o => o.BolumId == bm.Id)
            .OrderBy(o => o.OgrenciNo).Select(o => new { o.Id, o.Sinif }).ToListAsync(ct);

        var kayitlar = new List<OgrenciDers>();
        foreach (var o in ogrenciler)
            kayitlar.AddRange(TranskriptUret(f, dersler, o.Id, o.Sinif, simdikiDonem));

        db.OgrenciDersleri.AddRange(kayitlar);
        await db.SaveChangesAsync(ct);
        log.LogInformation("Bilgisayar Mühendisliği ders planı ({Ders} ders) ve {Kayit} transkript satırı üretildi.", dersler.Count, kayitlar.Count);
    }

    /// <summary>Bir öğrencinin transkriptini üretir (veritabanına dokunmaz; test edilebilir).</summary>
    internal static List<OgrenciDers> TranskriptUret(Faker f, IReadOnlyList<Ders> dersler, int ogrenciId, byte sinif, Donem simdikiDonem)
    {
        var kayitlar = new List<OgrenciDers>();
        var simdi = DonemSirasi(AkademikYilBaslangic, simdikiDonem);
        var o = new { Id = ogrenciId, Sinif = sinif };
        var giris = AkademikYilBaslangic - o.Sinif + 1;
        // Öğrencinin genel başarı düzeyi (4'lük sistemde ortalama civarı).
        var yetenek = Math.Clamp(Normal(f, 2.85, 0.5), 1.4, 3.9);

        void Ekle(Ders d, int yil, Donem donem, string? harf, DersDurumu durum) => kayitlar.Add(new OgrenciDers
        {
            OgrenciId = o.Id, DersId = d.Id, Ders = d, AkademikYil = AkademikYil(yil), Donem = donem, HarfNotu = harf, Durum = durum
        });

        // Bir dersi, açıldığı dönemde alır; kalırsa tekrar alma senaryolarından biri uygulanır.
        // Dönüş: dersi sonunda geçti mi / devam ediyor mu (seçmelide yerine başka ders seçmek için).
        bool Al(Ders d, int yil, Donem donem)
        {
            var t = DonemSirasi(yil, donem);
            if (t > simdi) return false;
            if (t == simdi) { Ekle(d, yil, donem, null, DersDurumu.DevamEdiyor); return true; }

            var (harf, durum) = NotUret(f, yetenek);
            Ekle(d, yil, donem, harf, durum);
            if (durum is DersDurumu.Gecti or DersDurumu.KosulluGecti) return true;

            var r = f.Random.Double();
            if (r < 0.65)
            {
                // Ertesi yıl aynı dönemde tekrar alır.
                var t2 = DonemSirasi(yil + 1, donem);
                if (t2 == simdi) { Ekle(d, yil + 1, donem, null, DersDurumu.DevamEdiyor); return true; }
                if (t2 < simdi)
                {
                    var (h2, d2) = NotUret(f, yetenek + 0.4);
                    Ekle(d, yil + 1, donem, h2, d2);
                    return d2 is DersDurumu.Gecti or DersDurumu.KosulluGecti;
                }
            }
            else if (r < 0.88 && DonemSirasi(yil, Donem.Yaz) < simdi)
            {
                // Aynı yılın yaz okulunda geçer.
                var (h3, _) = NotUret(f, Math.Max(yetenek, 2.6));
                if (h3 is "DC" or "DD" or "FD" or "FF" or "DZ") h3 = "CC";
                Ekle(d, yil, Donem.Yaz, h3, DersDurumu.Gecti);
                return true;
            }
            return false; // kaldı ve tekrar almadı → sistemde uyarı
        }

        var simdikiYariyil = AkademikTakvim.SimdikiYariyil(o.Sinif, simdikiDonem);

        // %5: geçmiş yarıyıllardan bir zorunlu dersi hiç almamış ("unutulan ders").
        var zorunlular = dersler.Where(d => d.Tur is DersTuru.Zorunlu or DersTuru.Staj).ToList();
        var unutulan = o.Sinif >= 2 && f.Random.Bool(0.04f)
            ? f.PickRandom(zorunlular.Where(d => d.Tur == DersTuru.Zorunlu && d.Yariyil < simdikiYariyil).ToList())
            : null;

        foreach (var d in zorunlular)
        {
            if (d == unutulan) continue;
            Al(d, giris + (d.Yariyil - 1) / 2, d.Yariyil % 2 == 1 ? Donem.Guz : Donem.Bahar);
        }

        // Seçmeli havuzlar: gereken sayıda ders seçer; kalırsa ertesi yıl başka bir seçmeli alır.
        foreach (var (yy, tur, adet) in SelcukBmMufredati.SecmeliKurallari)
        {
            var yil = giris + (yy - 1) / 2;
            var donem = yy % 2 == 1 ? Donem.Guz : Donem.Bahar;
            var havuz = f.Random.Shuffle(dersler.Where(d => d.Yariyil == yy && d.Tur == tur)).ToList();
            var hedef = f.Random.Bool(0.04f) ? adet - 1 : adet; // %4: havuzu eksik bırakır
            var sira = 0;
            for (var i = 0; i < hedef && sira < havuz.Count; i++)
            {
                if (Al(havuz[sira++], yil, donem)) continue;
                if (sira < havuz.Count && DonemSirasi(yil + 1, donem) <= simdi && f.Random.Bool(0.7f))
                    Al(havuz[sira++], yil + 1, donem);
            }
        }

        // Staj 1 / Staj 2 ve İşletmede Mesleki Eğitim 8. yarıyılda kaydedilir ve değerlendirilir;
        // yukarıdaki zorunlu ders döngüsü 8. yarıyıl dersi olarak bunları da kapsar.
        return kayitlar;
    }

    /// <summary>Dönemleri sıralamak için: 2026 Güz &lt; 2026 Bahar (yani 2027 baharı) &lt; 2026 Yaz &lt; 2027 Güz.</summary>
    private static int DonemSirasi(int yil, Donem donem) => yil * 3 + (int)donem;

    private static double Normal(Faker f, double ortalama, double sapma)
    {
        // Box–Muller: iki düzgün dağılımlı sayıdan normal dağılımlı sayı.
        var u1 = 1.0 - f.Random.Double();
        var u2 = f.Random.Double();
        return ortalama + sapma * Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
    }

    /// <summary>
    /// Harf notu ve sonucu. Geçme/kalma eşlemesi DEMO içindir: AA–CC geçti, DC–DD koşullu, FD–FF kaldı, DZ devamsız.
    /// Gerçek kurulumda sonuç OBİS'ten hazır gelir.
    /// </summary>
    private static (string Harf, DersDurumu Durum) NotUret(Faker f, double yetenek)
    {
        if (f.Random.Bool(0.005f)) return ("DZ", DersDurumu.Devamsiz);
        var puan = yetenek + Normal(f, 0, 0.55);
        return puan switch
        {
            >= 3.75 => ("AA", DersDurumu.Gecti),
            >= 3.25 => ("BA", DersDurumu.Gecti),
            >= 2.75 => ("BB", DersDurumu.Gecti),
            >= 2.25 => ("CB", DersDurumu.Gecti),
            >= 1.75 => ("CC", DersDurumu.Gecti),
            >= 1.50 => ("DC", DersDurumu.KosulluGecti),
            >= 1.30 => ("DD", DersDurumu.KosulluGecti),
            >= 1.00 => ("FD", DersDurumu.Kaldi),
            _ => ("FF", DersDurumu.Kaldi)
        };
    }

    private async Task OfisleriTamamlaAsync(CancellationToken ct)
    {
        if (await db.DanismanOfisleri.AnyAsync(ct)) return;

        // Ayrı ve sabit bir tohum: ofis verisi de her kurulumda aynı çıkar.
        var f = new Faker("tr") { Random = new Randomizer(1908) };
        var personeller = await db.Personeller.Include(p => p.Bolum).OrderBy(p => p.SicilNo).ToListAsync(ct);

        DayOfWeek[] hafta = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];
        (TimeOnly, TimeOnly)[] saatler =
        [
            (new TimeOnly(9, 30), new TimeOnly(11, 30)), (new TimeOnly(10, 0), new TimeOnly(12, 0)),
            (new TimeOnly(13, 30), new TimeOnly(15, 30)), (new TimeOnly(14, 0), new TimeOnly(16, 0))
        ];

        foreach (var p in personeller)
        {
            var bina = p.Bolum.Kod switch
            {
                "BM" => "Teknoloji Fakültesi, Bilgisayar Mühendisliği Bölümü",
                "EEM" => "Teknoloji Fakültesi, Elektrik-Elektronik Mühendisliği Bölümü",
                _ => "İktisadi ve İdari Bilimler Fakültesi, B Blok"
            };
            var kat = f.Random.Int(1, 3);

            db.DanismanOfisleri.Add(new DanismanOfisi
            {
                PersonelId = p.Id,
                Bina = bina,
                Kat = $"{kat}. kat",
                OdaNo = $"{(char)('A' + f.Random.Int(0, 1))}-{kat}{f.Random.Int(1, 30):00}",
                DahiliTelefon = $"3{f.Random.Int(1000, 9999)}",
                YolTarifi = f.PickRandom(
                    "Ana girişten sağdaki merdivenle çıkın, koridorun sonunda.",
                    "Asansörün karşısındaki koridorda, sol taraftan üçüncü oda.",
                    "Bölüm sekreterliğinin yanındaki koridorda.",
                    "Kantin girişinin üst katında, panonun yanındaki oda."),
                SonGuncelleme = DateTime.Now
            });

            // Her danışmanın haftada iki farklı gün görüşme saati olsun.
            foreach (var gun in f.PickRandom(hafta, 2))
            {
                var (bas, bit) = f.PickRandom(saatler);
                db.OfisSaatleri.Add(new OfisSaati
                {
                    PersonelId = p.Id,
                    Gun = gun,
                    Baslangic = bas,
                    Bitis = bit,
                    Aciklama = f.Random.Bool(0.5f) ? "Randevusuz gelinebilir" : null
                });
            }
        }

        await db.SaveChangesAsync(ct);
        log.LogInformation("Danışman ofis bilgileri üretildi: {Sayi} personel.", personeller.Count);
    }

    private static (List<Fakulte>, List<Bolum>) BirimleriUret()
    {
        // Selçuk'ta Bilgisayar Mühendisliği Teknoloji Fakültesi'ndedir. İİBF, fakülte yöneticisi
        // kapsamının (sadece kendi fakültesi) doğru çalıştığını göstermek için eklenmiştir.
        var teknoloji = new Fakulte { Kod = "TF", Ad = "Teknoloji Fakültesi" };
        var iibf = new Fakulte { Kod = "IIBF", Ad = "İktisadi ve İdari Bilimler Fakültesi" };

        var bolumler = new List<Bolum>
        {
            new() { Kod = "BM", Ad = "Bilgisayar Mühendisliği", Fakulte = teknoloji },
            new() { Kod = "EEM", Ad = "Elektrik-Elektronik Mühendisliği", Fakulte = teknoloji },
            new() { Kod = "ISL", Ad = "İşletme", Fakulte = iibf }
        };
        foreach (var b in bolumler) b.Fakulte.Bolumler.Add(b);

        return (new List<Fakulte> { teknoloji, iibf }, bolumler);
    }

    private List<Personel> PersonelUret(List<Bolum> bolumler)
    {
        var liste = new List<Personel>();
        var sicil = 100001;

        Personel Ekle(Bolum bolum, string unvan, string ad, string soyad)
        {
            var p = new Personel
            {
                SicilNo = (sicil++).ToString(),
                Unvan = unvan,
                Ad = ad,
                Soyad = soyad,
                // "Adem Alpaslan Altun" → adem.altun@... ; "Humar Kahramanlı Örnek" → humar.kahramanliornek@...
                Eposta = $"{Sadelestir(ad.Split(' ')[0])}.{Sadelestir(soyad)}@selcuk.edu.tr",
                Bolum = bolum
            };
            bolum.Personeller.Add(p);
            liste.Add(p);
            return p;
        }

        foreach (var bolum in bolumler)
        {
            if (bolum.Kod == "BM")
            {
                // Gerçek ad ve unvanlar; listenin ilki bölüm başkanı.
                foreach (var (unvan, ad, soyad, _) in BmOgretimUyeleri) Ekle(bolum, unvan, ad, soyad);
                continue;
            }

            // Diğer bölümler: uydurma, yaygın isimler. İlk personel bölüm başkanı ve Prof. Dr.
            var kullanilan = new HashSet<string>();
            for (var i = 0; i < BolumBasinaPersonel; i++)
            {
                string ad, soyad;
                do
                {
                    ad = _f.Random.Bool() ? _f.PickRandom(BabaAdlari) : _f.PickRandom(AnneAdlari);
                    soyad = _f.PickRandom(Soyadlari);
                } while (!kullanilan.Add(ad + soyad));

                Ekle(bolum, i == 0 ? "Prof. Dr." : _f.PickRandom(Unvanlar), ad, soyad);
            }
        }
        return liste;
    }

    private List<Ogrenci> OgrencileriVeAtamalariUret(List<Bolum> bolumler, List<Personel> personeller)
    {
        var liste = new List<Ogrenci>();
        var bolumSira = 0;

        foreach (var bolum in bolumler)
        {
            bolumSira++;
            var danismanlar = personeller.Where(p => p.Bolum == bolum).ToList();
            // Danışmanlar sınıflara eşit bölünür (BM: 17 öğretim üyesi → 4+4+4+5); artan son sınıfa gider.
            var sinifBasina = danismanlar.Count / 4;

            for (var sinif = 1; sinif <= 4; sinif++)
            {
                var girisYili = AkademikYilBaslangic - sinif + 1;

                // Her sınıf seviyesinin kendi danışman grubu var (gerçekte de danışmanlar sınıfa göre değişiyor).
                var sinifDanismanlari = sinif < 4
                    ? danismanlar.Skip((sinif - 1) * sinifBasina).Take(sinifBasina).ToList()
                    : danismanlar.Skip(3 * sinifBasina).ToList();

                for (var sira = 1; sira <= SinifBasinaOgrenci; sira++)
                {
                    var kiz = _f.Random.Bool();
                    var o = new Ogrenci
                    {
                        // Örn. 23 001 0042 → 2023 girişli, 1. bölüm, 42. öğrenci
                        OgrenciNo = $"{girisYili % 100:00}{bolumSira:000}{sira:0000}",
                        Ad = _f.PickRandom(kiz ? KizAdlari : ErkekAdlari),
                        Soyad = _f.PickRandom(Soyadlari),
                        Bolum = bolum,
                        Sinif = (byte)sinif,
                        KayitDurumu = KayitDurumu.Aktif,
                        ObisSonGuncelleme = new DateTime(2026, 10, 1, 2, 0, 0)
                    };

                    var simdikiDanisman = sinifDanismanlari[sira % sinifDanismanlari.Count];
                    var baslangic = new DateOnly(girisYili, 9, 15);

                    // 2. sınıf ve üstündeki öğrencilerin %40'ının danışmanı geçmişte değişmiş olsun.
                    // Sunumdaki "danışman değişti, notlar kaybolmadı" senaryosu bu kayıtlarla gösterilir.
                    if (sinif >= 2 && _f.Random.Bool(0.4f))
                    {
                        var eskiDanisman = _f.PickRandom(danismanlar.Where(d => d != simdikiDanisman));
                        var degisimYili = _f.Random.Int(girisYili + 1, AkademikYilBaslangic);
                        var degisim = new DateOnly(degisimYili, 9, 15);

                        o.DanismanAtamalari.Add(new DanismanAtama
                        {
                            Personel = eskiDanisman,
                            SinifSeviyesi = 1,
                            AkademikYil = AkademikYil(girisYili),
                            BaslangicTarihi = baslangic,
                            BitisTarihi = degisim,
                            Kaynak = AtamaKaynagi.Obis
                        });
                        baslangic = degisim;
                    }

                    o.DanismanAtamalari.Add(new DanismanAtama
                    {
                        Personel = simdikiDanisman,
                        SinifSeviyesi = (byte)(baslangic.Year - girisYili + 1),
                        AkademikYil = AkademikYil(baslangic.Year),
                        BaslangicTarihi = baslangic,
                        BitisTarihi = null, // aktif atama
                        Kaynak = AtamaKaynagi.Obis
                    });

                    bolum.Ogrenciler.Add(o);
                    liste.Add(o);
                }
            }
        }
        return liste;
    }

    private void BilgiFormlariniUret(List<Ogrenci> ogrenciler)
    {
        foreach (var o in ogrenciler)
        {
            // Öğrencilerin %70'i formu doldurmuş olsun; kalanlar "formu eksik" raporunda görünür.
            if (!_f.Random.Bool(0.7f)) continue;

            var ekIsVar = _f.Random.Bool(0.25f);
            var guncelleme = new DateTime(2026, _f.Random.Int(9, 10), _f.Random.Int(1, 28),
                _f.Random.Int(8, 22), _f.Random.Int(0, 59), 0);

            // Memleket Konya ise çoğunlukla aile yanında; değilse yurt / öğrenci evi / akraba yanı.
            var il = _f.PickRandom(Iller);
            var barinma = il == "Konya"
                ? (_f.Random.Bool(0.85f) ? BarinmaTuru.AileYani : BarinmaTuru.OgrenciEvi)
                : _f.Random.WeightedRandom([BarinmaTuru.Yurt, BarinmaTuru.OgrenciEvi, BarinmaTuru.AkrabaYani], [0.5f, 0.4f, 0.1f]);

            // Acil durumda aranacak kişi: annesi veya babası (aynı soyad).
            var anne = _f.Random.Bool();
            var veli = $"{_f.PickRandom(anne ? AnneAdlari : BabaAdlari)} {o.Soyad} ({(anne ? "annesi" : "babası")})";

            o.BilgiFormu = new OgrenciBilgiFormu
            {
                CepTelefonu = Telefon(),
                Eposta = KisiselEposta(o.Ad, o.Soyad),
                Adres = KonyaAdresi(barinma),
                Il = il,
                AcilDurumKisi = veli,
                AcilDurumTelefon = Telefon(),
                BarinmaTuru = barinma,
                GelirAraligi = _f.Random.WeightedRandom(
                    [GelirAraligi.Belirtilmedi, GelirAraligi.AsgariUcretinAltinda, GelirAraligi.BirIkiAsgariUcret, GelirAraligi.IkiDortAsgariUcret, GelirAraligi.DortAsgariUcretUstu],
                    [0.10f, 0.15f, 0.40f, 0.25f, 0.10f]),
                BursDurumu = _f.Random.Bool(0.3f) ? _f.PickRandom(Burslar) : null,
                BursIhtiyaci = _f.Random.Bool(0.3f),
                EkIsteCalisiyor = ekIsVar,
                EkIsAciklamasi = ekIsVar ? _f.PickRandom(EkIsler) : null,
                IlgiAlanlari = string.Join(", ", _f.PickRandom(IlgiAlanlari, 2)),
                KariyerHedefi = _f.PickRandom(KariyerHedefleri),
                SonGuncelleme = guncelleme
            };

            // Formu dolduran her öğrenci önce KVKK onayı vermiştir.
            o.KvkkOnaylari.Add(new KvkkOnay
            {
                MetinSurumu = "1.0",
                OnayTarihi = guncelleme.AddMinutes(-3),
                IpAdresi = _f.Internet.Ip()
            });
        }
    }

    private void NotlariVeGorusmeleriUret(List<Ogrenci> ogrenciler)
    {
        var bugun = new DateOnly(2026, 10, 15);

        foreach (var o in ogrenciler)
        {
            // Danışmanı değişen öğrencilerin hepsine, diğerlerinin %35'ine not yazılmış olsun.
            var danismaniDegisti = o.DanismanAtamalari.Count > 1;
            if (!danismaniDegisti && !_f.Random.Bool(0.35f)) continue;

            var notSayisi = _f.Random.Int(1, 3);
            for (var i = 0; i < notSayisi; i++)
            {
                // Notu, o tarihte öğrencinin danışmanı olan kişi yazar.
                var atama = _f.PickRandom(o.DanismanAtamalari.ToList());
                var tarih = RastgeleTarih(atama.BaslangicTarihi, atama.BitisTarihi ?? bugun);
                var (kategori, icerik) = _f.PickRandom(NotSablonlari);

                o.Notlar.Add(new DanismanNotu
                {
                    YazanPersonel = atama.Personel,
                    Kategori = kategori,
                    Icerik = icerik,
                    OlusturmaTarihi = tarih
                });
            }

            if (_f.Random.Bool(0.3f))
            {
                var aktif = o.DanismanAtamalari.Single(a => a.BitisTarihi is null);
                var (konu, sonuc) = _f.PickRandom(GorusmeSablonlari);
                o.Gorusmeler.Add(new Gorusme
                {
                    Personel = aktif.Personel,
                    Tarih = RastgeleTarih(aktif.BaslangicTarihi, bugun),
                    Konu = konu,
                    Sonuc = sonuc
                });
            }
        }
    }

    private async Task KullanicilariUretAsync(
        List<Fakulte> fakulteler, List<Bolum> bolumler,
        List<Personel> personeller, List<Ogrenci> ogrenciler, CancellationToken ct)
    {
        var roller = Roller.Hepsi.ToDictionary(ad => ad, ad => new Rol(ad)
        {
            NormalizedName = ad.ToUpperInvariant(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        });
        db.Roles.AddRange(roller.Values);
        await db.SaveChangesAsync(ct);

        // Şifre hash'i bir kez hesaplanır ve tüm demo kullanıcılarda kullanılır.
        // (Hash hesaplamak bilerek yavaş bir işlemdir; 1000 kez yapmak dakikalar sürerdi.)
        var sifreHash = new PasswordHasher<Kullanici>().HashPassword(new Kullanici(), DemoSifre);

        Kullanici YeniKullanici(string kullaniciAdi, string adSoyad, string? eposta) => new()
        {
            UserName = kullaniciAdi,
            NormalizedUserName = kullaniciAdi.ToUpperInvariant(),
            Email = eposta,
            NormalizedEmail = eposta?.ToUpperInvariant(),
            EmailConfirmed = true,
            LockoutEnabled = true, // 5 hatalı şifre denemesinde hesap geçici kilitlenir
            PasswordHash = sifreHash,
            SecurityStamp = Guid.NewGuid().ToString("N").ToUpperInvariant(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            AdSoyad = adSoyad
        };

        // Sistem yöneticisi (bilgi işlem)
        var admin = YeniKullanici("admin", "Bilgi İşlem Yöneticisi", "bidb@selcuk.edu.tr");
        admin.Roller.Add(new KullaniciRol { Rol = roller[Roller.SistemYoneticisi], KapsamTuru = KapsamTuru.Universite });
        db.Users.Add(admin);

        // Personel: kullanıcı adı = sicil no. Herkes danışman; bazılarının ek yönetici rolü var.
        var teknoloji = fakulteler.Single(f => f.Kod == "TF");
        foreach (var p in personeller)
        {
            var k = YeniKullanici(p.SicilNo, p.TamAd, p.Eposta);
            k.Personel = p;
            k.Roller.Add(new KullaniciRol { Rol = roller[Roller.Danisman] });

            var bolumunPersoneli = p.Bolum.Personeller.ToList();
            if (bolumunPersoneli.IndexOf(p) == 0)
            {
                k.Roller.Add(new KullaniciRol
                {
                    Rol = roller[Roller.BolumBaskani],
                    KapsamTuru = KapsamTuru.Bolum,
                    KapsamId = p.BolumId
                });
            }

            // Teknoloji Fakültesi dekanı (BM öğretim üyesi) aynı zamanda fakülte yöneticisidir.
            // Böylece "Danışman + Fakülte Yöneticisi" rol değiştirme senaryosu gösterilebilir.
            if (p.Bolum.Kod == "BM" && p.Soyad == "Kahramanlı Örnek")
            {
                k.Roller.Add(new KullaniciRol
                {
                    Rol = roller[Roller.FakulteYoneticisi],
                    KapsamTuru = KapsamTuru.Fakulte,
                    KapsamId = teknoloji.Id
                });
            }
            db.Users.Add(k);
        }

        // Öğrenciler: kullanıcı adı = öğrenci no.
        foreach (var o in ogrenciler)
        {
            var k = YeniKullanici(o.OgrenciNo, o.AdSoyad, $"{o.OgrenciNo}@ogr.selcuk.edu.tr");
            k.Ogrenci = o;
            k.Roller.Add(new KullaniciRol { Rol = roller[Roller.Ogrenci] });
            db.Users.Add(k);
        }
    }

    /// <summary>Gerçek bir GSM ön eki + 7 hane: "0532 418 27 63".</summary>
    private string Telefon() =>
        $"{_f.PickRandom(GsmOnEkleri)} {_f.Random.Int(200, 999)} {_f.Random.Int(10, 99)} {_f.Random.Int(10, 99)}";

    /// <summary>"zeynep.yilmaz04@gmail.com" gibi kişisel adres.</summary>
    private string KisiselEposta(string ad, string soyad)
    {
        var a = Sadelestir(ad.Split(' ')[0]);
        var s = Sadelestir(soyad);
        var kullanici = _f.Random.Int(0, 3) switch
        {
            0 => $"{a}.{s}",
            1 => $"{a}{s}{_f.Random.Int(1, 99):00}",
            2 => $"{a}.{s}{_f.Random.Int(2003, 2008) % 100:00}",
            _ => $"{a}_{s}"
        };
        return $"{kullanici}@{_f.PickRandom(EpostaAlanlari)}";
    }

    /// <summary>Konya'da gerçek ilçe/mahalle adlarıyla adres. Yurtta kalanlar için yurt adı.</summary>
    private string KonyaAdresi(BarinmaTuru barinma)
    {
        var (ilce, mahalleler, caddeler) = _f.PickRandom(KonyaIlceleri);
        var mahalle = _f.PickRandom(mahalleler);

        if (barinma == BarinmaTuru.Yurt)
            return $"{_f.PickRandom(Yurtlar)}, {mahalle} Mah., {ilce} / Konya";

        var yol = _f.Random.Bool(0.3f) ? _f.PickRandom(caddeler) : _f.PickRandom(Sokaklar);
        return $"{mahalle} Mah. {yol} No: {_f.Random.Int(1, 85)} Daire: {_f.Random.Int(1, 16)}, {ilce} / Konya";
    }

    private DateTime RastgeleTarih(DateOnly baslangic, DateOnly bitis)
    {
        var gun = _f.Random.Int(0, Math.Max(0, bitis.DayNumber - baslangic.DayNumber));
        return baslangic.AddDays(gun).ToDateTime(new TimeOnly(_f.Random.Int(9, 17), _f.Random.Int(0, 59)));
    }

    private static string AkademikYil(int baslangicYili) => $"{baslangicYili}-{baslangicYili + 1}";
}
