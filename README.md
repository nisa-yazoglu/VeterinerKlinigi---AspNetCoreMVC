# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No:** G231210061
- **Ad Soyad:** Nisa Yazoğlu
- **Ders Grubu:** 2A
- **Github:** https://github.com/nisa-yazoglu/VeterinerKlinigi---AspNetCoreMVC

---

## 1. Proje Hakkında

ASP.NET Core MVC (.NET 10) ile geliştirilen bu web uygulaması bir veteriner kliniğinin günlük işlerini yönetir:

- Kliniğin **çalışma saatleri** ve **hizmetleri** (muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım) süre ve ücretleriyle tanımlanır.
- **Veteriner hekimler** uzmanlık alanları, verebildikleri hizmetler ve haftalık **müsaitlik saatleri** ile sisteme eklenir.
- **Hayvan sahipleri** üye olur, birden fazla **evcil hayvan** kaydeder (tür, ırk, doğum tarihi, kilo) ve **aşı kayıtlarını** tutar.
- Üyeler hayvan, hizmet ve hekim seçerek **randevu alır**. Sistem hekimin müsaitliğini, kliniğin açık olduğu saatleri ve **hizmet süresi dahil** çakışmaları kontrol eder; uygun değilse nedenini söyleyerek uyarır.
- Randevu **"Bekliyor"** durumunda oluşur; **Admin** ya da **ilgili veteriner** onaylar veya reddeder. Onaylanan randevu için hekim **muayene notu** girer ve randevu "Tamamlandı" olur.
- **REST API** üzerinden veteriner listesi, uygun saatler, aşı takvimi, randevular ve hizmet/ciro raporu alınır.
- Uygulama bir **MCP (Model Context Protocol) sunucusu** içerir. Bir yapay zekâ asistanına "Pamuk'un bir sonraki aşısı ne zaman?" diye sorulduğunda asistan cevabı doğrudan bu uygulamadan alır.

### Kullanılan teknolojiler

ASP.NET Core MVC (.NET 10 LTS), C#, Entity Framework Core (Code First, Migration), LINQ, SQLite, ASP.NET Core Identity (rol bazlı yetkilendirme), ModelContextProtocol.AspNetCore (MCP C# SDK), Bootstrap 5, HTML5, CSS3, JavaScript, jQuery (istemci tarafı doğrulama).

### Kurulum ve çalıştırma

```bash
git clone https://github.com/nisa-yazoglu/VeterinerKlinigi---AspNetCoreMVC.git
cd VeterinerKlinigi---AspNetCoreMVC/VeterinerKlinigi
dotnet run
```

Uygulama ilk açılışta migration'ları kendisi uygular ve rolleri, admin hesabını ve örnek verileri ekler (`Data/SeedData.cs`). Veritabanı SQLite (`app.db`) olduğu için sunucu kurulumu gerekmez ve bağlantı dizesinde parola yoktur.

## 2. Roller ve Test Hesapları

| Rol | E-posta | Şifre | Yetkiler |
|---|---|---|---|
| Admin | G231210061@sakarya.edu.tr | sau | Tüm CRUD işlemleri, randevu onayı |
| Veteriner | veteriner@klinik.com | vet123 | Vet. Hek. Nisa Yazoğlu. Kendi randevularını onaylar/reddeder, muayene notu girer |
| Üye | uye@klinik.com | uye123 | Hayvanları Pamuk ve Karabaş kayıtlı; randevu alır |
| Üye | Kayıt sayfasından oluşturulur | - | Yeni kayıt olan herkes otomatik "Uye" rolü alır |

### Yetkilendirme

- Controller'lar `[Authorize(Roles = ...)]` ile korunur. Örneğin hizmet, veteriner ve klinik saati yönetimi sadece Admin içindir. Yetkisi olmayan bir kullanıcı bu sayfalara girmeye çalışırsa "Erişim Engellendi" sayfası açılır.
- Kayıt bazlı kontroller `Services/ErisimServisi.cs` içinde tek yerde yapılır. Üye sadece kendi hayvanlarını ve randevularını, veteriner sadece kendi randevularını ve bu randevulardaki hayvanları görür.
- Bir üye adres çubuğunda id'yi değiştirse bile (`/EvcilHayvanlar/Details/5`) başkasına ait kayıt için **404** döner. Kaydın var olup olmadığı da belli olmaz.
- Giriş, kayıt ve erişim engeli sayfaları Identity'nin hazır sayfaları yerine `Areas/Identity/Pages/Account` altında Türkçe olarak yeniden yazıldı. Ödevde istenmediği için şifre sıfırlama ve hesap ayarları sayfaları kullanılmıyor.

