# 📚 Kütüphane Otomasyonu

Bir üniversite kütüphanesinin kitap, kopya, üye, ödünç, rezervasyon ve ceza
işlemlerini yöneten masaüstü uygulaması. Yapay zeka desteğiyle kitap önerisi
ve doğal dille arama yapabilir.

> Nesne Tabanlı Programlama dersi dönem projesidir. **Geliştirme aşamasındadır.**

## Özellikler

- [ ] Personel girişi (Yönetici / Görevli rolleri)
- [ ] Kitap, yazar, kategori ve yayınevi yönetimi
- [ ] Barkodlu kopya takibi (rafta, ödünçte, ayrıldı, kayıp, hasarlı)
- [ ] Üye yönetimi (Öğrenci, Akademisyen, Dış üye)
- [ ] Ödünç verme, iade alma ve süre uzatma
- [ ] Rezervasyon sırası
- [ ] Gecikme, kayıp ve hasar cezaları
- [ ] Gösterge paneli ve raporlar (Excel / PDF dışa aktarma)
- [ ] Yapay zeka ile kitap önerisi
- [ ] Yapay zeka ile doğal dille kitap arama

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms v26.1 |
| Veritabanı | Microsoft SQL Server (LocalDB) |
| Veri erişimi | Entity Framework Core |
| Yapay zeka | Google Gemini API |
| Geliştirme ortamı | Visual Studio 2026 |

## Mimari

Proje katmanlı mimari ile geliştirilmiştir:

| Proje | Görevi |
|---|---|
| `Kutuphane.Entities` | Varlık sınıfları (Kitap, Uye, Odunc...) |
| `Kutuphane.DataAccess` | Veritabanı erişimi (EF Core, Repository) |
| `Kutuphane.Business` | İş kuralları ve yapay zeka servisi |
| `Kutuphane.UI` | DevExpress ile hazırlanmış kullanıcı arayüzü |

Arayüz katmanı veri erişim katmanına doğrudan bağlı değildir; tüm işlemler iş katmanı üzerinden yapılır.

## Kurulum ve Çalıştırma

*Proje tamamlandığında eklenecektir.*

## Geliştirici

**Ayşe Eslem ÇEKİCİ** – 250541026
