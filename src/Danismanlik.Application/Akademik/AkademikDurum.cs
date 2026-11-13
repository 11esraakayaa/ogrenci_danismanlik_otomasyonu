using System.ComponentModel.DataAnnotations;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;

namespace Danismanlik.Application.Akademik;

// =====================================================================================
// TRANSKRİPT + MÜFREDAT KONTROLÜ
// Mevcut sistem öğrencinin notlarını gösteriyor ama "ders planındaki her zorunlu dersi almış ve
// geçmiş mi?" sorusunu cevaplamıyor. Bu dosya o soruyu cevaplayan kuralları içerir.
// Kurallar veritabanından bağımsız, düz C# ile yazıldı: test etmesi ve sunumda anlatması kolay.
// =====================================================================================

/// <summary>Bir müfredat dersinin öğrenci açısından durumu.</summary>
public enum MufredatDurumu
{
    [Display(Name = "Geçti")] Gecti,
    [Display(Name = "Koşullu geçti")] KosulluGecti,
    [Display(Name = "Devam ediyor")] DevamEdiyor,
    [Display(Name = "Kaldı, tekrar almadı")] Kaldi,
    [Display(Name = "Hiç almadı")] Alinmadi,
    [Display(Name = "Henüz zamanı gelmedi")] Gelecek
}

public sealed record DenemeDto(string AkademikYil, Donem Donem, string? HarfNotu, DersDurumu Durum);

public sealed record MufredatDersiDto(
    string Kod,
    string Ad,
    byte Yariyil,
    DersTuru Tur,
    byte Akts,
    MufredatDurumu Durum,
    string? SonHarfNotu,
    IReadOnlyList<DenemeDto> Denemeler);

public sealed record SecmeliDurumuDto(byte Yariyil, DersTuru Tur, int Gereken, int Tamamlanan, int DevamEden)
{
    public bool Eksik(byte simdikiYariyil) => Yariyil < simdikiYariyil && Tamamlanan + DevamEden < Gereken;
}

/// <summary>Tur: "kritik", "uyari" veya "bilgi" (arayüzdeki renk).</summary>
public sealed record AkademikUyariDto(string Tur, string Ikon, string Metin);

public sealed record AkademikDurumDto(
    bool MufredatVar,
    byte SimdikiYariyil,
    string SimdikiDonem,
    decimal? Gano,
    int TamamlananAkts,
    int MufredatAkts,
    IReadOnlyList<MufredatDersiDto> Dersler,
    IReadOnlyList<SecmeliDurumuDto> Secmeliler,
    IReadOnlyList<AkademikUyariDto> Uyarilar)
{
    public int EksikZorunluSayisi => Dersler.Count(d => d.Tur == DersTuru.Zorunlu && d.Durum is MufredatDurumu.Kaldi or MufredatDurumu.Alinmadi);
}

public interface IAkademikDurumServisi
{
    /// <summary>Danışman / yönetici için: yetki OgrenciErisimi kuralıyla kontrol edilir. Yetki yoksa null.</summary>
    Task<AkademikDurumDto?> GetirAsync(KullaniciBaglami k, int ogrenciId, CancellationToken ct = default);

    /// <summary>Öğrencinin kendi akademik durumu.</summary>
    Task<AkademikDurumDto?> KendiDurumumAsync(KullaniciBaglami k, CancellationToken ct = default);
}

/// <summary>
/// Hangi dönemdeyiz? Gerçek kurulumda aktif dönem OBİS'ten okunmalı; şimdilik takvimden çıkarılır:
/// Eylül–Ocak güz, Şubat–Haziran bahar, Temmuz–Ağustos yaz.
/// </summary>
public static class AkademikTakvim
{
    public static (string AkademikYil, Donem Donem) Simdiki(DateTime bugun)
    {
        var yil = bugun.Month >= 9 ? bugun.Year : bugun.Year - 1;
        var donem = bugun.Month switch
        {
            >= 9 or 1 => Donem.Guz,
            >= 2 and <= 6 => Donem.Bahar,
            _ => Donem.Yaz
        };
        return ($"{yil}-{yil + 1}", donem);
    }

    /// <summary>Güz: 2·sınıf−1, bahar: 2·sınıf. Yaz döneminde o yılın iki yarıyılı da bitmiş sayılır.</summary>
    public static int YariyilEki(Donem d) => d switch { Donem.Guz => -1, Donem.Bahar => 0, _ => 1 };

    public static byte SimdikiYariyil(byte sinif, Donem d) => (byte)Math.Max(1, sinif * 2 + YariyilEki(d));
}

/// <summary>Harf notlarının 4'lük sistemdeki katsayısı (GANO hesabı için). DZ = devamsız, 0 sayılır.</summary>
public static class HarfNotlari
{
    public static readonly IReadOnlyDictionary<string, decimal> Katsayilar = new Dictionary<string, decimal>
    {
        ["AA"] = 4.0m, ["BA"] = 3.5m, ["BB"] = 3.0m, ["CB"] = 2.5m, ["CC"] = 2.0m,
        ["DC"] = 1.5m, ["DD"] = 1.0m, ["FD"] = 0.5m, ["FF"] = 0m, ["DZ"] = 0m
    };
}

