using System.Linq.Expressions;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.DataAccess;

/// <summary>
/// IRepository arayüzünün EF Core ile gerçekleştirimi.
/// Kaydetme (SaveChanges) iş katmanının sorumluluğundadır.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly KutuphaneDbContext Db;
    protected readonly DbSet<T> Tablo;

    public Repository(KutuphaneDbContext db)
    {
        Db = db;
        Tablo = db.Set<T>();
    }

    public T? IdIleGetir(int id) => Tablo.Find(id);

    public List<T> HepsiniGetir() => Tablo.ToList();

    public List<T> Bul(Expression<Func<T, bool>> kosul) => Tablo.Where(kosul).ToList();

    public bool VarMi(Expression<Func<T, bool>> kosul) => Tablo.Any(kosul);

    public int Say(Expression<Func<T, bool>>? kosul = null)
        => kosul is null ? Tablo.Count() : Tablo.Count(kosul);

    public IQueryable<T> Sorgu() => Tablo;

    public void Ekle(T varlik) => Tablo.Add(varlik);

    public void Guncelle(T varlik) => Tablo.Update(varlik);

    /// <summary>
    /// Pasife alınabilen kayıtlar silinmez, pasife alınır; diğerleri gerçekten silinir.
    /// </summary>
    public void Sil(T varlik)
    {
        if (varlik is IPasifeAlinabilir pasifeAlinabilir)
        {
            pasifeAlinabilir.AktifMi = false;
            Tablo.Update(varlik);
        }
        else
        {
            Tablo.Remove(varlik);
        }
    }
}