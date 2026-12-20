using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class YayineviServisi : KayitServisi<Yayinevi>
{
    protected override IQueryable<Yayinevi> ListeSorgusu(IQueryable<Yayinevi> sorgu) =>
        sorgu.Where(y => y.AktifMi).OrderBy(y => y.Ad);

    protected override void Dogrula(Yayinevi yayinevi, KutuphaneDbContext db)
    {
        bool ayniAdVar = db.Yayinevleri.Any(y => y.Ad == yayinevi.Ad && y.Id != yayinevi.Id);
        if (ayniAdVar)
            throw new IsKuraliException($"'{yayinevi.Ad}' adında bir yayınevi zaten var (pasif olabilir).");
    }

    protected override void SilmeyiKontrolEt(Yayinevi yayinevi, KutuphaneDbContext db)
    {
        if (db.Kitaplar.Any(k => k.YayineviId == yayinevi.Id && k.AktifMi))
            throw new IsKuraliException("Bu yayınevine ait kayıtlı kitaplar var; silinemez.");
    }
}