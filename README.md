# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No:** B221200566
- **Ad Soyad:** Ahmed Al-shakaa
- **Ders Grubu:** ISE309 Web Programlama – 1. Öğretim A
- **GitHub:** https://github.com/AhmedAl-shakaa/VetKlinik

---

## Proje Hakkında

VetKlinik, ASP.NET Core MVC (.NET 10) ile geliştirilmiş bir veteriner kliniği randevu ve hasta takip sistemidir.

- **Hayvan sahipleri** üye olur, evcil hayvanlarını ve aşı kayıtlarını ekler, uygun saatlerden randevu talebi oluşturur.
- **Veteriner hekimler** kendi randevularını onaylar/reddeder ve muayene notu girer.
- **Admin** hizmetleri, hekimleri ve çalışma saatlerini yönetir, tüm randevuları görür, rapor paneline erişir.
- Uygulama bir **REST API** ve bir **MCP sunucusu** sunar; bir yapay zekâ asistanı, kullanıcının kişisel anahtarıyla
  aşı takvimini sorgulayabilir, uygun saatleri öğrenebilir ve randevu oluşturabilir.

MVC sayfaları, REST API ve MCP araçları **aynı servis katmanını** kullanır; iş kuralları (çakışma kontrolü, sahiplik
filtresi) tek yerde yazılmıştır.

## Kullanılan Teknolojiler

ASP.NET Core MVC (.NET 10 LTS) · C# · Entity Framework Core (Code First, Migration) · SQLite · LINQ ·
ASP.NET Core Identity · ModelContextProtocol.AspNetCore · Bootstrap 5 · Bootstrap Icons · jQuery Validation

## Kurulum ve Çalıştırma

```bash
git clone https://github.com/AhmedAl-shakaa/VetKlinik.git
cd VetKlinik
dotnet tool install --global dotnet-ef   # yoksa
dotnet ef database update                # vetklinik.db oluşturulur (depoda yoktur)
dotnet run
```

Roller ve test kullanıcıları uygulama ilk açıldığında otomatik oluşturulur (`Data/VeriTohumu.cs`).

## Test Hesapları

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b221200566@sakarya.edu.tr | sau |
| Veteriner | ayse.yilmaz@vetklinik.com, mehmet.demir@vetklinik.com, zeynep.kaya@vetklinik.com, can.ozturk@vetklinik.com, elif.sahin@vetklinik.com | vet123 |
| Üye | mert@ornek.com (Pamuk, Karabaş), selin@ornek.com (Boncuk, Zeytin), deniz@ornek.com (Maviş, Fıstık) | uye123 |

## Roller ve Yetkilendirme

| İşlem | Admin | Veteriner | Üye |
|---|:-:|:-:|:-:|
| Hizmet / Veteriner / çalışma saati yönetimi | ✅ | | |
| Hayvan ekleme | | | ✅ (sahibi olur) |
| Hayvan / aşı kaydı görüntüleme, düzenleme, silme | tümü | | yalnızca kendi |
| Randevu talebi | | | ✅ |
| Randevu onay / red | tümü | yalnızca kendi | |
| Muayene notu | | yalnızca kendi | |
| Randevu silme / iptal | tümü | | kendi, "Bekliyor" iken |
| Yönetim paneli ve rapor | ✅ | | |

- Sahiplik kontrolü sorgunun içindedir (`WHERE Id = @id AND SahipId = @kullanici`). Bir üye adres çubuğunda id
  değiştirerek başka bir üyenin hayvanını, aşı kaydını veya randevusunu göremez; **404** alır.
- Kullanıcı kimliği formdan veya URL'den değil, imzalı Identity çerezinden alınır.
- Tüm POST formlarında anti-forgery token vardır; validation hem istemci hem sunucu tarafındadır.

## Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    ASPNETUSERS ||--o{ EVCIL_HAYVAN : "sahibi (SahipId)"
    ASPNETUSERS |o--o| VETERINER : "hesabı (KullaniciId)"
    HIZMET ||--o{ HIZMET_VETERINER : ""
    VETERINER ||--o{ HIZMET_VETERINER : ""
    VETERINER ||--o{ MUSAITLIK : "çalışma saatleri"
    EVCIL_HAYVAN ||--o{ ASI_KAYDI : "aşıları"
    EVCIL_HAYVAN ||--o{ RANDEVU : ""
    HIZMET ||--o{ RANDEVU : ""
    VETERINER ||--o{ RANDEVU : ""

    HIZMET {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }
    VETERINER {
        int Id PK
        string AdSoyad
        string Uzmanlik
        string KullaniciId FK
    }
    HIZMET_VETERINER {
        int HizmetlerId PK, FK
        int VeterinerlerId PK, FK
    }
    MUSAITLIK {
        int Id PK
        int VeterinerId FK
        int Gun
        TimeOnly Baslangic
        TimeOnly Bitis
    }
    EVCIL_HAYVAN {
        int Id PK
        string Ad
        string Tur
        string Irk
        DateOnly DogumTarihi
        decimal Kilo
        string SahipId FK
    }
    ASI_KAYDI {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        DateOnly YapildigiTarih
        DateOnly SonrakiDoz
    }
    RANDEVU {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        DateTime Baslangic
        int SureDakika
        decimal Ucret
        int Durum
        string MuayeneNotu
    }
    ASPNETUSERS {
        string Id PK
        string Email
        string PasswordHash
    }
```

- **Hizmet – Veteriner:** çoka-çok (EF Core otomatik ara tablo `HizmetVeteriner`).
- **Randevu → Hizmet / Veteriner:** `DeleteBehavior.Restrict` — randevusu olan hizmet veya hekim silinemez
  (arayüzde de kontrol edilir).
- **EvcilHayvan → AşıKaydı:** cascade. Randevusu olan hayvan silinemez.
- Randevu oluşturulurken hizmetin süresi ve ücreti randevuya kopyalanır; sonradan fiyat değişse de eski randevular etkilenmez.

## Randevu ve Çakışma Kuralları

`RandevuServisi.UygunSaatlerAsync` tek doğruluk kaynağıdır (MVC, API ve MCP aynı metodu kullanır). Bir saat uygunsa:

1. Hekim bu hizmeti veriyor,
2. randevunun **tamamı** (başlangıç + hizmet süresi) hekimin o günkü çalışma saatinin içinde,
3. hekimin reddedilmemiş başka bir randevusuyla çakışmıyor (`A.başlangıç < B.bitiş && B.başlangıç < A.bitiş`),
4. geçmişte değil.

Ayrıca aynı hayvanın aynı saatte iki randevusu olamaz. Randevu "Bekliyor" durumunda oluşur; Admin veya ilgili hekim onaylar/reddeder.

## Ekran Görüntüleri

| | |
|---|---|
| Ana sayfa ![](docs/img/anasayfa.png) | Hizmetler ![](docs/img/hizmetler.png) |
| Randevu al – yalnızca boş saatler ![](docs/img/randevu-al.png) | Randevular (hekim görünümü) ![](docs/img/randevular.png) |
| Hayvan ve aşı kayıtları ![](docs/img/hayvan-detay.png) | Yönetim paneli ve rapor ![](docs/img/admin-panel.png) |
| Başka üyenin hayvanı → 404 ![](docs/img/yetki-404.png) | |

## REST API

Tüm uçlar entity yerine **DTO** döndürür.

| Metot | Uç | Yetki | Açıklama | Durum kodları |
|---|---|---|---|---|
| GET | `/api/veterinerler?hizmetId={id}` | herkes | Hekimleri listeler, isteğe bağlı hizmete göre LINQ filtresi | 200 |
| GET | `/api/veterinerler/{id}` | herkes | Tek hekim | 200, 404 |
| GET | `/api/uygun-hekimler?hizmetId={id}&tarih=yyyy-MM-dd` | herkes | O gün, o hizmet için boş saati olan hekimler | 200, 400, 404 |
| GET | `/api/hayvanlar/{id}/asilar` | sahibi / Admin | Aşı geçmişi ve yaklaşan dozlar | 200, 401, 404 |
| GET | `/api/rapor/hizmetler` | Admin | Hizmet bazında randevu sayısı ve ciro (LINQ `GroupBy`) | 200, 401, 403 |
| POST | `/api/randevular` | Üye | "Bekliyor" durumunda randevu oluşturur | 201, 400, 401 |
| GET | `/api/randevular/{id}` | role göre | Tek randevu | 200, 404 |

### Örnek istek / cevap

**İstek**
```http
POST /api/randevular
Content-Type: application/json

{ "evcilHayvanId": 1, "hizmetId": 1, "veterinerId": 1, "baslangic": "2026-12-24T11:00" }
```

**Cevap – 201 Created** (`Location: /api/randevular/13`)
```json
{
  "id": 13,
  "hayvan": "Pamuk",
  "hizmet": "Muayene",
  "veteriner": "Dr. Ayşe Yılmaz",
  "baslangic": "2026-12-24T11:00:00",
  "bitis": "2026-12-24T11:30:00",
  "sureDakika": 30,
  "ucret": 500,
  "durum": "Bekliyor"
}
```

**Aynı istek tekrar – 400 Bad Request**
```json
{ "hata": "Seçilen saat uygun değil (çalışma saati dışında, dolu veya geçmiş)." }
```

![](docs/img/api-get.png)
![](docs/img/api-post.png)

## MCP Sunucusu

Uç: `/mcp` (Streamable HTTP, `ModelContextProtocol.AspNetCore`).

| Araç | Parametreler | Açıklama | Veri yazar mı? |
|---|---|---|:-:|
| `hizmetler` | – | Hizmetleri id, süre ve ücretle listeler | |
| `uygun_saatler` | `hizmetId`, `tarih` | O gün boş olan hekimleri ve saatleri listeler | |
| `asi_takvimi` | `hayvanAdi` | Kullanıcının hayvanının geçmiş ve yaklaşan aşıları | |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `baslangic` | "Bekliyor" randevu oluşturur; çakışma varsa nedenini döner | ✅ |

**Yetkilendirme:** Her kullanıcı siteye giriş yapıp **MCP** sayfasından kişisel anahtar üretir. MCP istemcisi
`Authorization: Bearer <anahtar>` başlığıyla bağlanır. Anahtar veritabanında yalnızca SHA-256 özeti olarak
saklanır (`AspNetUserTokens`), yeni anahtar eskisini geçersiz kılar. Anahtarsız istek **401** alır.
Araçlar anahtar sahibinin kimliğiyle, MVC ve API ile aynı servisleri çağırır; bu yüzden yalnızca o kullanıcının
verisini döndürür (ör. başka üyenin hayvanı için `asi_takvimi` "bulunamadı" döner).

**MCP Inspector ile test**
```bash
npx @modelcontextprotocol/inspector
# Transport: Streamable HTTP · URL: http://localhost:5168/mcp · Header: Authorization: Bearer <anahtar>
```

| | |
|---|---|
| Araç listesi ![](docs/img/mcp-araclar.png) | `asi_takvimi("Pamuk")` ![](docs/img/mcp-asi-takvimi.png) |
| `randevu_olustur` ![](docs/img/mcp-randevu.png) | Anahtarsız bağlantı → 401 ![](docs/img/mcp-401.png) |