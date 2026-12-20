using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>
/// Tüm varlıklar için ortak kayıt işlemleri (listele, getir, kaydet, sil).
/// Alt sınıflar kendi kurallarını virtual metotları ezerek (override) ekler.
/// </summary>
public abstract class KayitServisi<T> : ServisTabani where T : BaseEntity
{
    public List<T> Listele() =>
        Calistir(db => ListeSorgusu(new Repository<T>(db).Sorgu()).ToList());

    public T? Getir(int id) =>
        Calistir(db => DetaySorgusu(new Repository<T>(db).Sorgu()).FirstOrDefault(x => x.Id == id));

    /// <summary>Id 0 ise yeni kayıt ekler, değilse günceller.</summary>
    public virtual void Kaydet(T varlik)
    {
        Calistir(db =>
        {
            Dogrula(varlik, db);

            var repo = new Repository<T>(db);
            if (varlik.Id == 0)
                repo.Ekle(varlik);
            else
                repo.Guncelle(varlik);

            db.SaveChanges();
        });
    }

    /// <summary>Pasife alınabilen kayıtlar pasife alınır, diğerleri silinir.</summary>
    public void Sil(int id)
    {
        Calistir(db =>
        {
            var repo = new Repository<T>(db);
            T varlik = repo.IdIleGetir(id)
                ?? throw new IsKuraliException("Kayıt bulunamadı. Daha önce silinmiş olabilir.");

            SilmeyiKontrolEt(varlik, db);
            repo.Sil(varlik);
            db.SaveChanges();
        });
    }

    // ---- Alt sınıfların değiştirebileceği noktalar ----

    /// <summary>Listede hangi kayıtların hangi sırayla görüneceği.</summary>
    protected virtual IQueryable<T> ListeSorgusu(IQueryable<T> sorgu) => sorgu;

    /// <summary>Tek kayıt getirilirken birlikte yüklenecek ilişkili bilgiler.</summary>
    protected virtual IQueryable<T> DetaySorgusu(IQueryable<T> sorgu) => sorgu;

    /// <summary>Kaydetmeden önce kontrol edilecek kurallar.</summary>
    protected virtual void Dogrula(T varlik, KutuphaneDbContext db)
    {
    }

    /// <summary>Silmeden önce kontrol edilecek kurallar.</summary>
    protected virtual void SilmeyiKontrolEt(T varlik, KutuphaneDbContext db)
    {
    }
}