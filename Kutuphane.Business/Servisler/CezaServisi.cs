using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>Ceza listeleme, tahsil etme ve (yönetici için) kaldırma.</summary>
public class CezaServisi : ServisTabani
{
    public List<CezaSatiri> Listele(bool sadeceOdenmemisler) =>
        Calistir(db =>
        {
            IQueryable<Ceza> sorgu = db.Cezalar
                .Include(c => c.Uye)
                .Include(c => c.OduncIslemi!)
                    .ThenInclude(o => o.KitapKopyasi)
                        .ThenInclude(k => k.Kitap);

            if (sadeceOdenmemisler)
                sorgu = sorgu.Where(c => !c.OdendiMi);

            return sorgu
                .OrderByDescending(c => c.KayitTarihi)
                .AsEnumerable()
                .Select(c => new CezaSatiri(
                    c.Id,
                    c.Uye.UyeNo,
                    c.Uye.AdSoyad,
                    TurAdi(c.Tur),
                    c.OduncIslemi?.KitapKopyasi.Kitap.Ad,
                    c.Tutar,
                    c.Aciklama,
                    c.KayitTarihi,
                    c.OdendiMi,
                    c.OdemeTarihi))
                .ToList();
        });

    /// <summary>Cezayı ödendi olarak işaretler.</summary>
    public void TahsilEt(int cezaId)
    {
        Calistir(db =>
        {
            Ceza ceza = db.Cezalar.Find(cezaId) ?? throw new IsKuraliException("Ceza bulunamadı.");
            if (ceza.OdendiMi)
                throw new IsKuraliException("Bu ceza zaten tahsil edilmiş.");

            ceza.OdendiMi = true;
            ceza.OdemeTarihi = DateTime.Now;
            db.SaveChanges();
        });
    }

    /// <summary>Hatalı yazılmış bir cezayı kaldırır. Yalnızca yönetici yapabilir.</summary>
    public void Kaldir(int cezaId)
    {
        if (!Oturum.YoneticiMi)
            throw new IsKuraliException("Cezayı yalnızca yönetici kaldırabilir.");

        Calistir(db =>
        {
            Ceza ceza = db.Cezalar.Find(cezaId) ?? throw new IsKuraliException("Ceza bulunamadı.");
            if (ceza.OdendiMi)
                throw new IsKuraliException("Tahsil edilmiş ceza kaldırılamaz.");

            db.Cezalar.Remove(ceza);
            db.SaveChanges();
        });
    }

    private static string TurAdi(CezaTuru tur) => tur switch
    {
        CezaTuru.Gecikme => "Gecikme",
        CezaTuru.Kayip => "Kayıp",
        CezaTuru.Hasar => "Hasar",
        _ => tur.ToString()
    };
}