using Microsoft.EntityFrameworkCore;

namespace Kutuphane.DataAccess;

/// <summary>Program çalışırken veritabanı bağlamı (DbContext) oluşturur.</summary>
public static class DbBaglami
{
    private static DbContextOptions<KutuphaneDbContext>? _secenekler;

    public static KutuphaneDbContext Olustur()
    {
        _secenekler ??= new DbContextOptionsBuilder<KutuphaneDbContext>()
            .UseSqlServer(BaglantiAyarlari.BaglantiCumlesiniOku())
            .Options;

        return new KutuphaneDbContext(_secenekler);
    }
}