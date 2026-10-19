# Öğrenci Danışmanlık Otomasyonu

Selçuk Üniversitesi danışman öğretim elemanlarının öğrencilerini tanıyabilmesi için geliştirilen web uygulaması.
OBİS'in yerine geçmez, yanında çalışır: OBİS'teki akademik veriyi (öğrenci, danışman ataması) **okur**,
OBİS'te olmayan bilgileri (iletişim, maddi durum, ek iş, danışman notları) **kendisi tutar**.

Teknolojiler: ASP.NET Core 8 MVC · Entity Framework Core 8 · Microsoft SQL Server · ASP.NET Core Identity · Bogus (sahte veri)

## Klasör yapısı

```text
src/
  Danismanlik.Domain/          Varlıklar (Ogrenci, DanismanNotu...) ve sabitler. Hiçbir pakete bağımlı değil.
  Danismanlik.Application/     İş kuralları ve sözleşmeler (IObisServisi, IVeritabaniOzetiServisi).
  Danismanlik.Infrastructure/  EF Core DbContext, tablo yapılandırmaları, migration'lar, sahte veri, Identity.
  Danismanlik.Web/             MVC sayfaları, ayarlar, uygulamanın başlangıcı (Program.cs).
```

Bağımlılık yönü: `Web → Infrastructure → Application → Domain`. İçteki katman dıştakini tanımaz.

## Kurulum (Windows)

1. **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0 → kurduktan sonra `dotnet --version` 8.x göstermeli.
2. **SQL Server 2022 Express** (ücretsiz): kurulumda *Basic* seçeneği yeterli. Örnek adı `SQLEXPRESS` olur.
3. **SQL Server Management Studio (SSMS)**: tabloları ve veriyi görsel olarak incelemek için.
4. **VS Code** + **C# Dev Kit** eklentisi (veya Rider).
5. **Git**.

## Çalıştırma

```bash
# 1) Proje araçlarını yükle (dotnet-ef)
dotnet tool restore

# 2) Paketleri indir ve derle
dotnet build

# 3) İlk migration'ı oluştur (C# sınıflarından veritabanı şemasını üretir)
dotnet ef migrations add IlkSema --project src/Danismanlik.Infrastructure --startup-project src/Danismanlik.Web --output-dir Veri/Migrations

# 4) Uygulamayı çalıştır
dotnet run --project src/Danismanlik.Web
```

Geliştirme ortamında uygulama açılırken migration'ları otomatik uygular ve veritabanı boşsa sahte veriyi yükler
(`appsettings.Development.json` → `Veritabani:OtomatikMigration`, `SahteVeri:Yukle`).
Tarayıcıda http://localhost:5080 açılınca veritabanı özeti görünür.

SQL Server örneğinin adı farklıysa `src/Danismanlik.Web/appsettings.Development.json` içindeki bağlantı metnini değiştir.
Docker kullanıyorsan `docker compose up -d` ile veritabanını başlatıp bağlantı metnini
`Server=localhost,1433;Database=DanismanlikDb;User Id=sa;Password=Gelistirme_Sifresi_123;TrustServerCertificate=True` yapabilirsin.

## Demo kullanıcılar

Tüm demo kullanıcıların şifresi: `Demo123!`

| Kullanıcı adı | Rol |
| --- | --- |
| `admin` | Sistem yöneticisi (bilgi işlem) |
| `100001` | Bilgisayar Müh. bölüm başkanı + danışman |
| `100002` | Mühendislik Fakültesi yöneticisi + danışman |
| `100003` – `100030` | Danışman |
| Öğrenci numarası (örn. `260010001`) | Öğrenci |

## Bilgi işleme devir notları

- Bağlantı metni ve OBİS API anahtarı koda yazılmaz; `appsettings.Production.json` veya ortam değişkenleriyle verilir
  (örn. `ConnectionStrings__DanismanlikDb`, `Obis__ApiKey`).
- Gerçek kurulumda `SahteVeri:Yukle` ve `Veritabani:OtomatikMigration` **false** kalır.
  Şema `dotnet ef database update` veya `dotnet ef migrations script` ile üretilen SQL betiğiyle kurulur.
- OBİS bağlantısı yalnızca `IObisServisi` arayüzünün uygulamasında (Infrastructure) bulunur.
