using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class YazarServisi : KayitServisi<Yazar>
{
    protected override IQueryable<Yazar> ListeSorgusu(IQueryable<Yazar> sorgu) =>
        sorgu.Where(y => y.AktifMi).OrderBy(y => y.Ad).ThenBy(y => y.Soyad);

    protected override void SilmeyiKontrolEt(Yazar yazar, KutuphaneDbContext db)
    {
        if (db.Kitaplar.Any(k => k.AktifMi && k.Yazarlar.Any(y => y.Id == yazar.Id)))
            throw new IsKuraliException("Bu yazarın kütüphanede kayıtlı kitapları var; silinemez.");
    }
}