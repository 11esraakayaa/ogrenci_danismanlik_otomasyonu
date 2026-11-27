using Danismanlik.Application.Kimlik;
using Danismanlik.Application.Raporlar;
using Danismanlik.Application.Yonetim;
using Danismanlik.Domain.Sabitler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Sistem yöneticisi (bilgi işlem) ekranları.</summary>
[Authorize(Roles = Roller.SistemYoneticisi)]
public class YonetimController(
    IKullaniciBaglamiSaglayici baglam,
    IVeritabaniOzetiServisi ozet,
    IYonetimServisi yonetim) : TemelController(baglam)
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await ozet.GetirAsync(ct));

    public async Task<IActionResult> Kullanicilar(string? arama, string? rol, int sayfa = 1, CancellationToken ct = default)
    {
        ViewData["Arama"] = arama;
        ViewData["Rol"] = rol;
        return View(await yonetim.KullanicilariListeleAsync(arama, rol, sayfa, ct));
    }

    [HttpPost]
    public async Task<IActionResult> AktiflikDegistir(int id, string? arama, string? rol, int sayfa, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k?.KullaniciId == id)
            Bildir("Kendi hesabınızı pasif yapamazsınız.", basarili: false);
        else if (await yonetim.AktiflikDegistirAsync(id, ct))
            Bildir("Kullanıcının durumu güncellendi.");

        return RedirectToAction(nameof(Kullanicilar), new { arama, rol, sayfa });
    }

    public async Task<IActionResult> ErisimKayitlari([FromQuery] ErisimFiltre filtre, CancellationToken ct)
    {
        ViewData["Filtre"] = filtre;
        return View(await yonetim.ErisimKayitlariAsync(filtre, ct));
    }

    /// <summary>Bilgi formu doldurma oranları: bölüm × sınıf (sadece sayılar).</summary>
    public async Task<IActionResult> FormDurumu(CancellationToken ct) => View(await ozet.FormDurumuAsync(ct));

    /// <summary>Danışmanı değişmiş öğrenciler ve danışmanlık geçmişleri.</summary>
    public async Task<IActionResult> DanismanDegisiklikleri(string? arama, int? bolumId, int sayfa = 1, CancellationToken ct = default)
    {
        ViewData["Arama"] = arama;
        ViewData["BolumId"] = bolumId;
        ViewData["Bolumler"] = await ozet.BolumleriListeleAsync(ct);
        return View(await ozet.DanismanDegisiklikleriAsync(arama, bolumId, sayfa, ct));
    }

    public async Task<IActionResult> Senkron(CancellationToken ct) => View(await yonetim.SenkronKayitlariAsync(ct));
}
