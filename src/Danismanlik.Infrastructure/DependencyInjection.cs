using Danismanlik.Application.Raporlar;
using Danismanlik.Infrastructure.Raporlar;
using Danismanlik.Infrastructure.Veri;
using Danismanlik.Infrastructure.Veri.Tohum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Danismanlik.Infrastructure;

/// <summary>
/// Infrastructure katmanının servislerini tek bir çağrıyla kaydeder: builder.Services.AddAltyapi(...).
/// Web projesi hangi sınıfların kullanıldığını bilmek zorunda kalmaz.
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

        services.AddScoped<IVeritabaniOzetiServisi, VeritabaniOzetiServisi>();
        services.AddScoped<SahteVeriUretici>();

        return services;
    }
}