## 3. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvan : "sahibidir"
    AspNetUsers |o--o| Veteriner : "giriş hesabı"
    AspNetUsers ||--o| McpAnahtari : "MCP anahtarı"
    EvcilHayvan ||--o{ AsiKaydi : "aşıları"
    EvcilHayvan ||--o{ Randevu : "randevuları"
    Veteriner ||--o{ Randevu : "yapar"
    Hizmet ||--o{ Randevu : "türü"
    Veteriner ||--o{ Musaitlik : "çalışma saatleri"
    Veteriner }o--o{ Hizmet : "verebilir"
    Veteriner }o--o{ UzmanlikAlani : "uzmanlığı"

    Hizmet {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }
    Veteriner {
        int Id PK
        string Ad
        string Soyad
        string Telefon
        string KullaniciId FK
    }
    UzmanlikAlani {
        int Id PK
        string Ad
    }
    Musaitlik {
        int Id PK
        int VeterinerId FK
        DayOfWeek Gun
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
    }
    KlinikCalismaSaati {
        int Id PK
        DayOfWeek Gun UK
        TimeOnly AcilisSaati
        TimeOnly KapanisSaati
    }
    EvcilHayvan {
        int Id PK
        string Ad
        string Tur
        string Irk
        DateTime DogumTarihi
        double Kilo
        string SahipId FK
    }
    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        DateTime YapildigiTarih
        DateTime SonrakiDozTarihi
    }
    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        DateTime BaslangicZamani
        int SureDakika
        decimal Ucret
        RandevuDurumu Durum
        string MuayeneNotu
        DateTime OlusturulmaZamani
    }
    McpAnahtari {
        int Id PK
        string KullaniciId FK
        string AnahtarOzeti UK
        string Onek
        DateTime OlusturulmaZamani
    }
```

**Tasarım kararları:**

- **Tek klinik:** Ödev buna izin veriyor. Kliniğin çalışma saatleri `KlinikCalismaSaati` tablosunda tutulur; kaydı olmayan gün kapalı sayılır.
- **Kullanıcılar** Identity'nin `AspNetUsers` tablosundadır. Hayvan sahipleri ve veterinerler bu tablodaki hesaplarla giriş yapar.
- **Randevu, süre ve ücretin kopyasını saklar.** Hizmetin fiyatı sonradan değişse bile geçmiş randevunun ücreti değişmez.
- **Muayene notu** randevunun bir alanıdır (her tamamlanan randevu için bir not).
- **Çoka-çok ilişkiler** (Veteriner–Hizmet, Veteriner–UzmanlikAlani) için ara tabloları EF Core otomatik oluşturur.
- **Silme kuralları:** Randevusu olan hizmet veya veteriner silinemez (`DeleteBehavior.Restrict`). Evcil hayvan silinince aşı kayıtları ve randevuları da silinir (cascade).
- **MCP anahtarının kendisi saklanmaz,** sadece SHA-256 özeti tutulur (şifrelerde olduğu gibi).

## 4. Mimari: İş kuralları tek yerde

```
MVC Controller'lar ─┐
REST API ───────────┼──►  Services/ (RandevuServisi, AsiServisi, RaporServisi, ErisimServisi)  ──►  EF Core  ──►  SQLite
MCP araçları ───────┘
```

Randevu kuralları (müsaitlik, klinik saati, hizmet süresi dahil çakışma, durum geçişleri) sadece `Services/RandevuServisi.cs` içinde yazılıdır. Web sayfası, REST API ve MCP aracı aynı metodu çağırır. Bu yüzden üçü de aynı kontrolleri yapar ve aynı hata mesajını verir.

**Doğrulama** hem istemcide hem sunucuda yapılır. DataAnnotations (`[Required]`, `[Range]`, `[StringLength]`) jQuery Unobtrusive Validation ile tarayıcıda da çalışır. Tarihler arası kurallar (`IValidatableObject`) ve randevu kuralları sunucuda kontrol edilir.

## 5. Ekran Görüntüleri

| Sayfa | Görüntü |
|---|---|
| Ana sayfa | ![Ana sayfa](docs/anasayfa.png) |
| Admin paneli | ![Admin paneli](docs/admin-paneli.png) |
| Veteriner detayı ve müsaitlikler | ![Veteriner](docs/veteriner-detay.png) |
| Randevu alma (uygun saatler) | ![Randevu al](docs/randevu-al.png) |
| Çakışma uyarısı | ![Çakışma](docs/cakisma-uyarisi.png) |
| Evcil hayvan detayı ve aşı takvimi | ![Hayvan](docs/hayvan-detay.png) |
| Veterinerin muayene notu | ![Muayene notu](docs/muayene-notu.png) |

## 6. REST API

Tüm uçlar **entity değil DTO** döndürür (`Models/Dtos/ApiDtolari.cs`). Filtreler **LINQ** ile yapılır. Kimlik doğrulama gereken uçlar tarayıcı oturumu (çerez) ile ya da `Authorization: Bearer <anahtar>` başlığı ile çağrılabilir (anahtar: *Yapay Zeka Asistanı* sayfası).

| Metot | Uç | Açıklama | Yetki | Durum kodları |
|---|---|---|---|---|
| GET | `/api/veterinerler?uzmanlik=&hizmetId=` | Tüm veterinerler (uzmanlık/hizmete göre filtre) | Herkes | 200 |
| GET | `/api/veterinerler/{id}` | Tek veteriner | Herkes | 200, 404 |
| GET | `/api/veterinerler/uygun?tarih=&hizmetId=` | O tarihte, seçilen hizmet için uygun hekimler ve boş saatler | Herkes | 200, 400, 404 |
| GET | `/api/evcilhayvanlar?tur=` | Erişilebilen evcil hayvanlar | Giriş | 200, 401 |
| GET | `/api/evcilhayvanlar/{id}/asi-takvimi` | Aşı geçmişi, yaklaşan ve geciken aşılar | Giriş (sahibi/ilgili hekim/admin) | 200, 401, 404 |
| GET | `/api/randevular?durum=&baslangic=&bitis=` | Erişilebilen randevular | Giriş | 200, 400, 401 |
| GET | `/api/randevular/{id}` | Tek randevu | Giriş | 200, 401, 404 |
| POST | `/api/randevular` | Randevu oluşturur ("Bekliyor") | Giriş (hayvan sahibi) | 201, 400, 401 |
| GET | `/api/raporlar/hizmetler?baslangic=&bitis=` | Hizmet türüne göre randevu sayısı ve ciro | Admin | 200, 400, 401, 403 |

### Örnek istek / cevap

**İstek:**
```http
GET /api/veterinerler/uygun?tarih=2026-12-21&hizmetId=1
```

**Cevap (200 OK):**
```json
[
  {
    "veterinerId": 1,
    "veterinerAdi": "Nisa Yazoğlu",
    "saatler": ["09:00", "09:15", "09:30", "10:30", "10:45"]
  }
]
```

**İstek (çakışan saat):**
```http
POST /api/randevular
Authorization: Bearer vk_...
Content-Type: application/json

{ "evcilHayvanId": 1, "hizmetId": 1, "veterinerId": 1, "baslangic": "2026-12-21T10:00:00" }
```

**Cevap (400 Bad Request):**
```json
{
  "mesaj": "Seçilen saat uygun değil: Nisa Yazoğlu hekiminin 09:45-10:15 arasında başka bir randevusu var. (Genel Muayene 30 dakika sürdüğü için 10:00-10:30 aralığı boş olmalı.)"
}
```

**Tarayıcıdan deneme:**

![API isteği](docs/api-ornek.png)

## 7. MCP (Model Context Protocol) Sunucusu

Uç adresi: `http://localhost:<port>/mcp` (Streamable HTTP). Resmî `ModelContextProtocol.AspNetCore` paketi kullanılır (`Program.cs` → `AddMcpServer().WithHttpTransport().WithToolsFromAssembly()` ve `MapMcp("/mcp")`).

| Araç | Parametreler | Açıklama |
|---|---|---|
| `uygun_saatler` | `hizmetId`, `tarih` (yyyy-MM-dd) | O gün boş olan hekim ve saatleri listeler |
| `asi_takvimi` | `hayvanAdi` | Evcil hayvanın geçmiş, yaklaşan ve geciken aşılarını döner |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `tarihSaat` | **Veri yazar:** "Bekliyor" durumunda randevu oluşturur; çakışma varsa nedenini açıklar |

**Güvenlik:**

- `/mcp` ucu `RequireAuthorization` ile korunur. İstemci, kullanıcının sitedeki *Yapay Zeka Asistanı* sayfasında oluşturduğu kişisel anahtarı `Authorization: Bearer ...` başlığıyla gönderir (`Auth/McpAnahtarDogrulayici.cs`).
- Araçlar giriş yapan kullanıcıyı `ClaimsPrincipal` parametresiyle alır ve **sadece o kullanıcının** hayvanlarını ve randevularını kullanır.
- MCP araçları MVC sayfaları ve REST API ile **aynı servis katmanını** kullanır (`Mcp/KlinikAraclari.cs` → `RandevuServisi`, `AsiServisi`).

**Test (MCP Inspector):**
```bash
npx @modelcontextprotocol/inspector
```
Transport: Streamable HTTP · URL: `http://localhost:<port>/mcp` · Header: `Authorization: Bearer <anahtar>` → *Connect* → *List Tools* → `asi_takvimi` (hayvanAdi = Pamuk).

**MCP Inspector'dan araç çağrısı:**

![MCP Inspector](docs/mcp-inspector.png)
