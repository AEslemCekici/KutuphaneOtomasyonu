using Kutuphane.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>
/// Tüm servislerin atası: veritabanı bağlantısını yönetir ve
/// teknik hataları kullanıcıya gösterilebilir hatalara çevirir.
/// </summary>
public abstract class ServisTabani
{
    protected TSonuc Calistir<TSonuc>(Func<KutuphaneDbContext, TSonuc> islem)
    {
        try
        {
            using KutuphaneDbContext db = DbBaglami.Olustur();
            return islem(db);
        }
        catch (IsKuraliException)
        {
            throw; // Zaten anlaşılır bir hata; olduğu gibi iletilir.
        }
        catch (ArgumentException ex)
        {
            // Varlık sınıflarındaki doğrulama hataları (ör. "Ad boş bırakılamaz.")
            throw new IsKuraliException(ex.Message, ex);
        }
        catch (DbUpdateException ex)
        {
            throw new IsKuraliException(
                "Kayıt veritabanına kaydedilemedi. Aynı bilgilere sahip başka bir kayıt olabilir.", ex);
        }
    }

    protected void Calistir(Action<KutuphaneDbContext> islem)
    {
        Calistir(db =>
        {
            islem(db);
            return true;
        });
    }
}