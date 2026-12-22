using DevExpress.LookAndFeel;
using Kutuphane.Business;

namespace Kutuphane.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Görünüm: Windows 11 tarzı modern açık tema
            UserLookAndFeel.Default.SetSkinStyle("WXI");
            TurkceYerellestirme.Uygula();

            // Yakalanmayan hatalarda program çökmesin, kullanıcıya mesaj gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Mesaj.HataGoster(e.Exception);

            // Veritabanını hazırla
            try
            {
                VeriBaslatici.Baslat();
            }
            catch (Exception ex)
            {
                Mesaj.Hata("Veritabanına bağlanılamadı. Program kapatılacak.\n\n" + ex.Message);
                return;
            }

            // Giriş → Ana form → ("Çıkış Yap" denirse) tekrar giriş
            while (true)
            {
                using (var girisFormu = new GirisFormu())
                {
                    if (girisFormu.ShowDialog() != DialogResult.OK)
                        return;
                }

                var anaForm = new AnaForm();
                Application.Run(anaForm);

                if (!anaForm.OturumKapatildi)
                    return;
            }
        }
    }
}