# InsureYouAI

Yapay zeka destekli bir sigorta şirketi web sitesi ve yönetim paneli. ASP.NET Core MVC (.NET 9), Entity Framework Core ve ASP.NET Identity ile geliştirildi.

## Özellikler

**Ziyaretçi sitesi**
- Slider, hizmetler, fiyat planları, referanslar, galeri ve tanıtım videosu bölümleri
- Blog: kategoriler, son yazılar ve yorumlar
- Yorum moderasyonu: yorumlar Google Translate ile İngilizceye çevrilir, Perspective API ile toksiklik skoru ölçülür ve uygunsuz yorumlar yayınlanmaz

**Yönetim paneli** (giriş gerektirir)
- Bütün site içerikleri için CRUD işlemleri
- **AI Makale Üretici:** verilen özet ve anahtar kelimelerden sigortacılık makalesi yazar (OpenAI GPT-4o)
- **AI Referans Üretici:** örnek müşteri yorumları oluşturur
- **AI Görsel Üretici:** metinden görsel üretir (OpenAI Images)
- **AI Kullanıcı Analizi:** bir yazarın makalelerini ya da bir kullanıcının yorumlarını analiz edip rapor çıkarır

## Teknolojiler

- ASP.NET Core MVC 9, View Components
- Entity Framework Core 9 + SQL Server
- ASP.NET Core Identity
- OpenAI API, Google Perspective API, Google Cloud Translation API

## Kurulum

### 1. Gereksinimler
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express veya LocalDB)

### 2. Veritabanı
Bağlantı cümlesi `appsettings.Development.json` dosyasında yer alır. Varsayılan değer `localhost\SQLEXPRESS` şeklindedir, gerekirse kendi sunucuna göre değiştir. Ardından:

```bash
dotnet tool install --global dotnet-ef   # yüklü değilse
dotnet ef database update
```

### 3. API anahtarları
Anahtarlar repoda **tutulmaz**. Yerelde [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) ile tanımla:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "sk-..."
dotnet user-secrets set "GoogleCloud:ApiKey" "AIza..."
```

Sunucuda ortam değişkeni kullanabilirsin: `OpenAI__ApiKey`, `GoogleCloud__ApiKey`.

Anahtarlar tanımlı olmasa da site çalışır. Bu durumda AI sayfaları "API anahtarı tanımlı değil" mesajı gösterir, yorum moderasyonu da atlanır.

### 4. Admin kullanıcısı
Yönetim paneline yalnızca **Admin** rolündeki kullanıcılar girebilir. İlk admini user-secrets ile tanımla:

```bash
dotnet user-secrets set "AdminUser:UserName" "admin"
dotnet user-secrets set "AdminUser:Email" "admin@example.com"
dotnet user-secrets set "AdminUser:Password" "GucluBirSifre123!"
```

Uygulama açılırken Admin rolü ve bu kullanıcı otomatik oluşturulur. Kullanıcı zaten varsa yalnızca Admin rolüne eklenir. `/Register/CreateUser` sayfasından kayıt olanlar normal kullanıcıdır ve sadece blog yazılarına yorum yapabilir.

### 5. Çalıştırma
```bash
dotnet run
```
Site `https://localhost:7088` adresinde açılır. Yönetim paneline `/Login/Index` sayfasından admin hesabıyla giriş yap.

## Proje yapısı

```
Controllers/      MVC controller'ları (site + yönetim paneli)
Services/         OpenAIService, CommentModerationService, AdminSeeder
Entities/         Veritabanı modelleri
Context/          EF Core DbContext
ViewComponents/   Sayfa bölümleri (header, footer, slider...)
Views/            Razor görünümleri
Migrations/       EF Core migration'ları
```

## Üçüncü taraf bileşenler

- Yönetim paneli arayüzü **Snacked Admin** temasını (codervent) kullanır.
- Ziyaretçi sitesi hazır bir sigorta HTML şablonu üzerine kurulmuştur.
- İkonlar: [Font Awesome Free](https://fontawesome.com) (CDN üzerinden), [Bootstrap Icons](https://icons.getbootstrap.com).

Tema ve şablon dosyaları (`wwwroot/snacked`, `wwwroot/insureyou`) ilgili sahiplerinin lisanslarına tabidir. Bu repodaki lisans yalnızca uygulama kodunu kapsar.
