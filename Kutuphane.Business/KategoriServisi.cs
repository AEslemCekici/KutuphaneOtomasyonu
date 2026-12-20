using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class KategoriServisi : KayitServisi<Kategori>
{
    protected override IQueryable<Kategori> ListeSorgusu(IQueryable<Kategori> sorgu) =>
        sorgu.Where(k => k.AktifMi).OrderBy(k => k.Ad);

    protected override void Dogrula(Kategori kategori, KutuphaneDbContext db)
    {
        bool ayniAdVar = db.Kategoriler.Any(k => k.Ad == kategori.Ad && k.Id != kategori.Id);
        if (ayniAdVar)
            throw new IsKuraliException($"'{kategori.Ad}' adında bir kategori zaten var (pasif olabilir).");
    }

    protected override void SilmeyiKontrolEt(Kategori kategori, KutuphaneDbContext db)
    {
        if (db.Kitaplar.Any(k => k.KategoriId == kategori.Id && k.AktifMi))
            throw new IsKuraliException("Bu kategoride kayıtlı kitaplar var. Önce kitapları başka bir kategoriye taşıyın.");
    }
}