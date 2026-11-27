using System.Globalization;
using Danismanlik.Infrastructure;
using Danismanlik.Web.Filtreler;
using Danismanlik.Web.Kimlik;
using Microsoft.AspNetCore.Authentication;
using Danismanlik.Infrastructure.Kimlik;
using Danismanlik.Infrastructure.Veri;
using Danismanlik.Infrastructure.Veri.Tohum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Servis kayıtları (Dependency Injection) ----
builder.Services.AddControllersWithViews(o =>
{
    // Tüm POST formlarında CSRF koruması: sahte bir siteden gönderilen form reddedilir.
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Jeton geçersizse boş 400 sayfası yerine açıklamalı yönlendirme (bkz. Filtreler/AntiforgeryHataFiltresi).
    o.Filters.Add<AntiforgeryHataFiltresi>();
});

builder.Services.AddAltyapi(builder.Configuration);

// Rol değiştirme: çoklu rolü olan kullanıcı her istekte sadece seçtiği aktif rolle tanınır.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IClaimsTransformation, AktifRolDonusumu>();

builder.Services
    .AddIdentity<Kullanici, Rol>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Lockout.MaxFailedAccessAttempts = 5; // 5 hatalı denemede hesap geçici olarak kilitlenir
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<DanismanlikDbContext>()
    .AddErrorDescriber<TurkceKimlikHatalari>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "Danismanlik.Oturum";
    o.LoginPath = "/Hesap/Giris";
    o.LogoutPath = "/Hesap/Cikis";
    o.AccessDeniedPath = "/Hesap/ErisimEngellendi";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

// Varsayılan kural: her sayfa giriş ister. Herkese açık sayfalar [AllowAnonymous] ile işaretlenir.
// Böylece yeni bir sayfa eklerken yetkiyi unutmak, sayfayı herkese açmak anlamına gelmez.
builder.Services.AddAuthorization(o =>
{
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

// ---- Veritabanı hazırlığı ----
// Geliştirme ortamında migration'lar otomatik uygulanır ve boşsa sahte veri yüklenir.
// Gerçek kurulumda (Production) bu iki ayar false olur; bilgi işlem migration'ı kendi uygular.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DanismanlikDbContext>();

    if (app.Configuration.GetValue<bool>("Veritabani:OtomatikMigration"))
        await db.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("SahteVeri:Yukle"))
        await scope.ServiceProvider.GetRequiredService<SahteVeriUretici>().UretAsync();
}

// ---- HTTP istek hattı (middleware) ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Hata");
    app.UseHsts();
}

// Tarih ve sayılar Türkçe biçimde gösterilir (21.10.2026, 1.250).
var turkce = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkce),
    SupportedCultures = new List<CultureInfo> { turkce },
    SupportedUICultures = new List<CultureInfo> { turkce }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
