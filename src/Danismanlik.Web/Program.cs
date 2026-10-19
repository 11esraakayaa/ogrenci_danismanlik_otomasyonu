using Danismanlik.Infrastructure;
using Danismanlik.Infrastructure.Kimlik;
using Danismanlik.Infrastructure.Veri;
using Danismanlik.Infrastructure.Veri.Tohum;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Servis kayıtları (Dependency Injection) ----
builder.Services.AddControllersWithViews();
builder.Services.AddAltyapi(builder.Configuration);

builder.Services
    .AddIdentity<Kullanici, Rol>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Lockout.MaxFailedAccessAttempts = 5; // 5 hatalı denemede hesap geçici olarak kilitlenir
    })
    .AddEntityFrameworkStores<DanismanlikDbContext>()
    .AddDefaultTokenProviders();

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

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