// ---- Analizin girdileri: veritabanından okunmuş sade satırlar ----
public sealed record MufredatSatiri(int DersId, string Kod, string Ad, byte Yariyil, DersTuru Tur, byte Akts);
public sealed record KuralSatiri(byte Yariyil, DersTuru Tur, byte GerekenAdet);
public sealed record TranskriptSatiri(int DersId, string AkademikYil, Donem Donem, string? HarfNotu, DersDurumu Durum);

public static class AkademikAnaliz
{
    public const decimal MezuniyetGanoSiniri = 2.00m;
    public const decimal KrediLimitiGanoSiniri = 1.50m;

    public static AkademikDurumDto Hesapla(
        byte simdikiYariyil,
        string simdikiDonem,
        IReadOnlyList<MufredatSatiri> mufredat,
        IReadOnlyList<KuralSatiri> kurallar,
        IReadOnlyList<TranskriptSatiri> transkript)
    {
        if (mufredat.Count == 0)
            return new AkademikDurumDto(false, simdikiYariyil, simdikiDonem, null, 0, 0, [], [], []);

        // Denemeler eskiden yeniye sıralı: "son deneme" listenin sonudur.
        var denemeler = transkript
            .GroupBy(t => t.DersId)
            .ToDictionary(g => g.Key, g => g
                .OrderBy(t => t.AkademikYil).ThenBy(t => t.Donem)
                .Select(t => new DenemeDto(t.AkademikYil, t.Donem, t.HarfNotu, t.Durum))
                .ToList());

        var dersler = new List<MufredatDersiDto>();
        foreach (var d in mufredat)
        {
            var liste = denemeler.GetValueOrDefault(d.DersId) ?? [];

            // Seçmeli dersler sadece alındıysa listelenir; havuzdaki diğer dersler "eksik" değildir.
            if (d.Tur is DersTuru.TeknikSecmeli or DersTuru.SosyalSecmeli && liste.Count == 0) continue;

            var durum = DurumBul(d.Yariyil, simdikiYariyil, liste);
            var sonNot = liste.LastOrDefault(x => x.HarfNotu is not null)?.HarfNotu;
            dersler.Add(new MufredatDersiDto(d.Kod, d.Ad, d.Yariyil, d.Tur, d.Akts, durum, sonNot, liste));
        }

        dersler = dersler.OrderBy(x => x.Yariyil).ThenBy(x => x.Tur).ThenBy(x => x.Kod).ToList();

        // Seçmeli havuz kuralları: adet kontrolü.
        var secmeliler = kurallar
            .OrderBy(k => k.Yariyil).ThenBy(k => k.Tur)
            .Select(k =>
            {
                var havuz = dersler.Where(x => x.Yariyil == k.Yariyil && x.Tur == k.Tur).ToList();
                return new SecmeliDurumuDto(k.Yariyil, k.Tur, k.GerekenAdet,
                    havuz.Count(x => x.Durum is MufredatDurumu.Gecti or MufredatDurumu.KosulluGecti),
                    havuz.Count(x => x.Durum == MufredatDurumu.DevamEdiyor));
            })
            .ToList();

        // GANO: her dersin SON harf notu, AKTS ağırlıklı. (Hesap yöntemi yönetmelikle teyit edilmeli;
        // gerçek kurulumda GANO zaten OBİS'ten hazır gelir.)
        decimal toplamPuan = 0, toplamAkts = 0;
        foreach (var x in dersler)
        {
            if (x.SonHarfNotu is null || !HarfNotlari.Katsayilar.TryGetValue(x.SonHarfNotu, out var katsayi)) continue;
            toplamPuan += katsayi * x.Akts;
            toplamAkts += x.Akts;
        }
        decimal? gano = toplamAkts == 0 ? null : Math.Round(toplamPuan / toplamAkts, 2);

        var tamamlananAkts = dersler.Where(x => x.Durum is MufredatDurumu.Gecti or MufredatDurumu.KosulluGecti).Sum(x => x.Akts);

        // Seçmeli havuzlardan alınması gereken AKTS'yi havuzdaki tipik ders AKTS'si ile tahmin et.
        var mufredatAkts = mufredat.Where(m => m.Tur is DersTuru.Zorunlu or DersTuru.Staj).Sum(m => m.Akts)
            + kurallar.Sum(k => k.GerekenAdet * (mufredat.FirstOrDefault(m => m.Yariyil == k.Yariyil && m.Tur == k.Tur)?.Akts ?? 0));

        var uyarilar = UyarilariUret(simdikiYariyil, gano, dersler, secmeliler, mufredat, denemeler);

        return new AkademikDurumDto(true, simdikiYariyil, simdikiDonem, gano, tamamlananAkts, mufredatAkts, dersler, secmeliler, uyarilar);
    }

