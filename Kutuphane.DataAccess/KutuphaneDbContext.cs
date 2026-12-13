using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Kutuphane.DataAccess;

/// <summary>
/// Veritabanının C# karşılığı: tablolar, ilişkiler ve kurallar burada tanımlanır.
/// </summary>
public class KutuphaneDbContext : DbContext
{
    public KutuphaneDbContext(DbContextOptions<KutuphaneDbContext> options) : base(options)
    {
    }

    // ---- Tablolar ----
    public DbSet<Uye> Uyeler => Set<Uye>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Yazar> Yazarlar => Set<Yazar>();
    public DbSet<Yayinevi> Yayinevleri => Set<Yayinevi>();
    public DbSet<Kitap> Kitaplar => Set<Kitap>();
    public DbSet<KitapKopyasi> KitapKopyalari => Set<KitapKopyasi>();
    public DbSet<OduncIslemi> OduncIslemleri => Set<OduncIslemi>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<Ceza> Cezalar => Set<Ceza>();
    public DbSet<Ayar> Ayarlar => Set<Ayar>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        UyeleriAyarla(modelBuilder);
        PersoneliAyarla(modelBuilder);
        KitapTanimlariniAyarla(modelBuilder);
        KitaplariAyarla(modelBuilder);
        IslemleriAyarla(modelBuilder);
        SistemAyariniAyarla(modelBuilder);

        // Zincirleme silmeyi kapat: bir kayıt silinince bağlı kayıtlar otomatik silinmesin.
        foreach (var iliski in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            iliski.DeleteBehavior = DeleteBehavior.Restrict;
    }

    // ---- Üyeler: 3 üye tipi tek tabloda (UyeTipi sütunu ile ayrılır) ----
    private static void UyeleriAyarla(ModelBuilder mb)
    {
        mb.Entity<Uye>(e =>
        {
            e.ToTable("Uyeler");
            e.HasDiscriminator<string>("UyeTipi")
                .HasValue<OgrenciUye>("Ogrenci")
                .HasValue<AkademisyenUye>("Akademisyen")
                .HasValue<DisUye>("DisUye");
            e.Property<string>("UyeTipi").HasMaxLength(20);

            e.Property(u => u.UyeNo).HasMaxLength(20).IsRequired();
            e.HasIndex(u => u.UyeNo).IsUnique();
            e.Property(u => u.Ad).HasMaxLength(50).IsRequired();
            e.Property(u => u.Soyad).HasMaxLength(50).IsRequired();
            e.Property(u => u.Telefon).HasMaxLength(11).IsRequired();
            e.Property(u => u.Eposta).HasMaxLength(100);
        });

        mb.Entity<OgrenciUye>(e =>
        {
            e.Property(o => o.OgrenciNo).HasMaxLength(20);
            e.Property(o => o.Bolum).HasColumnName("Bolum").HasMaxLength(100);
        });

        mb.Entity<AkademisyenUye>(e =>
        {
            e.Property(a => a.Unvan).HasMaxLength(30);
            e.Property(a => a.Bolum).HasColumnName("Bolum").HasMaxLength(100);
        });

        mb.Entity<DisUye>(e => e.Property(d => d.Adres).HasMaxLength(250));
    }

