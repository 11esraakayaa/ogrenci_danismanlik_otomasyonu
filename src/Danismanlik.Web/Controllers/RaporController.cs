using System.Text;
using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Application.Raporlar;
using Danismanlik.Domain.Sabitler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Bölüm başkanı ve fakülte yöneticisi raporları.</summary>
[Authorize(Roles = Roller.Yoneticiler)]
public class RaporController(
    IKullaniciBaglamiSaglayici baglam,
    IRaporServisi raporlar,
    IOgrenciServisi ogrenciler,
    IErisimKaydiServisi erisim) : TemelController(baglam)
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();
        return View(await raporlar.OzetGetirAsync(k, ct));
    }

    /// <summary>
    /// Öğrenci listesini Excel'de açılabilen CSV olarak indirir.
    /// Ayraç ";" ve dosya başında UTF-8 BOM vardır: Türkçe Excel ikisini de doğru tanır.
    /// </summary>
    public async Task<IActionResult> DisariAktar(string? durum, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        var sonuc = await ogrenciler.ListeleAsync(k, new OgrenciFiltre { Durum = durum, Kapsam = "tum" }, sayfaBoyutu: 100_000, ct: ct);

        var sb = new StringBuilder();
        sb.AppendLine("Öğrenci No;Ad Soyad;Bölüm;Sınıf;Danışman;Telefon;Form;Burs İhtiyacı;Ek İş;Not Sayısı");
        foreach (var o in sonuc.Kayitlar)
        {
            sb.AppendLine(string.Join(';',
                o.OgrenciNo, Temizle(o.AdSoyad), Temizle(o.Bolum), o.Sinif, Temizle(o.Danisman ?? "-"), o.CepTelefonu ?? "-",
                o.FormVar ? "Dolduruldu" : "Eksik", o.BursIhtiyaci ? "Evet" : "Hayır", o.EkIsteCalisiyor ? "Evet" : "Hayır", o.NotSayisi));
        }

        await erisim.KaydetAsync(k.KullaniciId, null, $"{ErisimIslemleri.DisaAktarim} ({durum ?? "tümü"}, {sonuc.Toplam} kayıt)", IpAdresi, ct);

        var icerik = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var dosya = $"ogrenciler-{durum ?? "tumu"}-{DateTime.Now:yyyyMMdd}.csv";
        return File(icerik, "text/csv", dosya);
    }

    // Excel'de formül enjeksiyonunu (=, +, -, @ ile başlayan hücreler) ve ayraç karışmasını önler.
    private static string Temizle(string s)
    {
        s = s.Replace(';', ',').Replace('\n', ' ');
        return s.Length > 0 && "=+-@".Contains(s[0]) ? "'" + s : s;
    }
}
