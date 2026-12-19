using DevExpress.XtraEditors;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Programdaki tüm kullanıcı mesajlarını tek tip gösterir.</summary>
public static class Mesaj
{
    public static void Bilgi(string metin) =>
        XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin) =>
        XtraMessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Hata(string metin) =>
        XtraMessageBox.Show(metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Onay(string metin) =>
        XtraMessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Kural hatalarını uyarı, diğerlerini hata olarak gösterir.</summary>
    public static void HataGoster(Exception ex)
    {
        if (ex is IsKuraliException)
            Uyari(ex.Message);
        else
            Hata("Beklenmeyen bir hata oluştu:\n" + ex.Message);
    }
}