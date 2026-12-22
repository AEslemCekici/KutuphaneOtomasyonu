using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace Kutuphane.UI;

/// <summary>
/// DevExpress bileşenlerinin İngilizce hazır yazılarını Türkçeleştirir.
/// Burada olmayan yazılar için ata sınıfın orijinal metni kullanılır.
/// </summary>
public static class TurkceYerellestirme
{
    public static void Uygula()
    {
        Localizer.Active = new TurkceEditorYazilari();
        GridLocalizer.Active = new TurkceListeYazilari();
    }

    /// <summary>Mesaj pencereleri ve tarih kutuları.</summary>
    private sealed class TurkceEditorYazilari : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }

    /// <summary>Listeler: arama kutusu ve sütun başlığı menüsü.</summary>
    private sealed class TurkceListeYazilari : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.FindControlFindButton => "Bul",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.MenuColumnSortAscending => "Artan Sırala",
            GridStringId.MenuColumnSortDescending => "Azalan Sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı Kaldır",
            GridStringId.MenuColumnGroup => "Bu Sütuna Göre Grupla",
            GridStringId.MenuColumnBestFit => "En Uygun Genişlik",
            GridStringId.MenuColumnBestFitAllColumns => "Tüm Sütunlar İçin En Uygun Genişlik",
            GridStringId.MenuColumnFilterEditor => "Filtre Düzenleyici",
            _ => base.GetLocalizedString(id)
        };
    }
}