# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci numarası:** [B231210554]  
**Adı soyadı:** [Muhammet Hatib]  
**Ders grubu:** [1.A]  
**GitHub:** https://github.com/Mohamad-KH10/Veteriner-Klinigi-

Web Programlama — 2026–2027 Güz

## 1. Proje tanıtımı

Bu proje, ASP.NET Core MVC ile geliştirilen bir veteriner kliniği randevu ve hasta takip sistemidir. Tek bir kliniğin hizmetlerini, hekimlerini, evcil hayvanlarını, aşı kayıtlarını ve randevularını yönetir. REST API, MCP sunucusu ve üye panelindeki yapay zekâ asistanı aynı klinik iş kurallarından yararlanır. Misafir kullanıcı hizmetleri ve hekimleri görebilir; kayıt olan üyeler kendi hayvanlarını ve randevularını yönetir. Hekimler kendilerine atanan randevulara karar verir ve tamamlanan muayenelere not ekler. Yönetici klinik, hizmet, hekim ve randevu yönetimini ve raporları görür.

| Rol | Yetkiler |
|---|---|
| Admin | Klinik ve çalışma saatleri; hizmet ve hekim CRUD; randevu CRUD ve durum yönetimi; kullanıcı/rol listesi; hizmet bazlı rapor |
| Veteriner | Kendi randevuları, onay/red, tamamlanma, haftalık müsaitlik, muayene notları |
| Üye | Kendi hayvanları ve aşı kayıtları CRUD; kendi randevularını oluşturma, görüntüleme, koşullara uygun düzenleme ve iptal; MCP erişimi ve AI asistanı. Kalıcı randevu silme yalnızca Admin yetkisindedir |
| Misafir | Genel sayfalar, kayıt ve giriş; Identity rolü değildir |

**Teknolojiler:** .NET 10, ASP.NET Core MVC, C#, PostgreSQL, Entity Framework Core Code First ve Migration, LINQ, ASP.NET Core Identity, ModelContextProtocol.AspNetCore, Razor, Bootstrap 5, HTML5, CSS3, JavaScript, jQuery Validation ve Groq API (`openai/gpt-oss-20b`).

## 2. Mimari

```mermaid
flowchart TD
  Browser[Tarayıcı / Razor Views] --> MVC[MVC Controllers]
  Browser --> API[REST API]
  Browser --> AI[AiController / üye asistanı]
  AI --> Groq[Groq Chat Completions API]
  AI --> MCPTools[ClinicMcpTools / yerel metotlar]
  AI --> Service[ClinicService]
  MCPTools --> Service
  Client[MCP Inspector / MCP istemcisi] --> MCP[MCP /mcp]
  MVC --> Identity[ASP.NET Core Identity]
  API --> Identity
  MCP --> Identity
  MVC --> Service
  API --> Service
  MCP --> MCPTools
  Service --> EF[AppDbContext / EF Core]
  MVC --> EF
  Identity --> EF
  EF --> DB[(PostgreSQL)]
```

`ClinicService` randevu oluşturma, çakışma, durum geçişleri, çalışma saatleri, uygun saatler ve aşı sorgularını merkezileştirir. Basit CRUD işlemleri MVC controller'larında EF Core ile yürütülür. Formlar için ViewModel ve DataAnnotations, API için DTO kullanılır. MVC form POST isteklerinde anti-forgery doğrulaması, API yazma işlemlerinde ise üye bearer belirteci ve güncel hesap kontrolü kullanılır. Kullanıcı kimliği formdan değil, oturumdaki Identity claim'inden alınır.

### Proje klasörleri

| Klasör / dosya | Sorumluluk |
|---|---|
| `Controllers/` | MVC, REST API ve AI isteklerini yönetir. |
| `Models/` | Klinik, hekim, hayvan, hizmet, aşı ve randevu varlıkları. |
| `ViewModels/` | Form doğrulama modelleri ve DTO'lar. |
| `Data/` | `AppDbContext` ve Identity rol/hesap başlangıç ayarları. |
| `Migrations/` | PostgreSQL veritabanı şemasının sürümleri. |
| `Services/` | Ortak iş kuralları ve Groq API bağlantısı. |
| `Mcp/` | MCP araçlarının tanımları. |
| `Views/`, `wwwroot/` | Razor görünümleri, CSS, JavaScript ve görseller. |

## 3. Veritabanı modeli (ER diyagramı)

![Veteriner Kliniği ER Diyagramı](docs/images/er-diagram.png)

