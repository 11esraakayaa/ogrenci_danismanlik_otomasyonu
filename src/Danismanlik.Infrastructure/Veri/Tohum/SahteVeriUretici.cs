using Bogus;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Domain.Varliklar;
using Danismanlik.Infrastructure.Kimlik;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static Danismanlik.Infrastructure.Veri.Tohum.SahteVeriKaynaklari;

namespace Danismanlik.Infrastructure.Veri.Tohum;

/// <summary>
/// Geliştirme ve demo için gerçekçi sahte veri üretir (Bogus kütüphanesi, Türkçe yerelleştirme).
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

        log.LogInformation("Sahte veri hazır: {Bolum} bölüm, {Personel} personel, {Ogrenci} öğrenci.",
            bolumler.Count, personeller.Count, ogrenciler.Count);
    }

    private static (List<Fakulte>, List<Bolum>) BirimleriUret()
    {
        var muhendislik = new Fakulte { Kod = "MUH", Ad = "Mühendislik Fakültesi" };
        var iibf = new Fakulte { Kod = "IIBF", Ad = "İktisadi ve İdari Bilimler Fakültesi" };

        var bolumler = new List<Bolum>
        {
            new() { Kod = "BM", Ad = "Bilgisayar Mühendisliği", Fakulte = muhendislik },
            new() { Kod = "EEM", Ad = "Elektrik-Elektronik Mühendisliği", Fakulte = muhendislik },
            new() { Kod = "ISL", Ad = "İşletme", Fakulte = iibf }
        };
        foreach (var b in bolumler) b.Fakulte.Bolumler.Add(b);

        return (new List<Fakulte> { muhendislik, iibf }, bolumler);
    }

    private List<Personel> PersonelUret(List<Bolum> bolumler)
    {
        var liste = new List<Personel>();
        var sicil = 100001;

        foreach (var bolum in bolumler)
        {
            for (var i = 0; i < BolumBasinaPersonel; i++)
            {
                var ad = _f.Name.FirstName();
                var soyad = _f.Name.LastName();
                var p = new Personel
                {
                    SicilNo = (sicil++).ToString(),
                    // Her bölümün ilk personeli bölüm başkanıdır, unvanı Prof. Dr.
                    Unvan = i == 0 ? "Prof. Dr." : _f.PickRandom(Unvanlar),
                    Ad = ad,
                    Soyad = soyad,
                    Eposta = $"{Sadelestir(ad)}.{Sadelestir(soyad)}{sicil % 100}@selcuk.edu.tr",
                    Bolum = bolum
                };
                bolum.Personeller.Add(p);
                liste.Add(p);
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

            for (var sinif = 1; sinif <= 4; sinif++)
            {
                var girisYili = AkademikYilBaslangic - sinif + 1;

                // Her sınıf seviyesinin iki danışmanı var (gerçekte de danışmanlar sınıfa göre değişiyor).
                var sinifDanismanlari = danismanlar.Skip((sinif - 1) * 2).Take(2).ToList();

                for (var sira = 1; sira <= SinifBasinaOgrenci; sira++)
                {
                    var o = new Ogrenci
                    {
                        // Örn. 23 001 0042 → 2023 girişli, 1. bölüm, 42. öğrenci
                        OgrenciNo = $"{girisYili % 100:00}{bolumSira:000}{sira:0000}",
                        Ad = _f.Name.FirstName(),
                        Soyad = _f.Name.LastName(),
                        Bolum = bolum,
                        Sinif = (byte)sinif,
                        KayitDurumu = KayitDurumu.Aktif,
                        ObisSonGuncelleme = new DateTime(2026, 10, 1, 2, 0, 0)
                    };

                    var simdikiDanisman = sinifDanismanlari[sira % 2];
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

            o.BilgiFormu = new OgrenciBilgiFormu
            {
                CepTelefonu = Telefon(),
                Eposta = $"{o.OgrenciNo}@ogr.selcuk.edu.tr",
                Adres = _f.Address.FullAddress(),
                Il = _f.Random.Bool(0.35f) ? "Konya" : _f.PickRandom(Iller),
                AcilDurumKisi = _f.Name.FullName(),
                AcilDurumTelefon = Telefon(),
                BarinmaTuru = _f.Random.Enum<BarinmaTuru>(),
                GelirAraligi = _f.Random.Enum<GelirAraligi>(),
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
        var muhendislik = fakulteler.Single(f => f.Kod == "MUH");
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

            // Örnek: Bilgisayar Müh. bölümünün 2. personeli aynı zamanda fakülte yöneticisi (dekan yardımcısı).
            if (p.Bolum.Kod == "BM" && bolumunPersoneli.IndexOf(p) == 1)
            {
                k.Roller.Add(new KullaniciRol
                {
                    Rol = roller[Roller.FakulteYoneticisi],
                    KapsamTuru = KapsamTuru.Fakulte,
                    KapsamId = muhendislik.Id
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

    private string Telefon() =>
        $"05{_f.Random.Int(30, 59)} {_f.Random.Int(100, 999)} {_f.Random.Int(10, 99)} {_f.Random.Int(10, 99)}";

    private DateTime RastgeleTarih(DateOnly baslangic, DateOnly bitis)
    {
        var gun = _f.Random.Int(0, Math.Max(0, bitis.DayNumber - baslangic.DayNumber));
        return baslangic.AddDays(gun).ToDateTime(new TimeOnly(_f.Random.Int(9, 17), _f.Random.Int(0, 59)));
    }

    private static string AkademikYil(int baslangicYili) => $"{baslangicYili}-{baslangicYili + 1}";
}
