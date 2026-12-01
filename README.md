# MYAcademy Identity Email Project

ASP.NET Core ile geliştirilmiş, kullanıcı kimlik doğrulama ve e-posta tabanlı mesajlaşma özellikleri içeren bir web uygulamasıdır.

## Özellikler

- Kullanıcı kaydı ve giriş işlemleri
- ASP.NET Core Identity ile kullanıcı yönetimi
- E-posta doğrulama
- Şifre sıfırlama ve doğrulama kodu işlemleri
- Profil ve hesap ayarları
- Gelen kutusu, gönderilenler, taslaklar, yıldızlı mesajlar ve çöp kutusu
- Mesaj oluşturma, görüntüleme ve silme
- Kategori yönetimi
- SQL Server ve Entity Framework Core kullanımı
- SMTP üzerinden e-posta gönderimi

## Kullanılan Teknolojiler

- .NET 10
- ASP.NET Core MVC ve Razor View'lar
- ASP.NET Core Identity
- Entity Framework Core 10
- SQL Server / LocalDB
- MailKit
- Bootstrap
- jQuery Validation

## Gereksinimler

- .NET 10 SDK
- Visual Studio 2026 veya güncel bir .NET IDE'si
- SQL Server LocalDB veya SQL Server
- SMTP destekleyen bir e-posta hesabı
- Migration komutları için `dotnet-ef` aracı

`dotnet-ef` yüklü değilse aşağıdaki komutu çalıştırın:

```bash
dotnet tool install --global dotnet-ef
```

## Projeyi Çalıştırma

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/sefasubasi/MYAcademy_IdentityEmailProject.git
   cd MYAcademy_IdentityEmailProject
   ```

2. Proje bağımlılıklarını geri yükleyin:

   ```bash
   dotnet restore MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
   ```

3. Veritabanını oluşturun veya migration'ları uygulayın:

   ```bash
   dotnet ef database update --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
   ```

4. Uygulamayı başlatın:

   ```bash
   dotnet run --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
   ```

Uygulama çalıştıktan sonra terminalde gösterilen HTTPS adresini tarayıcıda açın. Visual Studio kullanıyorsanız projeyi `https` profiliyle başlatabilirsiniz.

## Yapılandırma

Veritabanı bağlantısı `Context/EmailContext.cs` içinde yapılandırılmıştır. Varsayılan bağlantı LocalDB üzerinde `IdentityEmailDb` veritabanını kullanır.

E-posta ayarlarını güvenli biçimde User Secrets veya ortam değişkenleriyle tanımlayın. Parola gibi hassas bilgileri `appsettings.json` dosyasına veya kaynak koduna eklemeyin.

User Secrets başlatmak için:

```bash
dotnet user-secrets init --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Port" "587" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@example.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Password" "your-app-password" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:SenderName" "Mailora Yönetim Paneli" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Gmail kullanıyorsanız SMTP kimlik doğrulaması için normal hesap parolası yerine uygulama parolası kullanın.

## Migration İşlemleri

Yeni bir migration oluşturmak için:

```bash
dotnet ef migrations add MigrationAdi --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Migration'ları veritabanına uygulamak için:

```bash
dotnet ef database update --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Son migration henüz veritabanına uygulanmadıysa kaldırmak için:

```bash
dotnet ef migrations remove --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Geliştirme ortamında veritabanını sıfırlamak için:

```bash
dotnet ef database drop --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

`database drop` komutu verileri kalıcı olarak siler ve üretim veritabanında kullanılmamalıdır.

## Yayınlama

Release yayın paketi oluşturmak için:

```bash
dotnet publish MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj -c Release -o ./publish
```

Üretime almadan önce SMTP ve veritabanı ayarlarının güvenli biçimde tanımlandığını, migration'ların doğru veritabanına uygulandığını ve HTTPS yapılandırmasının tamamlandığını kontrol edin.

## Güvenlik Notu

