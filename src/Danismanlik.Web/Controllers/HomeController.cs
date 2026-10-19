using Danismanlik.Application.Raporlar;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>
/// Şimdilik tek sayfa: veritabanı özeti (ara sunum için).
/// Controller veritabanını doğrudan tanımaz; Application katmanındaki arayüzü kullanır.
/// </summary>
public class HomeController(IVeritabaniOzetiServisi ozetServisi) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var ozet = await ozetServisi.GetirAsync(ct);
        return View(ozet);
    }

    public IActionResult Hata() => View();
}