    private static MufredatDurumu DurumBul(byte dersYariyili, byte simdikiYariyil, List<DenemeDto> denemeler)
    {
        if (denemeler.Any(x => x.Durum == DersDurumu.Gecti)) return MufredatDurumu.Gecti;
        if (denemeler.Any(x => x.Durum == DersDurumu.KosulluGecti)) return MufredatDurumu.KosulluGecti;
        if (denemeler.Any(x => x.Durum == DersDurumu.DevamEdiyor)) return MufredatDurumu.DevamEdiyor;
        if (denemeler.Count > 0) return MufredatDurumu.Kaldi;
        return dersYariyili < simdikiYariyil ? MufredatDurumu.Alinmadi : MufredatDurumu.Gelecek;
    }

    private static List<AkademikUyariDto> UyarilariUret(
        byte simdikiYariyil, decimal? gano,
        List<MufredatDersiDto> dersler, List<SecmeliDurumuDto> secmeliler,
        IReadOnlyList<MufredatSatiri> mufredat, Dictionary<int, List<DenemeDto>> denemeler)
    {
        var u = new List<AkademikUyariDto>();

        foreach (var d in dersler.Where(x => x.Tur == DersTuru.Zorunlu && x.Durum == MufredatDurumu.Kaldi))
        {
            var son = d.Denemeler[^1];
            u.Add(new("kritik", "bi-x-octagon",
                $"Kaldığı ve tekrar almadığı zorunlu ders: {d.Kod} {d.Ad} ({son.HarfNotu ?? son.Durum.Ad()}, {son.AkademikYil} {son.Donem.Ad()}). Açıldığı ilk dönemde (veya yaz okulunda) tekrar alınmalı."));
        }

        foreach (var d in dersler.Where(x => x.Tur == DersTuru.Zorunlu && x.Durum == MufredatDurumu.Alinmadi))
        {
            u.Add(new("kritik", "bi-question-octagon",
                $"Hiç almadığı zorunlu ders: {d.Kod} {d.Ad} ({d.Yariyil}. yarıyıl dersi). Ders kaydında unutulmuş olabilir."));
        }

        foreach (var s in secmeliler.Where(x => x.Eksik(simdikiYariyil)))
        {
            u.Add(new("uyari", "bi-list-check",
                $"{s.Yariyil}. yarıyıl {s.Tur.Ad().ToLower()} havuzundan {s.Gereken} ders alınmalı; {s.Tamamlanan} tamamlandı" +
                (s.DevamEden > 0 ? $", {s.DevamEden} devam ediyor." : ".")));
        }

        var tekrar = dersler.Where(x => x.Durum == MufredatDurumu.DevamEdiyor && x.Denemeler.Count > 1).ToList();
        if (tekrar.Count > 0)
            u.Add(new("bilgi", "bi-arrow-repeat", $"Bu dönem tekrar aldığı ders: {string.Join(", ", tekrar.Select(x => x.Ad))}."));

        var kosullu = dersler.Where(x => x.Durum == MufredatDurumu.KosulluGecti).ToList();
        if (kosullu.Count > 0)
            u.Add(new("bilgi", "bi-exclamation-circle",
                $"{kosullu.Count} derste koşullu geçme notu (DC/DD) var: {string.Join(", ", kosullu.Select(x => x.Kod))}. Dönem ortalaması yönetmelikteki sınırın altında kalırsa bu dersler başarısız sayılır."));

        // Staj: 4. yarıyıl sonundan itibaren yazın yapılır, 8. yarıyılda kaydedilip değerlendirilir.
        // 8. yarıyıldaki öğrencinin ders kaydında staj yoksa uyarılır.
        if (simdikiYariyil >= 8)
        {
            foreach (var staj in mufredat.Where(m => m.Tur == DersTuru.Staj))
            {
                var liste = denemeler.GetValueOrDefault(staj.DersId) ?? [];
                if (!liste.Any(x => x.Durum is DersDurumu.Gecti or DersDurumu.KosulluGecti or DersDurumu.DevamEdiyor))
                    u.Add(new("uyari", "bi-briefcase", $"{staj.Ad} ders kaydında yok; mezuniyet için gerekli (toplam 40 iş günü)."));
            }
        }

        if (gano is decimal g)
        {
            if (g < KrediLimitiGanoSiniri)
                u.Add(new("kritik", "bi-graph-down-arrow", $"GANO {g:0.00}: 1,50'nin altında. Dönemlik ders yükü 30 AKTS ile sınırlı; mezuniyet için en az 2,00 gerekli."));
            else if (g < MezuniyetGanoSiniri)
                u.Add(new("uyari", "bi-graph-down-arrow", $"GANO {g:0.00}: mezuniyet için gereken 2,00'nin altında."));
        }

        return u;
    }
}
