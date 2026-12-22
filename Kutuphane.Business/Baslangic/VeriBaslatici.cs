using Kutuphane.DataAccess;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>
/// Program açılışında veritabanını hazırlar; boş tablolara başlangıç verilerini ekler.
/// Örnek veriler tanıtım içindir: ISBN, baskı, üye ve işlem bilgileri kurgusaldır.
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

        if (!db.OduncIslemleri.Any())
        {
            OrnekIslemleriEkle(db);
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

        // Barkodlar sırayla verilir (KTP-00001 ... KTP-00024)
        KitapEkle("Kürk Mantolu Madonna", sabahattinAli, roman, yky, 160, 2020, 150m, 3, "A-1");   // 01-03
        KitapEkle("İçimizdeki Şeytan", sabahattinAli, roman, yky, 270, 2019, 160m, 2, "A-1");      // 04-05
        KitapEkle("Masumiyet Müzesi", orhanPamuk, roman, yky, 592, 2018, 350m, 2, "A-2");          // 06-07
        KitapEkle("İnce Memed 1", yasarKemal, roman, yky, 436, 2017, 300m, 2, "A-2");              // 08-09
        KitapEkle("Suç ve Ceza", dostoyevski, roman, isBankasi, 687, 2021, 320m, 3, "A-3");        // 10-12
        KitapEkle("1984", orwell, roman, can, 352, 2022, 200m, 3, "A-3");                          // 13-15
        KitapEkle("Hayvan Çiftliği", orwell, roman, can, 152, 2022, 120m, 2, "A-4");               // 16-17
        KitapEkle("Satranç", zweig, roman, isBankasi, 84, 2023, 80m, 2, "A-4");                    // 18-19
        KitapEkle("Zamanın Kısa Tarihi", hawking, bilim, isBankasi, 256, 2021, 220m, 2, "B-1");    // 20-21
        KitapEkle("Küçük Prens", exupery, cocuk, can, 112, 2023, 90m, 3, "C-1");                   // 22-24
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
            },
            new OgrenciUye
            {
                UyeNo = "U-00005",
                Ad = "Burak",
                Soyad = "Çelik",
                Telefon = "05550000005",
                OgrenciNo = "230103022",
                Bolum = "Elektrik-Elektronik Mühendisliği"
            },
            new AkademisyenUye
            {
                UyeNo = "U-00006",
                Ad = "Selin",
                Soyad = "Aydın",
                Telefon = "05550000006",
                Eposta = "selin.aydin@ornek.edu.tr",
                Unvan = "Dr. Öğr. Üyesi",
                Bolum = "Matematik"
            });
    }

    /// <summary>
    /// Son 25 güne yayılmış, kurallara uygun örnek ödünç, iade, ceza ve rezervasyon kayıtları.
    /// Ana sayfa grafiklerinin ve tanıtım senaryolarının dolu görünmesi içindir.
    /// </summary>
    private static void OrnekIslemleriEkle(KutuphaneDbContext db)
    {
        Dictionary<string, KitapKopyasi> kopyalar = db.KitapKopyalari.ToDictionary(k => k.Barkod);
        Dictionary<string, Uye> uyeler = db.Uyeler.ToDictionary(u => u.UyeNo);
        Personel gorevli = db.Personeller.First(p => p.KullaniciAdi == "gorevli");
        decimal gunlukCeza = db.Ayarlar.First().GunlukGecikmeCezasi;

        // kacGunOnce: kaç gün önce verildi. kacGunSonraIade: verildikten kaç gün sonra iade edildi (null = hâlâ ödünçte).
        void Odunc(string barkod, string uyeNo, int kacGunOnce, int? kacGunSonraIade = null, bool cezaOdendi = true)
        {
            KitapKopyasi kopya = kopyalar[barkod];
            Uye uye = uyeler[uyeNo];
            DateTime verilis = DateTime.Today.AddDays(-kacGunOnce).AddHours(10);

            var odunc = new OduncIslemi
            {
                KitapKopyasi = kopya,
                Uye = uye,
                VerenPersonel = gorevli,
                VerilisTarihi = verilis,
                SonIadeTarihi = verilis.Date.AddDays(uye.OduncSuresiGun)
            };

            if (kacGunSonraIade is int gun)
            {
                odunc.IadeTarihi = verilis.AddDays(gun).AddHours(5);
                odunc.IadeAlanPersonel = gorevli;

                int gecikme = odunc.GecikmeGunu(odunc.IadeTarihi.Value);
                if (gecikme > 0)
                {
                    db.Cezalar.Add(new Ceza
                    {
                        Uye = uye,
                        OduncIslemi = odunc,
                        Tur = CezaTuru.Gecikme,
                        Tutar = gecikme * gunlukCeza,
                        Aciklama = $"{gecikme} gün gecikme",
                        OdendiMi = cezaOdendi,
                        OdemeTarihi = cezaOdendi ? odunc.IadeTarihi : null
                    });
                }
            }
            else
            {
                kopya.Durum = KopyaDurumu.Oduncte;
            }

            db.OduncIslemleri.Add(odunc);
        }

        // --- Geçmiş (iade edilmiş) ödünçler ---
        Odunc("KTP-00010", "U-00002", 25, 18);                     // Suç ve Ceza: 3 gün gecikme, ceza ödendi
        Odunc("KTP-00004", "U-00005", 22, 17, cezaOdendi: false);  // İçimizdeki Şeytan: 2 gün gecikme, ceza ödenmedi
        Odunc("KTP-00001", "U-00001", 20, 12);                     // Kürk Mantolu Madonna
        Odunc("KTP-00002", "U-00002", 13, 7);                      // Kürk Mantolu Madonna
        Odunc("KTP-00013", "U-00003", 12, 5);                      // 1984
        Odunc("KTP-00014", "U-00005", 10, 3);                      // 1984
        Odunc("KTP-00022", "U-00004", 9, 4);                       // Küçük Prens
        Odunc("KTP-00018", "U-00006", 6, 2);                       // Satranç
        Odunc("KTP-00016", "U-00001", 5, 3);                       // Hayvan Çiftliği

        // --- Hâlâ ödünçte olanlar ---
        Odunc("KTP-00008", "U-00004", 18);   // İnce Memed: Elif, iade süresi geçmiş (gecikmede)
        Odunc("KTP-00006", "U-00003", 8);    // Masumiyet Müzesi: Mehmet
        Odunc("KTP-00007", "U-00006", 4);    // Masumiyet Müzesi: Selin (son kopya)
        Odunc("KTP-00003", "U-00002", 3);    // Kürk Mantolu Madonna: Zeynep
        Odunc("KTP-00015", "U-00001", 2);    // 1984: Ali
        Odunc("KTP-00020", "U-00003", 1);    // Zamanın Kısa Tarihi: Mehmet
        Odunc("KTP-00023", "U-00002", 0);    // Küçük Prens: Zeynep

        // --- Rezervasyon: Masumiyet Müzesi'nin iki kopyası da ödünçte, Ali sırada ---
        db.Rezervasyonlar.Add(new Rezervasyon
        {
            KitapId = kopyalar["KTP-00006"].KitapId,
            Uye = uyeler["U-00001"]
        });
    }
}