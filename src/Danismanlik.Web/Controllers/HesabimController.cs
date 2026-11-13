using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Web.Kimlik;
using Danismanlik.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>
/// "Hesabım" sayfası: hesap bilgileri, son girişler ve
/// (personel için) ofis konumu ile görüşme saatleri.
/// HesapController'dan ayrıdır: o sınıf [AllowAnonymous] (giriş sayfası), bu sayfa ise giriş ister.
/// </summary>
public class HesabimController(
    IKullaniciBaglamiSaglayici baglam,
    IHesapServisi hesaplar) : TemelController(baglam)
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var sayfa = await SayfaHazirlaAsync(ct);
        return sayfa is null ? Challenge() : View(sayfa);
    }

    [HttpPost]
    public async Task<IActionResult> OfisKaydet([Bind(Prefix = "Ofis")] OfisFormu form, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k?.PersonelId is not int personelId) return Forbid();

        foreach (var anahtar in ModelState.Keys.Where(a => !a.StartsWith("Ofis.")).ToList()) ModelState.Remove(anahtar);

        for (var i = 0; i < form.Saatler.Count; i++)
        {
            var s = form.Saatler[i];
            if (!s.Var) continue;
            if (s.Baslangic is null || s.Bitis is null)
                ModelState.AddModelError($"Ofis.Saatler[{i}].Baslangic", $"{Gunler.Ad(s.Gun)}: başlangıç ve bitiş saatini girin.");
            else if (s.Bitis <= s.Baslangic)
                ModelState.AddModelError($"Ofis.Saatler[{i}].Bitis", $"{Gunler.Ad(s.Gun)}: bitiş saati başlangıçtan sonra olmalı.");
        }

        if (!ModelState.IsValid)
        {
            var sayfa = await SayfaHazirlaAsync(ct);
            if (sayfa is null) return Challenge();
            sayfa.Ofis = form;
            return View(nameof(Index), sayfa);
        }

        await hesaplar.OfisKaydetAsync(personelId, form, ct);
        Bildir("Ofis ve görüşme saatleriniz kaydedildi. Öğrencileriniz bu bilgileri profillerinde görür.");
        return RedirectToAction(nameof(Index), null, "ofis");
    }

    /// <summary>Çoklu rolü olan kullanıcı aktif rolünü değiştirir. Sadece kendi rollerinden birini seçebilir.</summary>
    [HttpPost]
    public IActionResult RolDegistir(string rol)
    {
        if (!AktifRol.Secenekler(User).Contains(rol))
        {
            Bildir("Bu role sahip değilsiniz.", basarili: false);
            return RedirectToAction("Index", "Home");
        }

        Response.Cookies.Append(AktifRol.CerezAdi, rol, AktifRol.CerezAyarlari(Request.IsHttps));
        Bildir($"Artık {Roller.GorunenAd(rol)} rolüyle işlem yapıyorsunuz.");
        return RedirectToAction("Index", "Home");
    }

    private async Task<HesabimSayfasi?> SayfaHazirlaAsync(CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return null;

        var hesap = await hesaplar.GetirAsync(k, ct);
        if (hesap is null) return null;

        return new HesabimSayfasi
        {
            Hesap = hesap,
            Ofis = k.PersonelId is int pid ? await hesaplar.OfisFormuGetirAsync(pid, ct) : null
        };
    }
}
