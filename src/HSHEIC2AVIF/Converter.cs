using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace HubeSoft.HEIC2AVIF
{
    /// <summary>Einstellungen für eine Umwandlung.</summary>
    internal sealed class ConvertOptions
    {
        /// <summary>AVIF-Qualität für ImageMagick (-quality 1–100).</summary>
        public int Quality { get; set; } = 80;

        /// <summary>Höchstlänge der langen Kante in Pixeln; 0 = Originalgröße. Es wird nur verkleinert.</summary>
        public int MaxEdge { get; set; }

        /// <summary>EXIF- und XMP-Daten (GPS, Kamera, Aufnahmedatum) entfernen; das Farbprofil bleibt.</summary>
        public bool StripMetadata { get; set; }
    }

    /// <summary>Wandelt einzelne Bilddateien (HEIC/HEIF, JPG, PNG) mit dem mitgelieferten magick.exe in AVIF um.</summary>
    internal sealed class Converter
    {
        /// <summary>Geschwindigkeit des AV1-Encoders (0 = langsam/klein … 9 = schnell). 8 ist rund doppelt so
        /// schnell wie 6 bei kaum größeren Dateien (gemessen an einem 18-MP-iPhone-Foto: 4,7 s statt 10 s).</summary>
        public const int EncoderSpeed = 8;

        public Converter(string magickPath)
        {
            MagickPath = magickPath;
        }

        public string MagickPath { get; }

        /// <summary>Argumente für magick.exe (auch Vorbild für HEIC2AVIF_loc.ps1 – Änderungen dort nachziehen).</summary>
        public static string BuildArguments(string source, string tmpTarget, ConvertOptions o)
        {
            var sb = new StringBuilder();
            // [0]          nur das Hauptbild (HEICs können weitere Bilder enthalten → sonst -0/-1-Dateien)
            // -auto-orient Pixel richtig drehen; EXIF-Orientation wird passend auf 1 gesetzt
            sb.Append($"\"{source}[0]\" -auto-orient");
            // „>“ = nur verkleinern, nie vergrößern; Seitenverhältnis bleibt
            if (o.MaxEdge > 0) sb.Append($" -resize \"{o.MaxEdge}x{o.MaxEdge}>\"");
            // alle Profile außer ICC entfernen: EXIF/XMP (GPS, Kamera) weg, Farben (z. B. Display P3) bleiben richtig
            if (o.StripMetadata) sb.Append(" +profile \"!icc,*\"");
            sb.Append($" -quality {o.Quality} -define heic:speed={EncoderSpeed} \"avif:{tmpTarget}\"");
            return sb.ToString();
        }

        /// <summary>
        /// Wandelt <paramref name="source"/> nach <paramref name="target"/> um.
        /// Rückgabe: null bei Erfolg, sonst Fehlertext. Bei Abbruch: OperationCanceledException.
        /// </summary>
        public async Task<string> ConvertAsync(string source, string target, ConvertOptions options, CancellationToken ct)
        {
            // Erst temporär schreiben, damit Abbrüche keine halben AVIFs hinterlassen,
            // die beim nächsten Lauf fälschlich als „existiert bereits“ übersprungen würden.
            string tmp = target + ".part";

            var psi = new ProcessStartInfo
            {
                FileName = MagickPath,
                Arguments = BuildArguments(source, tmp, options),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                StandardErrorEncoding = Encoding.UTF8,
                StandardOutputEncoding = Encoding.UTF8,
            };
            psi.EnvironmentVariables["MAGICK_HOME"] = Path.GetDirectoryName(MagickPath);

            int exitCode;
            string stderr;
            using (var p = new Process { StartInfo = psi, EnableRaisingEvents = true })
            {
                var exited = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                p.Exited += (s, e) => exited.TrySetResult(true);
                p.Start();
                Task<string> errTask = p.StandardError.ReadToEndAsync();
                Task<string> outTask = p.StandardOutput.ReadToEndAsync();

                using (ct.Register(() => { try { if (!p.HasExited) p.Kill(); } catch { /* bereits beendet */ } }))
                {
                    await exited.Task.ConfigureAwait(false);
                }
                p.WaitForExit();
                stderr = await errTask.ConfigureAwait(false);
                await outTask.ConfigureAwait(false);
                exitCode = p.ExitCode;
            }

            if (ct.IsCancellationRequested)
            {
                TryDelete(tmp);
                throw new OperationCanceledException(ct);
            }
            if (exitCode != 0 || !File.Exists(tmp))
            {
                TryDelete(tmp);
                string msg = Regex.Replace(stderr ?? "", @"\s+", " ").Trim();
                return msg.Length > 0 ? msg : Texte.F("Fehler_Exitcode", exitCode);
            }

            if (File.Exists(target)) File.Delete(target);
            File.Move(tmp, target);

            // Zeitstempel des Originals übernehmen (wichtig für die Sortierung in Fotoprogrammen)
            var orig = new FileInfo(source);
            File.SetCreationTime(target, orig.CreationTime);
            File.SetLastWriteTime(target, orig.LastWriteTime);
            return null;
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { /* egal */ }
        }
    }
}
