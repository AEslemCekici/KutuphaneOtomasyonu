namespace Kutuphane.Entities;

/// <summary>Bir kopyanın bir üyeye ödünç verilmesi ve iadesi.</summary>
public class OduncIslemi : BaseEntity
{
    public int KitapKopyasiId { get; set; }
    public KitapKopyasi KitapKopyasi { get; set; } = null!;

    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    /// <summary>Kitabı veren personel.</summary>
    public int VerenPersonelId { get; set; }
    public Personel VerenPersonel { get; set; } = null!;

    /// <summary>İadeyi alan personel (iade edilmediyse boş).</summary>
    public int? IadeAlanPersonelId { get; set; }
    public Personel? IadeAlanPersonel { get; set; }

    public DateTime VerilisTarihi { get; set; } = DateTime.Now;
    public DateTime SonIadeTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }
    public int UzatmaSayisi { get; set; }

    public bool IadeEdildiMi => IadeTarihi.HasValue;

    /// <summary>Verilen tarihe göre kaç gün geciktiğini hesaplar.</summary>
    public int GecikmeGunu(DateTime tarih)
    {
        DateTime bitis = IadeTarihi ?? tarih;
        int fark = (bitis.Date - SonIadeTarihi.Date).Days;
        return fark > 0 ? fark : 0;
    }

    public bool GeciktiMi(DateTime tarih) => GecikmeGunu(tarih) > 0;
}