Kaynak kodunu herkese açık bir depoya göndermeden önce SMTP parolası, uygulama parolası, bağlantı dizesi ve diğer gizli bilgilerin koddan kaldırıldığından emin olun. Daha önce paylaşılmış bir parola varsa ilgili hesabın parolasını veya uygulama parolasını yenileyin.

- Gizli bilgileri `appsettings.json` dosyasına veya kaynak koduna yazmayın.
- Kullanıcı tarafından yüklenen dosyaların türünü ve boyutunu doğrulayın.
- Üretim ortamında HTTPS kullanın.
- Üretim hata sayfalarında ayrıntılı exception bilgisi göstermeyin.
- Kullanıcı verilerini ve veritabanı yedeklerini erişim yetkileriyle koruyun.

## Proje Yapısı

```text
MYAcademy_IdentityEmailProject/
├── Context/              # Entity Framework DbContext sınıfı
├── Controllers/          # HTTP istekleri ve uygulama akışları
├── Entities/             # Identity ve uygulama entity sınıfları
├── Migrations/           # EF Core migration dosyaları
├── Models/               # Form ve ekran ViewModel sınıfları
├── ViewComponents/       # Tekrar kullanılabilir ViewComponent sınıfları
├── Views/                # Razor View dosyaları
├── wwwroot/              # CSS, JavaScript ve statik dosyalar
├── Program.cs            # Servis ve HTTP pipeline yapılandırması
└── appsettings.json      # Genel uygulama ayarları
```

Başlıca controller'lar:

- `AccountController`: profil ve hesap ayarları
- `HomeController`: ana sayfa ve genel sayfalar
- `LoginController`: giriş, e-posta doğrulama ve şifre işlemleri
- `RegisterController`: kullanıcı kaydı ve kayıt sonrası e-posta gönderimi
- `MessageController`: mesaj oluşturma, listeleme ve yönetme
- `ErrorPagesController`: yetki ve hata sayfaları

## Uygulama Akışları

1. Kullanıcı kayıt formunu doldurur ve hesabını oluşturur.
2. Uygulama SMTP üzerinden doğrulama kodu gönderir.
3. E-posta doğrulandıktan sonra kullanıcı sisteme giriş yapar.
4. Kullanıcı mesaj oluşturabilir, taslak kaydedebilir veya gelen mesajlarını yönetebilir.
5. Profil, şifre ve bildirim tercihleri hesap ekranlarından düzenlenebilir.
6. Şifre unutulduğunda e-posta üzerinden gönderilen kodla yeni şifre belirlenebilir.

## Yapılandırma Ayrıntıları

### Veritabanı

Veritabanı bağlantısı `Context/EmailContext.cs` içinde yapılandırılmıştır. Varsayılan yapılandırma LocalDB üzerinde `IdentityEmailDb` veritabanını kullanır. Farklı bir SQL Server kullanacaksanız bağlantı bilgisini ortamınıza uygun şekilde güncelleyin.

### E-posta ayarları

| Anahtar | Açıklama | Örnek |
| --- | --- | --- |
| `EmailSettings:Host` | SMTP sunucusu | `smtp.gmail.com` |
| `EmailSettings:Port` | SMTP portu | `587` |
| `EmailSettings:SenderName` | Gönderen adı | `Mailora Yönetim Paneli` |
| `EmailSettings:SenderEmail` | Gönderen e-posta adresi | `your-email@example.com` |
| `EmailSettings:Password` | SMTP veya uygulama parolası | Gizli tutulmalıdır |

Yerel geliştirme için User Secrets kullanılması önerilir:

```bash
dotnet user-secrets init --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Port" "587" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@example.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
dotnet user-secrets set "EmailSettings:Password" "your-app-password" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Gmail kullanıyorsanız normal hesap parolası yerine uygulama parolası kullanın.

## Lisans

Bu proje eğitim ve geliştirme amacıyla hazırlanmıştır.
