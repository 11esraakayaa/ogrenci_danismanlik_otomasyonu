using Danismanlik.Infrastructure.Kimlik;
using Danismanlik.Web.Kimlik;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Danismanlik.Web.Filtreler;

/// <summary>
/// CSRF (antiforgery) doğrulaması başarısız olduğunda boş bir "HTTP 400" sayfası yerine anlaşılır bir yönlendirme yapar.
///
/// Ne zaman olur? Form, sayfa açıldığında üretilen tek kullanımlık bir jeton (token) taşır. Jeton, o anki oturuma
/// bağlıdır. Örnek: giriş yaptıktan sonra tarayıcının "geri" tuşuyla eski giriş sayfasına dönüp başka bir hesaba
/// tıklamak. Eski sayfadaki jeton "giriş yapılmamış" kullanıcı için üretildiğinden reddedilir. Bu bir güvenlik
/// özelliğidir (kapatılmaz); biz sadece kullanıcıya ne olduğunu söyleyip doğru sayfaya götürüyoruz.
/// </summary>
public sealed class AntiforgeryHataFiltresi(SignInManager<Kullanici> girisYoneticisi, ITempDataDictionaryFactory tempDataFabrikasi)
    : IAsyncAlwaysRunResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is IAntiforgeryValidationFailedResult)
        {
            var http = context.HttpContext;
            var tempData = tempDataFabrikasi.GetTempData(http);

            if (http.Request.Path.StartsWithSegments("/Hesap/Giris", StringComparison.OrdinalIgnoreCase))
            {
                // Eski bir giriş sayfasından gelindi: varsa mevcut oturumu kapat, temiz bir giriş sayfası aç.
                if (http.User.Identity?.IsAuthenticated == true) await girisYoneticisi.SignOutAsync();
                http.Response.Cookies.Delete(AktifRol.CerezAdi);
                tempData["Bildirim"] = "Giriş sayfasının süresi dolmuştu. Önceki oturum kapatıldı; lütfen tekrar giriş yapın.";
                context.Result = new RedirectToActionResult("Giris", "Hesap", null);
            }
            else
            {
                tempData["Bildirim"] = "Sayfanın süresi dolduğu için işlem yapılamadı. Sayfa yenilendi, lütfen tekrar deneyin.";
                tempData["BildirimTuru"] = "warning";
                var geldigiSayfa = http.Request.Headers.Referer.ToString();
                context.Result = Uri.TryCreate(geldigiSayfa, UriKind.Absolute, out var adres) && adres.Host == http.Request.Host.Host
                    ? new RedirectResult(adres.PathAndQuery)
                    : new RedirectToActionResult("Index", "Home", null);
            }
        }

        await next();
    }
}
