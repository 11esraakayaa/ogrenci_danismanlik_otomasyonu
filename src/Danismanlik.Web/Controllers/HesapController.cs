using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Infrastructure.Kimlik;
using Danismanlik.Web.Kimlik;
using Danismanlik.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

[AllowAnonymous]
public class HesapController(
    SignInManager<Kullanici> signInManager,
    UserManager<Kullanici> userManager,
    IErisimKaydiServisi erisim,
    IWebHostEnvironment env) : Controller
{
    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewData["DemoGoster"] = env.IsDevelopment();
        return View(new GirisModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Giris(GirisModel m)
    {
        ViewData["DemoGoster"] = env.IsDevelopment();
        if (!ModelState.IsValid) return View(m);

        // Hata mesajı bilerek genel tutulur: "kullanıcı yok" ile "şifre yanlış" ayrımı saldırgana bilgi verir.
        const string genelHata = "Kullanıcı adı veya şifre hatalı.";

        var kullanici = await userManager.FindByNameAsync(m.KullaniciAdi.Trim());
        if (kullanici is null || !kullanici.Aktif)
        {
            ModelState.AddModelError(string.Empty, genelHata);
            return View(m);
        }

        var sonuc = await signInManager.PasswordSignInAsync(kullanici, m.Sifre, m.BeniHatirla, lockoutOnFailure: true);
        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesabınız 5 dakika kilitlendi.");
            return View(m);
        }
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError(string.Empty, genelHata);
            return View(m);
        }

        // Aynı tarayıcıda önceki kullanıcının seçtiği rol kalmasın: yeni girişte varsayılan rolle başlanır.
        Response.Cookies.Delete(AktifRol.CerezAdi);

        await erisim.KaydetAsync(kullanici.Id, null, ErisimIslemleri.Giris, HttpContext.Connection.RemoteIpAddress?.ToString());

        // Açık yönlendirme (open redirect) saldırısına karşı sadece kendi sitemizdeki adreslere dönülür.
        if (!string.IsNullOrEmpty(m.ReturnUrl) && Url.IsLocalUrl(m.ReturnUrl)) return LocalRedirect(m.ReturnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Cikis()
    {
        await signInManager.SignOutAsync();
        Response.Cookies.Delete(AktifRol.CerezAdi);
        return RedirectToAction(nameof(Giris));
    }

    [HttpGet]
    public IActionResult ErisimEngellendi() => View();
}
