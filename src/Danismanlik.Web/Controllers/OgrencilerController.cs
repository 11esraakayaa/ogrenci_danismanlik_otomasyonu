using Danismanlik.Application.Akademik;
using Danismanlik.Application.Kimlik;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Application.Raporlar;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Danışman ve yöneticilerin öğrenci listesi, öğrenci detayı, not ve görüşme işlemleri.</summary>
[Authorize(Roles = Roller.OgrenciGorebilenler)]
public class OgrencilerController(
    IKullaniciBaglamiSaglayici baglam,
    IOgrenciServisi ogrenciler,
    INotServisi notlar,
    IRaporServisi raporlar,
    IAkademikDurumServisi akademik) : TemelController(baglam)
{
    public async Task<IActionResult> Index([FromQuery] OgrenciFiltre filtre, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        // Rol değiştirme sonrası aktif rol tek olduğundan bu seçim normalde görünmez; birden fazla rol aynı anda
        // aktif olursa (ör. ileride "tüm roller" modu eklenirse) bölüm başkanı tüm bölüm / kendi öğrencileri arasında seçer.
        var kapsamSecimi = k.KapsamliYoneticiMi && k.RolVarMi(Roller.Danisman);
        if (!k.KapsamliYoneticiMi) filtre.Kapsam = null;

        // Bölüm başkanı / fakülte yöneticisi rapordan bir danışmana tıkladıysa o danışmanın öğrencileri listelenir.
        var seciliDanisman = filtre.DanismanId is int did && k.KapsamliYoneticiMi
            ? await raporlar.DanismanGetirAsync(k, did, ct)
            : null;
        if (seciliDanisman is null) filtre.DanismanId = null;

        var sonuc = await ogrenciler.ListeleAsync(k, filtre, ct: ct);
        var ozet = await ogrenciler.OzetAsync(k, filtre.Kapsam, filtre.DanismanId, ct);
        var epostalar = string.IsNullOrEmpty(filtre.Durum) ? null : await ogrenciler.EpostaListesiAsync(k, filtre, ct);

        return View(new OgrenciListeSayfasi
        {
            Filtre = filtre,
            Sonuc = sonuc,
            Ozet = ozet,
            KapsamSecimiVar = kapsamSecimi,
            Epostalar = epostalar,
            SeciliDanisman = seciliDanisman,
            DanismanSutunuGoster = k.KapsamliYoneticiMi && filtre.Kapsam != "benim" && seciliDanisman is null
        });
    }

    public async Task<IActionResult> Detay(int id, string? sekme, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        var ogrenci = await ogrenciler.DetayGetirAsync(k, id, IpAdresi, ct);
        // Yetkisi olmayan biri için "yok" ile "yetkin yok" aynı cevabı alır: başka öğrencilerin varlığı sızdırılmaz.
        if (ogrenci is null) return NotFound();

        return View(new OgrenciDetaySayfasi
        {
            Ogrenci = ogrenci,
            BenimPersonelId = k.PersonelId,
            NotEkleyebilir = k.PersonelId is not null,
            Sekme = sekme ?? "bilgiler",
            Akademik = await akademik.GetirAsync(k, id, ct)
        });
    }

    [HttpPost]
    public async Task<IActionResult> NotEkle(NotEkleModel m, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        if (!ModelState.IsValid)
            Bildir("Not içeriği boş olamaz.", basarili: false);
        else if (await notlar.NotEkleAsync(k, m.OgrenciId, m.Kategori, m.Icerik, ct))
            Bildir("Not eklendi.");
        else
            Bildir("Not eklenemedi.", basarili: false);

        // Post-Redirect-Get: sayfa yenilenince form tekrar gönderilmez.
        return RedirectToAction(nameof(Detay), new { id = m.OgrenciId, sekme = "notlar" });
    }

    [HttpPost]
    public async Task<IActionResult> NotSil(int id, int ogrenciId, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        var silindi = await notlar.NotSilAsync(k, id, ct);
        Bildir(silindi ? "Not silindi." : "Sadece kendi yazdığınız notları silebilirsiniz.", silindi);
        return RedirectToAction(nameof(Detay), new { id = ogrenciId, sekme = "notlar" });
    }

    [HttpPost]
    public async Task<IActionResult> GorusmeEkle(GorusmeEkleModel m, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        if (!ModelState.IsValid)
            Bildir("Görüşme konusunu yazın.", basarili: false);
        else if (await notlar.GorusmeEkleAsync(k, m.OgrenciId, m.Tarih, m.Konu, m.Sonuc, ct))
            Bildir("Görüşme kaydedildi.");
        else
            Bildir("Görüşme kaydedilemedi.", basarili: false);

        return RedirectToAction(nameof(Detay), new { id = m.OgrenciId, sekme = "gorusmeler" });
    }
}
