using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kutuphane.DataAccess;

/// <summary>
/// Migration komutları (Add-Migration, Update-Database) çalışırken
/// EF Core'un veritabanı bağlantısını oluşturmak için kullandığı sınıf.
/// </summary>
public class TasarimZamaniDbContextFactory : IDesignTimeDbContextFactory<KutuphaneDbContext>
{
    public KutuphaneDbContext CreateDbContext(string[] args)
    {
        var secenekler = new DbContextOptionsBuilder<KutuphaneDbContext>()
            .UseSqlServer(BaglantiAyarlari.BaglantiCumlesiniOku())
            .Options;

        return new KutuphaneDbContext(secenekler);
    }
}