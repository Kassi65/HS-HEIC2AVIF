using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace HubeSoft.HEIC2AVIF
{
    /// <summary>Programmangaben aus den Assembly-Attributen (gepflegt in src\Directory.Build.props) und Datenordner.</summary>
    internal static class AppInfo
    {
        /// <summary>Muss zu &lt;AssemblyName&gt; in der .csproj passen.</summary>
        public const string Name = "HS-HEIC2AVIF";

        /// <summary>Kurzbeschreibung für Kopfbereich und Über-Dialog.</summary>
        public const string Description = "HEIC-, JPG- und PNG-Fotos in AVIF für das Web umwandeln";

        /// <summary>Webseite des Herstellers (auch im Installer als AppPublisherURL eingetragen).</summary>
        public const string Website = "https://hubesoft.de";

        private static readonly Assembly Self = typeof(AppInfo).Assembly;

        public static string Version =>
            Self.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? Self.GetName().Version.ToString(3);

        public static string Copyright =>
            Self.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? "";

        /// <summary>Mitgeliefertes portables ImageMagick: &lt;exe-Ordner&gt;\ImageMagick\magick.exe.</summary>
        public static string MagickPath => Path.Combine(
            Path.GetDirectoryName(Self.Location) ?? "", "ImageMagick", "magick.exe");

        public static string ImageMagickVersion(string magickPath)
        {
            try { return FileVersionInfo.GetVersionInfo(magickPath).ProductVersion ?? "?"; }
            catch { return "?"; }
        }

        /// <summary>%APPDATA%\HubeSoft\&lt;Name&gt; – Einstellungen.</summary>
        public static string DataFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HubeSoft", Name);
    }
}
