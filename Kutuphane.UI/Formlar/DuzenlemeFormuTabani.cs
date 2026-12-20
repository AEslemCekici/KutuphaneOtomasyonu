using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>
/// Ekleme/düzenleme pencerelerinin ortak atası: alan yerleşimi,
/// Kaydet/İptal düğmeleri ve hata yönetimi burada bir kez yazılır.
/// </summary>
public abstract class DuzenlemeFormuTabani<T> : XtraForm where T : BaseEntity
{
    private readonly KayitServisi<T> _servis;
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
    private readonly SimpleButton _btnIptal = new() { Text = "İptal" };

    protected T Kayit { get; set; }
    protected LayoutControl Yerlesim { get; } = new() { Dock = DockStyle.Fill };
    protected bool YeniKayitMi => Kayit.Id == 0;

    protected DuzenlemeFormuTabani(T kayit, KayitServisi<T> servis, string kayitTuru)
    {
        Kayit = kayit;
        _servis = servis;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = YeniKayitMi ? $"Yeni {kayitTuru}" : $"{kayitTuru} Düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 240);

        Controls.Add(Yerlesim);

        _btnKaydet.Click += Kaydet_Click;
        _btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        CancelButton = _btnIptal;   // Esc tuşu
    }

    // ---- Alt sınıfların yazacağı kısımlar ----

    /// <summary>Pencereye giriş alanlarını ekler.</summary>
    protected abstract void AlanlariOlustur();

    /// <summary>Kaydın bilgilerini alanlara yazar.</summary>
    protected abstract void KayittanDoldur();

    /// <summary>Alanlardaki bilgileri kayda aktarır (doğrulama burada çalışır).</summary>
    protected abstract void KaydaAktar();

    // ---- Ortak davranış ----

    protected override void OnLoad(EventArgs e)
    {
        Yerlesim.BeginUpdate();
        AlanlariOlustur();
        DugmeleriEkle();
        Yerlesim.EndUpdate();

        base.OnLoad(e);
        KayittanDoldur();
    }

    protected TextEdit MetinAlani(string baslik, int azamiUzunluk)
    {
        var kutu = new TextEdit();
        kutu.Properties.MaxLength = azamiUzunluk;
        Yerlesim.Root.AddItem(baslik, kutu);
        return kutu;
    }

    protected MemoEdit CokSatirliAlan(string baslik, int azamiUzunluk, int yukseklik = 80)
    {
        var kutu = new MemoEdit();
        kutu.Properties.MaxLength = azamiUzunluk;
        LayoutControlItem oge = Yerlesim.Root.AddItem(baslik, kutu);
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(100, yukseklik);
        oge.MaxSize = new Size(0, yukseklik);
        return kutu;
    }

    /// <summary>Boş metni null'a çevirir (isteğe bağlı alanlar için).</summary>
    protected static string? BossaNull(string? metin) =>
        string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    private void DugmeleriEkle()
    {
        var bosluk = new EmptySpaceItem();
        Yerlesim.Root.AddItem(bosluk);

        LayoutControlItem kaydet = Yerlesim.Root.AddItem(string.Empty, _btnKaydet, bosluk, InsertType.Right);
        LayoutControlItem iptal = Yerlesim.Root.AddItem(string.Empty, _btnIptal, kaydet, InsertType.Right);

        foreach (LayoutControlItem oge in new[] { kaydet, iptal })
        {
            oge.TextVisible = false;
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(90, 32);
            oge.MaxSize = new Size(90, 32);
        }
    }

    private void Kaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            KaydaAktar();           // Kayıttaki doğrulamalar (ör. "Ad boş bırakılamaz.")
            _servis.Kaydet(Kayit);  // Servisteki kurallar (ör. "Bu adda kategori zaten var.")
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}