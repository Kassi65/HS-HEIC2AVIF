using System;
using System.IO;
using System.Windows.Forms;

namespace HubeSoft.HEIC2AVIF
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string magick = AppInfo.MagickPath;
            if (!File.Exists(magick))
            {
                MessageBox.Show(
                    $"ImageMagick wurde nicht gefunden:\n{magick}\n\n" +
                    "Der Ordner „ImageMagick“ muss neben der Programmdatei liegen. " +
                    "Bitte das Programm neu installieren bzw. das ZIP vollständig entpacken.",
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
