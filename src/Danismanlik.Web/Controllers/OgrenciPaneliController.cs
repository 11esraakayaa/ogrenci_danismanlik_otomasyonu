using Danismanlik.Application.Akademik;
using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Application.OgrenciPaneli;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Domain.Sabitler;
using Danismanlik.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Danismanlik.Web.Controllers;

/// <summary>Öğrencinin kendi paneli: profil, KVKK onayı, bilgi formu, fotoğraf.</summary>
[Authorize(Roles = Roller.Ogrenci)]
public class OgrenciPaneliController(
    IKullaniciBaglamiSaglayici baglam,
    IOgrenciPaneliServisi panel,
    IHesapServisi hesaplar,
    IAkademikDurumServisi akademik,
    IWebHostEnvironment env) : TemelController(baglam)
{
    private static readonly string[] IzinliUzantilar = [".jpg", ".jpeg", ".png"];
    private const long EnBuyukFotograf = 2 * 1024 * 1024; // 2 MB

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k?.OgrenciId is not int id) return Forbid();

        var profil = await panel.ProfilGetirAsync(id, ct);
        if (profil is null) return NotFound();

        return View(new OgrenciProfilSayfasi
        {
            Profil = profil,
            Form = await panel.FormGetirAsync(id, ct),
            Hesap = await hesaplar.GetirAsync(k, ct),
            Akademik = await akademik.KendiDurumumAsync(k, ct)
        });
    }

    /// <summary>Öğrencinin kendi transkripti ve ders planı kontrolü.</summary>
    public async Task<IActionResult> AkademikDurum(CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k?.OgrenciId is null) return Forbid();

        var durum = await akademik.KendiDurumumAsync(k, ct);
        return durum is null ? NotFound() : View(durum);
    }

    [HttpGet]
    public IActionResult Kvkk() => View();

    [HttpPost]
    [ActionName("Kvkk")]
    public async Task<IActionResult> KvkkOnayla(bool onayliyorum, CancellationToken ct)
    {
        var id = await OgrenciIdAsync();
        if (id is null) return Forbid();

        if (!onayliyorum)
        {
            ModelState.AddModelError(string.Empty, "Devam etmek için aydınlatma metnini onaylamanız gerekir.");
            return View();
        }

        await panel.KvkkOnaylaAsync(id.Value, IpAdresi, ct);
        return RedirectToAction(nameof(Form));
    }

    [HttpGet]
    public async Task<IActionResult> Form(CancellationToken ct)
    {
        var id = await OgrenciIdAsync();
        if (id is null) return Forbid();

        // KVKK onayı olmadan kişisel veri toplanmaz.
        if (!await panel.KvkkOnayliMiAsync(id.Value, ct)) return RedirectToAction(nameof(Kvkk));

        var form = await panel.FormGetirAsync(id.Value, ct) ?? new BilgiFormuDto();
        return View(form);
    }

    [HttpPost]
    public async Task<IActionResult> Form(BilgiFormuDto form, CancellationToken ct)
    {
        var id = await OgrenciIdAsync();
        if (id is null) return Forbid();
        if (!await panel.KvkkOnayliMiAsync(id.Value, ct)) return RedirectToAction(nameof(Kvkk));

        if (!ModelState.IsValid) return View(form);

        await panel.FormKaydetAsync(id.Value, form, ct);
        Bildir("Bilgi formunuz kaydedildi. Danışmanınız güncel bilgilerinizi görebilir.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [RequestSizeLimit(EnBuyukFotograf + 64 * 1024)]
    public async Task<IActionResult> FotografYukle(IFormFile? fotograf, CancellationToken ct)
    {
        var id = await OgrenciIdAsync();
        if (id is null) return Forbid();

        var uzanti = Path.GetExtension(fotograf?.FileName ?? "").ToLowerInvariant();
        if (fotograf is null || fotograf.Length == 0)
        {
            Bildir("Lütfen bir fotoğraf seçin.", basarili: false);
        }
        else if (fotograf.Length > EnBuyukFotograf || !IzinliUzantilar.Contains(uzanti) || !fotograf.ContentType.StartsWith("image/"))
        {
            Bildir("Fotoğraf JPG veya PNG olmalı ve 2 MB'ı geçmemeli.", basarili: false);
        }
        else
        {
            // Fotoğraflar wwwroot DIŞINDA saklanır: adresini bilen herkes açamaz,
            // sadece yetkili kullanıcılar FotografController üzerinden görebilir (KVKK).
            var klasor = FotografController.Klasor(env);
            Directory.CreateDirectory(klasor);

            // Dosya adı kullanıcının verdiği addan değil, öğrenci Id'sinden üretilir (dizin aşma saldırısına karşı).
            var dosyaAdi = $"{id.Value}{uzanti}";
            foreach (var eski in Directory.GetFiles(klasor, $"{id.Value}.*")) System.IO.File.Delete(eski);

            await using (var akis = System.IO.File.Create(Path.Combine(klasor, dosyaAdi)))
                await fotograf.CopyToAsync(akis, ct);

            if (await panel.FotografAdiKaydetAsync(id.Value, dosyaAdi, ct))
                Bildir("Fotoğrafınız güncellendi.");
            else
                Bildir("Fotoğraf yüklemeden önce bilgi formunu doldurun.", basarili: false);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<int?> OgrenciIdAsync() => (await BaglamAsync())?.OgrenciId;
}

/// <summary>Öğrenci fotoğraflarını yetki kontrolüyle sunar.</summary>
public class FotografController(
    IKullaniciBaglamiSaglayici baglam,
    IOgrenciPaneliServisi panel,
    IOgrenciServisi ogrenciler,
    IWebHostEnvironment env) : TemelController(baglam)
{
    public static string Klasor(IWebHostEnvironment env) => Path.Combine(env.ContentRootPath, "App_Data", "fotograflar");

    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Getir(int id, CancellationToken ct)
    {
        var k = await BaglamAsync();
        if (k is null) return Challenge();

        var yetkili = k.OgrenciId == id || await ogrenciler.ErisebilirMiAsync(k, id, ct);
        if (!yetkili) return NotFound();

        var ad = await panel.FotografAdiGetirAsync(id, ct);
        if (ad is null) return NotFound();

        var yol = Path.Combine(Klasor(env), Path.GetFileName(ad));
        if (!System.IO.File.Exists(yol)) return NotFound();

        var tur = Path.GetExtension(yol).Equals(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
        return PhysicalFile(yol, tur);
    }
}