<details>
<summary>ER diyagramının Mermaid kaynak kodu</summary>

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : atanir
    AspNetRoles ||--o{ AspNetUserRoles : rol
    AspNetUsers ||--o{ Hayvanlar : sahip
    AspNetUsers ||--o| Hekimler : hesap
    Hekimler ||--o{ HekimSaatleri : musaitlik
    Hekimler ||--o{ HekimHizmet : sunar
    Hizmetler ||--o{ HekimHizmet : sunulur
    Hayvanlar ||--o{ AsiKayitlari : asi
    Hayvanlar ||--o{ Randevular : hasta
    Hekimler ||--o{ Randevular : hekim
    Hizmetler ||--o{ Randevular : hizmet
    Klinikler {
      int Id PK
      string Ad
      string Adres
      string Telefon
      string Eposta
    }
    KlinikSaatleri {
      int Id PK
      int Gun UK
      time Baslangic
      time Bitis
      bool AcikMi
    }
    AspNetUsers {
      string Id PK
      string UserName
      string Email
      string PasswordHash
    }
    AspNetRoles {
      string Id PK
      string Name
    }
    AspNetUserRoles {
      string UserId PK,FK
      string RoleId PK,FK
    }
    Hayvanlar {
      int Id PK
      string SahipId FK
      string Name
      string Species
      string Breed
      date BirthDate
      double Weight
    }
    Hekimler {
      int Id PK
      string UserId FK,UK
      string AdSoyad
      string Uzmanlik
      bool AktifMi
    }
    Hizmetler {
      int Id PK
      string HizmetAdi
      int Sure
      decimal Ucret
      string Aciklama
      bool AktifMi
    }
    HekimHizmet {
      int HekimId PK,FK
      int HizmetId PK,FK
    }
    HekimSaatleri {
      int Id PK
      int HekimId FK
      int Gun
      time Baslangic
      time Bitis
      bool AcikMi
    }
    AsiKayitlari {
      int Id PK
      int HayvanId FK
      string AsiAdi
      date YapildigiTarih
      date SonrakiDoz
    }
    Randevular {
      int Id PK
      int HayvanId FK
      int HekimId FK
      int HizmetId FK
      datetime Baslangic
      datetime Bitis
      int Sure
      decimal Ucret
      int Durum
      string MuayeneNotu
    }
```

</details>

Diyagram uygulamanın tüm iş alanı tablolarını ve temel Identity kullanıcı/rol ilişkilerini gösterir. Identity tarafından yönetilen diğer yardımcı tablolar (AspNetUserClaims, AspNetRoleClaims, AspNetUserLogins, AspNetUserTokens) ve EF migration geçmişi sadeleştirme amacıyla gösterilmemiştir. PK birincil anahtar, FK yabancı anahtar, UK benzersiz kısıt anlamına gelir. Tek klinik kullanıldığı için Klinikler (Id=1) ve KlinikSaatleri global klinik ayarlarıdır; ayrı klinik FK'sı gerekmemektedir. Hekim-hizmet ilişkisi çoktan çoğa, üye-hayvan ilişkisi bire çoktur. Hekim hesabının UserId'si benzersizdir. Hekim/gün için tek haftalık zaman aralığı tanımlanır. Randevu ücret ve süreyi kayıt anında saklar; hizmet fiyatı daha sonra değişse bile eski randevu tutarı korunur. Saatler Türkiye yerel saatidir; PostgreSQL'de `timestamp without time zone` kullanılır. Randevusu olan temel kayıtların silinmesi ilişki bütünlüğü için engellenir.

### Randevu kuralı

Yeni randevu `Bekliyor` olarak açılır. Seçilen hekim aktif olmalı ve hizmeti sunmalıdır. Başlangıç ve bitiş klinik ile hekimin ortak çalışma aralığında olmalıdır. Bekleyen veya onaylanmış bir kayıtla çakışma:

```text
mevcut.Baslangic < yeni.Bitis AND mevcut.Bitis > yeni.Baslangic
```

Hekim ve hayvan çakışması kontrol edilir. Bitiş saati başlangıca hizmet süresinin eklenmesiyle hesaplanır. PostgreSQL transaction advisory lock aynı anda gelen uygulama yazmalarını sıraya koyar. Gelecekteki bekleyen veya onaylanmış randevular düzenlenebilir; düzenlenen randevu yeniden onay bekler. Üye bu randevuları iptal edebilir fakat kalıcı olarak silemez. Onaylanmış randevu ancak bitiş saati geçtikten sonra tamamlanabilir. Tamamlanan randevuya yalnızca ilgili hekim not yazabilir. Raporlar tüm seçili randevuların sayısını ve yalnızca tamamlanan randevuların toplam ücretini gösterir.

## 4. REST API

Temel adres: `https://localhost:7087/api/klinik` (launchSettings.json). GET isteklerinde oturum veya üye bearer belirteci; randevu POST işleminde üye bearer belirteci gereklidir.

| Method | Endpoint | Açıklama |
|---|---|---|
| GET | `/hizmetler` | Aktif hizmet DTO listesi |
| GET | `/veterinerler?hizmetId=1` | LINQ ile hizmete göre aktif hekimler |
| GET | `/uygun-saatler?hizmetId=1&tarih=YYYY-MM-DD` | Hizmete ve tarihe göre müsait saatler |
| GET | `/asi-kayitlari/{hayvanId}` | Yalnızca üyenin kendi hayvanının aşı DTO listesi |
| GET | `/randevular/{id}` | Yalnızca üyenin kendi randevu DTO'su |
| POST | `/randevular` | Üyenin kendi hayvanına yeni randevu; bearer zorunlu |

Aşağıdaki hizmet listesi isteği, yerel uygulamada oturum açıkken test edilmiştir:

```http
GET /api/klinik/hizmetler
Accept: application/json
```

Gerçek test yanıtından bir kayıt (listenin tamamı değil):

```json
{"id":1,"ad":"Genel Muayene","sure":30,"ucret":750}
```

![REST API hizmet listesi](docs/images/Rest_Api.png)

Uygun saat sorgusu örneği (güncel tarih ve mevcut hizmet numarası kullanılmalıdır):

```http
GET /api/klinik/uygun-saatler?hizmetId=1&tarih=2026-12-17
Accept: application/json
```

Örnek başarılı cevap biçimi (temsili, gerçek test çıktısı değildir):

```json
[
  {"hekimId":1,"hekim":"Örnek Hekim","saat":"10:00","sure":30,"ucret":750.00}
]
```

POST örneği (JSON):

```json
{"hayvanId":1,"hizmetId":1,"hekimId":1,"tarih":"2026-12-17","saat":"10:00"}
```

Başarılı oluşturma `201 Created` ve `Location` başlığı döndürür. Geçersiz veri `400`, yetkisiz istek `401`, yanlış rol `403`, bulunamayan veya başka kullanıcıya ait kayıt `404`, randevu çakışması `409` döndürür. Entity yerine DTO gönderilir. Randevu ekranının “Uygun Saatleri Getir” düğmesi canlı REST sorgusu kullanır; son kontrol sunucuda yapılır.

## 5. MCP araçları

Streamable HTTP uç noktası: `https://localhost:7087/mcp`.

| Araç | Parametreler | İşlem |
|---|---|---|
| `uygun_saatler` | hizmetId, tarih | Okuma: boş hekim ve saatleri getirir |
| `asi_takvimi` | hayvanAdi | Okuma: yalnızca giriş yapan üyenin hayvanının aşı geçmişi |
| `randevu_olustur` | hayvanId, hizmetId, hekimId, tarih, saat | Yazma: Bekliyor durumunda gerçek randevu oluşturur veya kural hatası döndürür |

MCP ve REST API, MVC ile aynı `ClinicService` kullanır. MCP istemcisi üye hesabından alınan 30 dakika geçerli, imzalı/korumalı ASP.NET Core bearer belirteciyle bağlanır; uç noktada rol, araçlarda güncel Identity hesabı ve security stamp doğrulanır. Kullanıcı ID'si araç parametresi değildir. Yerel eğitim amaçlı manuel bearer bağlantısıdır; harici OAuth yetkilendirme sunucusu içermez.

MCP Inspector: Node.js kurulu iken `npx @modelcontextprotocol/inspector`. Üye panelinden `MCP Erişim Belirteci Oluştur`, JSON içindeki `accessToken` değerini Inspector'ın HTTP bağlantısında `Authorization: Bearer <token>` başlığı olarak girin. Streamable HTTP ve yukarıdaki URL'yi seçin. HTTPS geliştirme sertifikasını güvenilir yapın; sertifika doğrulamayı kapatmayın. Inspector ekranı sürüme göre değişebilir. Araçları listeleyin ve test edin. Tokenı ekran görüntüsüne veya GitHub'a koymayın.

### MCP Inspector testleri

**Uygun saat sorgulama:** `hizmetId=1`, `tarih=2026-12-17` ile gerçekleştirilen testte `ok: true` ve uygun hekim/saat listesi dönmüştür.

![MCP uygun saatler çağrısı](docs/images/MCP_UygunSaatler.png)

**Aşı takvimi:** `hayvanAdi=Pamuk` ile yapılan testte hayvana ait örnek aşı kaydı ve sonraki doz tarihi dönmüştür.

![MCP aşı takvimi çağrısı](docs/images/MCP_AsiTakvimi.png)

**Randevu oluşturma:** `randevu_olustur` aracı gerçek bir kayıt ekler. Önce kullanıcı onayı alınmalıdır; MCP istemcisinin bu onayı istemesi araç açıklamasında belirtilir. Sunucu, sahiplik, müsaitlik ve çakışma kurallarını yeniden kontrol eder. Test sırasında çakışma reddedilmiş, uygun saatte oluşturulan kayıt üye panelinde görülmüştür. 17 Aralık 2026 tarihinde MCP Inspector üzerinden yapılan başarılı çağrıda `ok: true` ve `id: 7` dönmüştür. Pamuk için Ahmet Yılmaz ile Genel Muayene randevusu 13:00–13:30 arasında, 750 TL ücretle ve Bekliyor durumunda oluşturulmuştur.

![MCP randevu oluşturma](docs/images/MCP_RandevuOlustur.png)

## 6. Yapay zekâ asistanı

Üye panelindeki **Veteriner AI Asistanı**, Türkçe doğal dil ile klinik hizmetlerinin, ücretlerin, aşı kayıtlarının ve uygun randevu saatlerinin sorgulanmasını sağlar. `AiController` ve `GroqChatService`, Groq Chat Completions API üzerinden `openai/gpt-oss-20b` modelini kullanır. Bu entegrasyon dış MCP istemcisinden bağımsızdır; modelin önerdiği yerel fonksiyon çağrıları sunucu tarafından yürütülür.

```mermaid
flowchart TD
    U[Üye mesajı ve veri işleme onayı] --> A[AiController]
    A --> G[Groq modeli]
    G --> T[Yerel araç çağrısı]
    T --> S[ClinicService / ClinicMcpTools]
    S --> D[(PostgreSQL)]
    T --> R{Randevu teklifi mi?}
    R -->|Hayır| Y[Bilgilendirme yanıtı]
    R -->|Evet| O[Onay kartı]
    O -->|Üye onaylar| K[AiController Confirm]
    K --> M[Kuralları tekrar kontrol et ve kaydet]
    M --> D
```

Asistan hizmet ve hayvan listesini, uygun saatleri ve aşı takvimini sorgulayabilir. Randevu önerisi tek başına kayıt oluşturmaz: üye, arayüzde hayvanı, hizmeti, hekimi, zamanı, süreyi ve ücreti görür; ancak açık onayından sonra sunucu kayıt oluşturur. Onay belirteci üyeye bağlı, tek kullanımlık ve 10 dakika geçerlidir. Uygulama sağlık teşhisi veya tedavi önerisi vermek üzere tasarlanmamıştır. AI kullanımı için kullanıcının veri işleme onayı ve sunucuda yapılandırılmış Groq API anahtarı gerekir; mesajlar ve ilgili araç sonuçları dış API'ye gönderildiği için test verileri kullanılmalıdır.

## 7. Kurulum

Gereksinimler: .NET 10 SDK, PostgreSQL, Visual Studio veya dotnet CLI. Paketler NuGet üzerinden geri yüklenir. `UserSecretsId` korunmuştur; mevcut yerel bağlantı bilgileri değişmez. Yeni kurulumda bağlantı dizesini yalnızca yerel User Secrets'ta `ConnectionStrings:DefaultConnection` olarak tanımlayın. PostgreSQL veritabanı ve login kullanıcısını oluşturun; uygulama rolünün public şeması üzerinde gerekli izinleri olsun.

### Adımlar

1. Depoyu klonlayın ve Visual Studio'da `VeterinerKlinigi/VeterinerKlinigi.slnx` dosyasını açın.
2. PostgreSQL'de bir veritabanı oluşturun. `VeterinerKlinigi` projesinde **Manage User Secrets** seçeneğiyle bağlantı dizesini yapılandırın. Aşağıdaki değerler örnektir; gerçek parola depoya yazılmamalıdır.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=VeterinerKlinigi;Username=postgres;Password=YEREL_PAROLA"
  }
}
```

3. Visual Studio Package Manager Console'da mevcut migration'ları uygulayın:

```powershell
Update-Database -Project VeterinerKlinigi -StartupProject VeterinerKlinigi
```

`InitialIdentity` ve `ClinicDomain` migration'ları depoda zaten bulunmaktadır; yeniden `Add-Migration` çalıştırmak gerekmez. İlk kurulum sekiz örnek hizmeti ve haftalık klinik saatlerini ekler. Yönetici klinik bilgilerini, hizmetleri ve hekim profillerini düzenleyebilir. Hekim hesabı, hizmetleri ve açık müsaitlik saatleri tanımlanmadan randevu alınamaz.

4. Aşağıdaki yerel hesap ayarlarını tamamlayın; sonra Visual Studio'da `https` profiliyle çalıştırın (`https://localhost:7087`). Alternatif olarak proje klasöründe `dotnet restore`, `dotnet build` ve `dotnet run --launch-profile https` kullanılabilir.

5. AI asistanını etkinleştirmek için isteğe bağlı olarak aynı User Secrets dosyasında `Groq:ApiKey` ayarını kendi anahtarınızla doldurun. Anahtar olmadan diğer klinik işlevleri kullanılabilir.

### Yerel değerlendirme ve demo hesapları

Geliştirme ortamında demo hesapları User Secrets'taki `DemoAccounts:Admin:Email`, `DemoAccounts:Admin:Password`, `DemoAccounts:Veteriner:Password`, `DemoAccounts:Uye:Password` ile ayarlanır. Dersin zorunlu değerlendirme hesabı için yalnızca yerel Development ortamında `Evaluation:Enabled=true`, üniversite e-postası ve ödevde belirtilen değerlendirme şifresi User Secrets'tan tanımlanabilir. Bu istisna sadece belirlenen Admin hesabına uygulanır; diğer hesaplar normal güçlü parola kuralına tabidir. Üretimde kullanılmamalıdır. Değerlendirme sonrası güçlü parola geri yüklenmeli, istisna kaldırılmalıdır.

## 8. Uygulama ekran görüntüleri

REST API ve MCP Inspector ekran görüntüleri ilgili bölümlerde yer almaktadır.

### Ana sayfa
![Ana sayfa](docs/images/Ana_Sayfa.png)

### Yönetici paneli
![Admin hizmet ve hekim yönetimi](docs/images/Admin_Paneli.png)
![Hizmet bazlı raporlar](docs/images/Raporlar.png)

### Üye paneli
![Üye paneli ve hayvan yönetimi](docs/images/Uye_Paneli.png)
![Randevu alma](docs/images/Randevu_Al.png)
![Randevular ve muayene notları](docs/images/Randevularim.png)

### Veteriner paneli
![Veteriner randevu ve muayene yönetimi](docs/images/Veteriner_Paneli.png)

### Yapay zekâ asistanı
![Veteriner AI Asistanı](docs/images/AI_Asistani.png)


## 9. Test ve güvenlik

Yerel geliştirme sırasında randevu oluşturma, çakışma kontrolü, muayene notu, rapor, API, MCP ve AI akışları denendi. Örnek olarak 17 Aralık 2026 tarihli tamamlanmış Diş Sağlığı randevusunun 1500 TL tutarı raporda görüntülendi; hekimin kaydettiği muayene notu üye hesabından da görüldü. AI asistanında randevu, üyenin onayından sonra oluşturuldu. Farklı bir üye hesabıyla aşı ve randevu verilerine erişim, MCP'de bearer belirteci olmadan erişim ve üye verilerinin ayrımı da temel senaryolarla denendi.

Bu kontroller kapsamlı bir güvenlik denetimi değildir. Uygulama eğitim amaçlı yerel ortamda geliştirilmiştir. Üretime geçmeden önce kimlik/erişim belirteci yaşam döngüsü, AI onay iptali, eşzamanlı işlemler ve yapılandırma ayrıca gözden geçirilmelidir. Test senaryoları için [docs/TEST.md](docs/TEST.md) dosyasına bakınız.

## 10. Kaynaklar

- ASP.NET Core MVC / Identity: https://learn.microsoft.com/aspnet/core/
- EF Core: https://learn.microsoft.com/ef/core/
- Npgsql EF Core: https://www.npgsql.org/efcore/
- MCP C# SDK: https://csharp.sdk.modelcontextprotocol.io/
- MCP Inspector: https://github.com/modelcontextprotocol/inspector
- Groq API: https://console.groq.com/docs/
- Web Programlama Dersi Proje Ödevi, 2026–2027 Güz.
