using Danismanlik.Application.Kimlik;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Tüm controller'ların ortak yardımcıları: oturumdaki kullanıcı, IP adresi, bildirim mesajı.</summary>
public abstract class TemelController(IKullaniciBaglamiSaglayici baglamSaglayici) : Controller
{
    protected Task<KullaniciBaglami?> BaglamAsync() => baglamSaglayici.GetirAsync(User, HttpContext.RequestAborted);

    protected string? IpAdresi => HttpContext.Connection.RemoteIpAddress?.ToString();

    /// <summary>Bir sonraki sayfada yeşil/kırmızı bildirim olarak gösterilir (TempData).</summary>
    protected void Bildir(string mesaj, bool basarili = true)
    {
        TempData["Bildirim"] = mesaj;
        TempData["BildirimTuru"] = basarili ? "success" : "danger";
    }
}
