using System.Linq.Expressions;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess;

/// <summary>
/// Her tablo için ortak veri işlemleri. T yerine herhangi bir varlık sınıfı gelebilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    T? IdIleGetir(int id);
    List<T> HepsiniGetir();
    List<T> Bul(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);
    int Say(Expression<Func<T, bool>>? kosul = null);

    /// <summary>İlişkili tabloları da getirmek gibi özel sorgular için.</summary>
    IQueryable<T> Sorgu();

    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
}