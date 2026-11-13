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
2. **SQL Server 2022 Express** (ücretsiz): kurulumda *Basic* seçeneği yeterli. Express kurduysan bağlantı metninde `localhost` yerine `localhost\SQLEXPRESS` yaz.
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

## Demo kullanıcılar ve ekranlar

Tüm demo kullanıcıların şifresi: `Demo123!` (giriş sayfasında da listelenir, sadece geliştirme ortamında).

| Kullanıcı adı | Rol | Açılan ekranlar |
| --- | --- | --- |
| `260010001` | Öğrenci (1. sınıf) | Profilim, KVKK onayı, 4 adımlı bilgi formu |
| `230010009` | Öğrenci (4. sınıf) | Akademik Durumum: eksik / kalan / unutulan dersler ve uyarılar |
| `100017` | Danışman (230010009'un danışmanı) | Öğrencilerim, öğrenci detayı (Akademik durum sekmesi dahil) |
| `100001` | Bilgisayar Müh. bölüm başkanı + danışman | Rol değiştirme, bölüm özeti, danışman yükü, Excel'e aktarma |
| `100002` | Teknoloji Fakültesi dekanı + danışman | Rol değiştirme, fakülte çapında özet |
| `admin` | Sistem yöneticisi (bilgi işlem) | Sistem özeti, kullanıcılar, KVKK erişim kayıtları, OBİS senkronizasyonu |

Bilgisayar Mühendisliği öğretim üyelerinin ad ve unvanları bölümün herkese açık sayfasından alınmıştır;
öğrenciler, notlar, adresler ve telefonlar uydurmadır. Ders planı: `Infrastructure/Veri/Tohum/SelcukBmMufredati.cs`.

### Demo veritabanını sıfırlama

```bash
dotnet ef database drop -f --project src/Danismanlik.Infrastructure --startup-project src/Danismanlik.Web
dotnet run --project src/Danismanlik.Web
```

Proje raporu ve Bilgi İşlem API talebi: `docs/Ogrenci_Danismanlik_Proje_Raporu.docx`.

Yetki kuralları tek yerde toplanmıştır: `Infrastructure/Servisler/OgrenciErisimi.cs`.

## Bilgi işleme devir notları

- Bağlantı metni ve OBİS API anahtarı koda yazılmaz; `appsettings.Production.json` veya ortam değişkenleriyle verilir
  (örn. `ConnectionStrings__DanismanlikDb`, `Obis__ApiKey`).
- Gerçek kurulumda `SahteVeri:Yukle` ve `Veritabani:OtomatikMigration` **false** kalır.
  Şema `dotnet ef database update` veya `dotnet ef migrations script` ile üretilen SQL betiğiyle kurulur.
- OBİS bağlantısı yalnızca `IObisServisi` arayüzünün uygulamasında (Infrastructure) bulunur.
