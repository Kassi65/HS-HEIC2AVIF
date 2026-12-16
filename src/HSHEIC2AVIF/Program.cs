using System;
using System.IO;
using System.Windows.Forms;
using HubeSoft.Design;

namespace HubeSoft.HEIC2AVIF
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            args = Sprache.Start(args, Settings.LoadLanguage());   // /lang:… hat Vorrang vor der gespeicherten Wahl

            string magick = AppInfo.MagickPath;
            if (!File.Exists(magick))
            {
                MessageBox.Show(Texte.F("Fehler_Magick", magick), AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            // Dateien oder Ordner als Parameter werden gleich in die Liste übernommen
            using (var form = new MainForm(new Converter(magick), args))
            {
                Application.Run(form);
                return form.ExitCode;
            }
        }
    }
}
