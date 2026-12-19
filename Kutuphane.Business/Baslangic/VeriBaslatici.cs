using Kutuphane.DataAccess;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>
/// Program açılışında veritabanını hazırlar; boş tablolara başlangıç verilerini ekler.
/// Örnek veriler tanıtım içindir: ISBN, baskı ve üye bilgileri kurgusaldır.
/// </summary>
public static class VeriBaslatici
{
    public static void Baslat()
    {
        using KutuphaneDbContext db = DbBaglami.Olustur();

        // Eksik migration varsa uygular (veritabanı yoksa oluşturur).
        db.Database.Migrate();

        if (!db.Personeller.Any())
        {
            PersonelleriEkle(db);
            db.SaveChanges();
        }

        if (!db.Kitaplar.Any())
        {
            OrnekKitaplariEkle(db);
            db.SaveChanges();
        }

        if (!db.Uyeler.Any())
        {
            OrnekUyeleriEkle(db);
            db.SaveChanges();
        }
    }

    private static void PersonelleriEkle(KutuphaneDbContext db)
    {
        db.Personeller.AddRange(
            new Personel
            {
                Ad = "Sistem",
                Soyad = "Yöneticisi",
                Telefon = "02120000000",
                KullaniciAdi = "admin",
                SifreHash = SifreGuvenligi.Hashle("Admin123"),
                Rol = PersonelRol.Yonetici
            },
            new Personel
            {
                Ad = "Kütüphane",
                Soyad = "Görevlisi",
                Telefon = "02120000001",
                KullaniciAdi = "gorevli",
                SifreHash = SifreGuvenligi.Hashle("Gorevli123"),
                Rol = PersonelRol.Gorevli
            });
    }

    private static void OrnekKitaplariEkle(KutuphaneDbContext db)
    {
        // Kategoriler
        var roman = new Kategori { Ad = "Roman" };
        var bilim = new Kategori { Ad = "Bilim" };
        var cocuk = new Kategori { Ad = "Çocuk" };
        db.Kategoriler.AddRange(roman, bilim, cocuk,
            new Kategori { Ad = "Tarih" },
            new Kategori { Ad = "Felsefe" });

        // Yayınevleri
        var yky = new Yayinevi { Ad = "Yapı Kredi Yayınları", Sehir = "İstanbul" };
        var isBankasi = new Yayinevi { Ad = "İş Bankası Kültür Yayınları", Sehir = "İstanbul" };
        var can = new Yayinevi { Ad = "Can Yayınları", Sehir = "İstanbul" };
        db.Yayinevleri.AddRange(yky, isBankasi, can);

        // Yazarlar
        var sabahattinAli = new Yazar { Ad = "Sabahattin", Soyad = "Ali", Ulke = "Türkiye" };
        var orhanPamuk = new Yazar { Ad = "Orhan", Soyad = "Pamuk", Ulke = "Türkiye" };
        var yasarKemal = new Yazar { Ad = "Yaşar", Soyad = "Kemal", Ulke = "Türkiye" };
        var dostoyevski = new Yazar { Ad = "Fyodor", Soyad = "Dostoyevski", Ulke = "Rusya" };
        var orwell = new Yazar { Ad = "George", Soyad = "Orwell", Ulke = "İngiltere" };
        var zweig = new Yazar { Ad = "Stefan", Soyad = "Zweig", Ulke = "Avusturya" };
        var hawking = new Yazar { Ad = "Stephen", Soyad = "Hawking", Ulke = "İngiltere" };
        var exupery = new Yazar { Ad = "Antoine de", Soyad = "Saint-Exupéry", Ulke = "Fransa" };

        int kitapSira = 0;
        int kopyaSira = 0;

        // Kitabı, yazarıyla ve barkodlu kopyalarıyla birlikte ekler.
        void KitapEkle(string ad, Yazar yazar, Kategori kategori, Yayinevi yayinevi,
                       int sayfa, int yil, decimal bedel, int kopyaSayisi, string raf)
        {
            kitapSira++;
            var kitap = new Kitap
            {
                ISBN = $"97860500000{kitapSira:D2}",
                Ad = ad,
                Kategori = kategori,
                Yayinevi = yayinevi,
                SayfaSayisi = sayfa,
                BasimYili = yil,
                Bedel = bedel
            };
            kitap.Yazarlar.Add(yazar);

            for (int i = 1; i <= kopyaSayisi; i++)
            {
                kopyaSira++;
                kitap.Kopyalar.Add(new KitapKopyasi
                {
                    Barkod = $"KTP-{kopyaSira:D5}",
                    RafKonumu = $"{raf}-{i}"
                });
            }

            db.Kitaplar.Add(kitap);
        }

        KitapEkle("Kürk Mantolu Madonna", sabahattinAli, roman, yky, 160, 2020, 150m, 3, "A-1");
        KitapEkle("İçimizdeki Şeytan", sabahattinAli, roman, yky, 270, 2019, 160m, 2, "A-1");
        KitapEkle("Masumiyet Müzesi", orhanPamuk, roman, yky, 592, 2018, 350m, 2, "A-2");
        KitapEkle("İnce Memed 1", yasarKemal, roman, yky, 436, 2017, 300m, 2, "A-2");
        KitapEkle("Suç ve Ceza", dostoyevski, roman, isBankasi, 687, 2021, 320m, 3, "A-3");
        KitapEkle("1984", orwell, roman, can, 352, 2022, 200m, 3, "A-3");
        KitapEkle("Hayvan Çiftliği", orwell, roman, can, 152, 2022, 120m, 2, "A-4");
        KitapEkle("Satranç", zweig, roman, isBankasi, 84, 2023, 80m, 2, "A-4");
        KitapEkle("Zamanın Kısa Tarihi", hawking, bilim, isBankasi, 256, 2021, 220m, 2, "B-1");
        KitapEkle("Küçük Prens", exupery, cocuk, can, 112, 2023, 90m, 3, "C-1");
    }

    private static void OrnekUyeleriEkle(KutuphaneDbContext db)
    {
        db.Uyeler.AddRange(
            new OgrenciUye
            {
                UyeNo = "U-00001",
                Ad = "Ali",
                Soyad = "Yılmaz",
                Telefon = "05550000001",
                Eposta = "ali.yilmaz@ornek.edu.tr",
                OgrenciNo = "230101001",
                Bolum = "Bilgisayar Mühendisliği"
            },
            new OgrenciUye
            {
                UyeNo = "U-00002",
                Ad = "Zeynep",
                Soyad = "Kaya",
                Telefon = "05550000002",
                OgrenciNo = "230102015",
                Bolum = "Matematik"
            },
            new AkademisyenUye
            {
                UyeNo = "U-00003",
                Ad = "Mehmet",
                Soyad = "Demir",
                Telefon = "05550000003",
                Eposta = "mehmet.demir@ornek.edu.tr",
                Unvan = "Doç. Dr.",
                Bolum = "Bilgisayar Mühendisliği"
            },
            new DisUye
            {
                UyeNo = "U-00004",
                Ad = "Elif",
                Soyad = "Şahin",
                Telefon = "05550000004",
                Adres = "Merkez Mah. Kütüphane Sk. No: 1"
            });
    }
}