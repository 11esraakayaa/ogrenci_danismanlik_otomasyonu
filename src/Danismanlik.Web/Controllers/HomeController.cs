using Danismanlik.Domain.Sabitler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Giriş sonrası kullanıcıyı rolüne uygun ana sayfaya yönlendirir.</summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole(Roller.Ogrenci)) return RedirectToAction("Index", "OgrenciPaneli");
        if (User.IsInRole(Roller.BolumBaskani) || User.IsInRole(Roller.FakulteYoneticisi)) return RedirectToAction("Index", "Rapor");
        if (User.IsInRole(Roller.Danisman)) return RedirectToAction("Index", "Ogrenciler");
        if (User.IsInRole(Roller.SistemYoneticisi)) return RedirectToAction("Index", "Yonetim");
        return RedirectToAction("ErisimEngellendi", "Hesap");
    }

    [AllowAnonymous]
    public IActionResult Hata() => View();
}
