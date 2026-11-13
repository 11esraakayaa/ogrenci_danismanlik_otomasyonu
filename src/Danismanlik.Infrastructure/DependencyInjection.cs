using Danismanlik.Application.Akademik;
using Danismanlik.Application.Hesap;
using Danismanlik.Application.Kimlik;
using Danismanlik.Application.OgrenciPaneli;
using Danismanlik.Application.Ogrenciler;
using Danismanlik.Application.Raporlar;
using Danismanlik.Application.Yonetim;
using Danismanlik.Infrastructure.Kimlik;
using Danismanlik.Infrastructure.Raporlar;
using Danismanlik.Infrastructure.Servisler;
using Danismanlik.Infrastructure.Veri;
using Danismanlik.Infrastructure.Veri.Tohum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Danismanlik.Infrastructure;

/// <summary>
/// Infrastructure katmanının servislerini tek bir çağrıyla kaydeder: builder.Services.AddAltyapi(...).
/// Web projesi arayüzleri (IOgrenciServisi...) kullanır; hangi sınıfın arkada çalıştığını bilmez.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddAltyapi(this IServiceCollection services, IConfiguration config)
    {
        // Bağlantı metni koda yazılmaz; appsettings veya ortam değişkeninden okunur.
        var baglanti = config.GetConnectionString("DanismanlikDb")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DanismanlikDb ayarı bulunamadı. appsettings.Development.json dosyasını kontrol edin.");

        services.AddDbContext<DanismanlikDbContext>(o => o.UseSqlServer(baglanti));

        // Scoped: her HTTP isteği için bir örnek oluşturulur (DbContext ile aynı ömür).
        services.AddScoped<IKullaniciBaglamiSaglayici, KullaniciBaglamiSaglayici>();
        services.AddScoped<IErisimKaydiServisi, ErisimKaydiServisi>();
        services.AddScoped<IOgrenciServisi, OgrenciServisi>();
        services.AddScoped<INotServisi, NotServisi>();
        services.AddScoped<IOgrenciPaneliServisi, OgrenciPaneliServisi>();
        services.AddScoped<IRaporServisi, RaporServisi>();
        services.AddScoped<IYonetimServisi, YonetimServisi>();
        services.AddScoped<IHesapServisi, HesapServisi>();
        services.AddScoped<IVeritabaniOzetiServisi, VeritabaniOzetiServisi>();
        services.AddScoped<IAkademikDurumServisi, AkademikDurumServisi>();
        services.AddScoped<SahteVeriUretici>();

        return services;
    }
}
