# 📚 Kütüphane Otomasyonu

Bir üniversite kütüphanesinin kitap, kopya, üye, ödünç, rezervasyon ve ceza işlemlerini yöneten
masaüstü uygulaması. Yapay zeka (Google Gemini) desteğiyle üyelere kitap önerir ve doğal dille
kitap araması yapar.

> Nesne Tabanlı Programlama dersi dönem projesi · **Ayşe Eslem ÇEKİCİ** · 250541026

## Özellikler

- [x] Personel girişi; **Yönetici** ve **Görevli** rolleri (rol bazlı menü ve yetki)
- [x] Kitap, yazar, kategori ve yayınevi yönetimi (ekle / listele / güncelle / sil)
- [x] Barkodlu kopya takibi: rafta, ödünçte, ayrıldı, kayıp, hasarlı
- [x] Üç üye tipi: **Öğrenci**, **Akademisyen**, **Dış üye**; her tipin kendi kuralları
- [x] Ödünç verme, iade alma, süre uzatma; hasarlı/kayıp bildirimi
- [x] Otomatik gecikme cezası, kayıp/hasar bedeli, ceza tahsilatı
- [x] Rezervasyon sırası: iade edilen kitap sıradaki üyeye otomatik ayrılır
- [x] Ana sayfa: özet göstergeler ve grafikler
- [x] Raporlar: baskı önizleme, PDF ve Excel çıktısı
- [x] **Yapay zeka ile kitap önerisi** (üyenin okuduklarına göre, gerekçeli)
- [x] **Yapay zeka ile doğal dille arama** (ör. "200 sayfadan kısa Türk romanları")
- [x] Ayarlar: gecikme cezası ve süreler yönetici tarafından değiştirilebilir

## Kütüphane Kuralları

| Üye tipi | Aynı anda | Süre | Uzatma hakkı |
|---|---|---|---|
| Öğrenci | 3 kitap | 15 gün | 1 kez |
| Akademisyen | 5 kitap | 30 gün | 2 kez |
| Dış üye | 2 kitap | 15 gün | 1 kez |

- Ödenmemiş cezası veya süresi geçmiş kitabı olan üye yeni kitap alamaz.
- Gecikmede her gün için ayarlardaki tutar kadar ceza yazılır (varsayılan 5 TL).
- Kitabı bekleyen biri varsa iade edilen kopya ona 3 gün ayrılır; bekleyen varken uzatma 7 gündür.
- Kayıtlar silinmez, pasife alınır; böylece geçmiş işlemler korunur.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, GridControl, LayoutControl, ChartControl, Printing) |
| Veritabanı | Microsoft SQL Server (LocalDB) |
| Veri erişimi | Entity Framework Core 10 (Code First, Migrations) |
| Yapay zeka | Google Gemini API (HttpClient ile REST) |
| Geliştirme ortamı | Visual Studio 2026, Git, GitHub |

## Mimari

Proje dört katmandan oluşur. Arayüz katmanı veri erişim katmanına **başvuru içermez**;
tüm işlemler iş katmanı üzerinden yapılır.

| Proje | Görevi |
|---|---|
| `Kutuphane.Entities` | Varlık sınıfları (Kitap, Uye, OduncIslemi...) ve enum'lar |
| `Kutuphane.DataAccess` | EF Core DbContext, generic repository, migration'lar |
| `Kutuphane.Business` | İş kuralları (servisler), şifre güvenliği, yapay zeka servisi |
| `Kutuphane.UI` | DevExpress ile hazırlanmış Windows Forms arayüzü |

## OOP Kavramları

| Kavram | Projedeki kullanımı |
|---|---|
| Soyut sınıf ve kalıtım | `BaseEntity` → tüm varlıklar; `Kisi` → `Uye`, `Personel`; `Uye` → `OgrenciUye`, `AkademisyenUye`, `DisUye` |
| Çok biçimlilik | Her üye tipi `OduncLimiti`, `OduncSuresiGun`, `UzatmaHakki` değerlerini kendisi belirler; servisler üye tipini kontrol etmez |
| Arayüz (interface) | `IRepository<T>`, `IPasifeAlinabilir`, `IYapayZekaServisi` |
| Generic yapılar | `Repository<T>`, `KayitServisi<T>`, `ListeFormuTabani<T>`, `DuzenlemeFormuTabani<T>` |
| Kapsülleme | Property'lerde doğrulama (ISBN, telefon, e-posta...), `private set`, `protected` üyeler |
| Koleksiyonlar | `List<T>`, `Dictionary<TKey,TValue>`, `HashSet<T>`, LINQ |
| İstisna yönetimi | Kendi hata sınıfımız `IsKuraliException`; tüm formlarda `try/catch`; genel hata yakalayıcı |
| Bağımlılık enjeksiyonu | `KitapAsistani`, yapay zeka servisini yapıcı metottan alır |

## Veritabanı

12 tablo: `Kategoriler`, `Yazarlar`, `Yayinevleri`, `Kitaplar`, `KitapYazarlar` (çoka-çok),
`KitapKopyalari`, `Uyeler` (3 üye tipi tek tabloda), `Personeller`, `OduncIslemleri`,
`Rezervasyonlar`, `Cezalar`, `Ayarlar`.

## Kurulum ve Çalıştırma

**Gereksinimler:** Visual Studio 2026 (".NET masaüstü geliştirme" ve "Veri depolama ve işleme"
iş yükleri), .NET 10 SDK, DevExpress WinForms 26.1, SQL Server LocalDB.

1. Depoyu klonlayın ve `KutuphaneOtomasyonu.slnx` dosyasını Visual Studio ile açın.
2. `Kutuphane.UI` klasöründeki **`appsettings.ornek.json`** dosyasını kopyalayıp adını
   **`appsettings.json`** yapın.
3. Yapay zeka özellikleri için `appsettings.json` içindeki `Gemini:ApiAnahtari` alanına
   [Google AI Studio](https://aistudio.google.com) üzerinden alınan API anahtarını yazın.
4. `Kutuphane.UI` projesini başlangıç projesi yapıp **F5** ile çalıştırın.

Veritabanı ilk açılışta **otomatik oluşturulur** ve tanıtım verileri eklenir
(10 kitap, 24 kopya, 6 üye, örnek ödünç, ceza ve rezervasyon kayıtları).

**Demo hesapları:**

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Yönetici | `admin` | `Admin123` |
| Görevli | `gorevli` | `Gorevli123` |

## Güvenlik ve Gizlilik

- Bağlantı cümlesi ve API anahtarı `appsettings.json` dosyasındadır; bu dosya `.gitignore`
  ile depo dışında tutulur.
- Şifreler PBKDF2 (SHA-256, rastgele tuz) ile hash'lenerek saklanır.
- Yapay zekaya yalnızca kitap bilgileri gönderilir; üyelerin kişisel bilgileri gönderilmez.
- Yapay zekanın önerdiği her kitap veritabanında doğrulanır; katalogda olmayan sonuçlar gösterilmez.

## Yapay Zeka Kullanım Beyanı

Uygulamanın yapay zeka özellikleri Google Gemini API ile çalışır. Ayrıca proje geliştirilirken
planlama, kod yazımı ve hata ayıklama aşamalarında bir yapay zeka asistanından (Claude) yardım
alınmıştır; tasarım kararları, testler ve tüm geliştirme süreci geliştirici tarafından yürütülmüştür.

## Not

Örnek verilerdeki ISBN, baskı, üye ve işlem bilgileri tanıtım amaçlı ve kurgusaldır.