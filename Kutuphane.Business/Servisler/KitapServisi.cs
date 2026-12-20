using Kutuphane.DataAccess;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

public class KitapServisi : KayitServisi<Kitap>
{
    protected override IQueryable<Kitap> ListeSorgusu(IQueryable<Kitap> sorgu) =>
        sorgu.Where(k => k.AktifMi)
             .Include(k => k.Kategori)
             .Include(k => k.Yayinevi)
             .Include(k => k.Yazarlar)
             .Include(k => k.Kopyalar)
             .AsSplitQuery()
             .OrderBy(k => k.Ad);

    protected override IQueryable<Kitap> DetaySorgusu(IQueryable<Kitap> sorgu) =>
        sorgu.Include(k => k.Yazarlar);

    /// <summary>
    /// Kitabı yazar listesiyle birlikte kaydeder. Çoka-çok ilişki olduğu için
    /// yazarlar veritabanından alınıp kitaba yeniden bağlanır.
    /// </summary>
    public override void Kaydet(Kitap kitap)
    {
        Calistir(db =>
        {
            Dogrula(kitap, db);

            List<int> yazarIdleri = kitap.Yazarlar.Select(y => y.Id).Distinct().ToList();
            List<Yazar> yazarlar = db.Yazarlar.Where(y => yazarIdleri.Contains(y.Id)).ToList();

            if (kitap.Id == 0)
            {
                kitap.Yazarlar = yazarlar;
                db.Kitaplar.Add(kitap);
            }
            else
            {
                Kitap mevcut = db.Kitaplar.Include(k => k.Yazarlar).FirstOrDefault(k => k.Id == kitap.Id)
                    ?? throw new IsKuraliException("Kitap bulunamadı. Daha önce silinmiş olabilir.");

                db.Entry(mevcut).CurrentValues.SetValues(kitap);
                mevcut.Yazarlar.Clear();
                foreach (Yazar yazar in yazarlar)
                    mevcut.Yazarlar.Add(yazar);
            }

            db.SaveChanges();
        });
    }

    protected override void Dogrula(Kitap kitap, KutuphaneDbContext db)
    {
        if (kitap.KategoriId <= 0)
            throw new IsKuraliException("Lütfen bir kategori seçin.");
        if (kitap.YayineviId <= 0)
            throw new IsKuraliException("Lütfen bir yayınevi seçin.");
        if (!kitap.Yazarlar.Any())
            throw new IsKuraliException("Lütfen en az bir yazar seçin.");
        if (db.Kitaplar.Any(k => k.ISBN == kitap.ISBN && k.Id != kitap.Id))
            throw new IsKuraliException($"{kitap.ISBN} ISBN numaralı bir kitap zaten kayıtlı.");
    }

    protected override void SilmeyiKontrolEt(Kitap kitap, KutuphaneDbContext db)
    {
        if (db.KitapKopyalari.Any(k => k.KitapId == kitap.Id && k.Durum == KopyaDurumu.Oduncte))
            throw new IsKuraliException("Bu kitabın ödünçte olan kopyaları var. Önce kopyaların iade edilmesi gerekir.");
    }
}