    // ---- Personel ----
    private static void PersoneliAyarla(ModelBuilder mb)
    {
        mb.Entity<Personel>(e =>
        {
            e.ToTable("Personeller");
            e.Property(p => p.KullaniciAdi).HasMaxLength(50).IsRequired();
            e.HasIndex(p => p.KullaniciAdi).IsUnique();
            e.Property(p => p.SifreHash).HasMaxLength(200).IsRequired();
            e.Property(p => p.Rol).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Ad).HasMaxLength(50).IsRequired();
            e.Property(p => p.Soyad).HasMaxLength(50).IsRequired();
            e.Property(p => p.Telefon).HasMaxLength(11).IsRequired();
            e.Property(p => p.Eposta).HasMaxLength(100);
        });
    }

    // ---- Kategori, Yazar, Yayınevi ----
    private static void KitapTanimlariniAyarla(ModelBuilder mb)
    {
        mb.Entity<Kategori>(e =>
        {
            e.ToTable("Kategoriler");
            e.Property(k => k.Ad).HasMaxLength(100).IsRequired();
            e.HasIndex(k => k.Ad).IsUnique();
            e.Property(k => k.Aciklama).HasMaxLength(500);
        });

        mb.Entity<Yazar>(e =>
        {
            e.ToTable("Yazarlar");
            e.Property(y => y.Ad).HasMaxLength(100).IsRequired();
            e.Property(y => y.Soyad).HasMaxLength(100);
            e.Property(y => y.Ulke).HasMaxLength(60);
        });

        mb.Entity<Yayinevi>(e =>
        {
            e.ToTable("Yayinevleri");
            e.Property(y => y.Ad).HasMaxLength(150).IsRequired();
            e.HasIndex(y => y.Ad).IsUnique();
            e.Property(y => y.Sehir).HasMaxLength(60);
        });
    }

    // ---- Kitaplar ve kopyalar ----
    private static void KitaplariAyarla(ModelBuilder mb)
    {
        mb.Entity<Kitap>(e =>
        {
            e.ToTable("Kitaplar");
            e.Property(k => k.ISBN).HasMaxLength(13).IsRequired();
            e.HasIndex(k => k.ISBN).IsUnique();
            e.Property(k => k.Ad).HasMaxLength(250).IsRequired();
            e.Property(k => k.Dil).HasMaxLength(30);
            e.Property(k => k.Aciklama).HasMaxLength(2000);
            e.Property(k => k.Bedel).HasPrecision(10, 2);

            e.HasOne(k => k.Kategori).WithMany(c => c.Kitaplar).HasForeignKey(k => k.KategoriId);
            e.HasOne(k => k.Yayinevi).WithMany(y => y.Kitaplar).HasForeignKey(k => k.YayineviId);

            // Çoka-çok: bir kitabın birden çok yazarı, bir yazarın birden çok kitabı olabilir.
            e.HasMany(k => k.Yazarlar).WithMany(y => y.Kitaplar)
                .UsingEntity(ara => ara.ToTable("KitapYazarlar"));
        });

        mb.Entity<KitapKopyasi>(e =>
        {
            e.ToTable("KitapKopyalari");
            e.Property(k => k.Barkod).HasMaxLength(20).IsRequired();
            e.HasIndex(k => k.Barkod).IsUnique();
            e.Property(k => k.RafKonumu).HasMaxLength(20);
            e.Property(k => k.Durum).HasConversion<string>().HasMaxLength(20);
            e.HasOne(k => k.Kitap).WithMany(t => t.Kopyalar).HasForeignKey(k => k.KitapId);
        });
    }

    // ---- Ödünç, rezervasyon, ceza ----
    private static void IslemleriAyarla(ModelBuilder mb)
    {
        mb.Entity<OduncIslemi>(e =>
        {
            e.ToTable("OduncIslemleri");
            e.HasOne(o => o.KitapKopyasi).WithMany(k => k.OduncIslemleri).HasForeignKey(o => o.KitapKopyasiId);
            e.HasOne(o => o.Uye).WithMany(u => u.OduncIslemleri).HasForeignKey(o => o.UyeId);
            e.HasOne(o => o.VerenPersonel).WithMany().HasForeignKey(o => o.VerenPersonelId);
            e.HasOne(o => o.IadeAlanPersonel).WithMany().HasForeignKey(o => o.IadeAlanPersonelId);
        });

        mb.Entity<Rezervasyon>(e =>
        {
            e.ToTable("Rezervasyonlar");
            e.Property(r => r.Durum).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.Kitap).WithMany(k => k.Rezervasyonlar).HasForeignKey(r => r.KitapId);
            e.HasOne(r => r.Uye).WithMany(u => u.Rezervasyonlar).HasForeignKey(r => r.UyeId);
            e.HasOne(r => r.AyrilanKopya).WithMany().HasForeignKey(r => r.AyrilanKopyaId);
        });

        mb.Entity<Ceza>(e =>
        {
            e.ToTable("Cezalar");
            e.Property(c => c.Tur).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Tutar).HasPrecision(10, 2);
            e.Property(c => c.Aciklama).HasMaxLength(500);
            e.HasOne(c => c.Uye).WithMany(u => u.Cezalar).HasForeignKey(c => c.UyeId);
            e.HasOne(c => c.OduncIslemi).WithMany().HasForeignKey(c => c.OduncIslemiId);
        });
    }

    // ---- Sistem ayarları: başlangıçta tek satır eklenir ----
    private static void SistemAyariniAyarla(ModelBuilder mb)
    {
        mb.Entity<Ayar>(e =>
        {
            e.ToTable("Ayarlar");
            e.Property(a => a.GunlukGecikmeCezasi).HasPrecision(10, 2);
            e.HasData(new Ayar
            {
                Id = 1,
                KayitTarihi = new DateTime(2026, 1, 1),
                GunlukGecikmeCezasi = 5m,
                RezervasyonBeklemeGun = 3,
                BekleyenVarkenUzatmaGun = 7
            });
        });
    }

    // ---- Kayıt ve güncelleme tarihlerini otomatik doldur ----
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        TarihleriDoldur();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        TarihleriDoldur();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void TarihleriDoldur()
    {
        foreach (var kayit in ChangeTracker.Entries<BaseEntity>())
        {
            if (kayit.State == EntityState.Added)
                kayit.Entity.KayitTarihi = DateTime.Now;
            else if (kayit.State == EntityState.Modified)
                kayit.Entity.GuncellemeTarihi = DateTime.Now;
        }
    }
}