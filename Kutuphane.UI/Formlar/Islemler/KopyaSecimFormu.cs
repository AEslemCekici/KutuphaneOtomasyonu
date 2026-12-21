using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Ödünç verilebilecek kopyalar arasından seçim yapılan pencere.</summary>
public class KopyaSecimFormu : XtraForm
{
    /// <summary>Seçim listesinde gösterilen satır.</summary>
    public record KopyaSecimSatiri(string Barkod, string KitapAdi, string Yazarlar, string? RafKonumu, string Durum);

    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public string? SecilenBarkod { get; private set; }

    public KopyaSecimFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Kopya Seç (seçmek için çift tıklayın)";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(720, 450);
        MinimizeBox = false;
        ShowInTaskbar = false;

        _gorunum = new GridView(_liste);
        _liste.MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.FindNullPrompt = "Kitap adı, yazar veya barkod ile arayın...";
        _gorunum.RowClick += (s, e) =>
        {
            if (e.Clicks == 2)
                Sec();
        };

        Controls.Add(_liste);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _liste.DataSource = new KitapServisi().Listele()
                .SelectMany(kitap => kitap.Kopyalar
                    .Where(k => k.Durum is KopyaDurumu.Rafta or KopyaDurumu.Ayrildi)
                    .Select(k => new KopyaSecimSatiri(
                        k.Barkod,
                        kitap.Ad,
                        kitap.YazarlarMetni,
                        k.RafKonumu,
                        k.Durum == KopyaDurumu.Rafta ? "Rafta" : "Ayrıldı")))
                .OrderBy(s => s.KitapAdi)
                .ThenBy(s => s.Barkod)
                .ToList();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void Sec()
    {
        if (_gorunum.GetFocusedRow() is not KopyaSecimSatiri satir)
            return;

        SecilenBarkod = satir.Barkod;
        DialogResult = DialogResult.OK;
        Close();
    }
}