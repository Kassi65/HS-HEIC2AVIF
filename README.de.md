[English](README.md) · **Deutsch** · [Español](README.es.md) · [Français](README.fr.md)

# HS-HEIC2AVIF

HEIC/HEIF-Fotos (z. B. vom iPhone) sowie JPG- und PNG-Bilder unter Windows in **AVIF** umwandeln – per Drag & Drop und lokal, ohne Upload. AVIF wird von allen großen Browsern angezeigt und ist damit das passende Format für Webseiten: Bei gleicher Bildqualität sind die Dateien deutlich kleiner als JPG. Auf Wunsch verkleinert das Programm die Bilder dabei und entfernt GPS- und Kameradaten. Ein portables ImageMagick ist enthalten; es muss nichts weiter installiert werden.

<p>
  <img src="docs/screenshot-de-hell.png" alt="HS-HEIC2AVIF in heller Darstellung" width="49%">
  <img src="docs/screenshot-de-dunkel.png" alt="HS-HEIC2AVIF in dunkler Darstellung" width="49%">
</p>

## Funktionen

- HEIC-, HEIF-, JPG- und PNG-Dateien oder ganze Ordner (samt Unterordnern) ins Fenster ziehen und umwandeln
- AVIF-Qualität in vier verständlichen Stufen; „Sehr hoch“ entspricht etwa einem JPG mit Qualität 92 bei rund 40–60 % weniger Dateigröße
- Maximale Bildgröße für das Web wählbar (lange Kante 3840, 2560, 1920 oder 1280 Pixel) – es wird nur verkleinert
- Metadaten (GPS, Kamera, Aufnahmedatum) wahlweise entfernen; das Farbprofil bleibt, damit die Farben im Browser stimmen
- Ohne diese Option bleiben EXIF-, XMP- und Farbprofildaten erhalten; Hochkant-Fotos werden richtig gedreht
- Liste und Statuszeile zeigen, wie viel kleiner die Dateien geworden sind
- AVIF erhält Erstell- und Änderungsdatum des Originals; Ausgabe in den Ordner des Originals oder einen frei wählbaren Ordner
- Vorhandene AVIFs werden übersprungen; Abbruch jederzeit ohne halbe Dateien
- Helle und dunkle Darstellung (folgt standardmäßig Windows), Windows-Kontrastdesigns
- Barrierearm: Mindestkontrast nach WCAG 2.1 AA, Schrift folgt der Windows-Textgröße, vollständig per Tastatur bedienbar, Statusmeldungen für Screenreader
- Oberfläche und Installationsprogramm in Deutsch, Englisch, Spanisch und Französisch – nach der Windows-Sprache, jederzeit umschaltbar
- Kommandozeilen-Skript `HEIC2AVIF_loc.ps1` für die Umwandlung ganzer Ordner ohne Oberfläche

## Download und Installation

Voraussetzung: Windows 10 oder 11 (64 Bit). Das benötigte .NET Framework 4.8 ist in Windows enthalten.

Unter [**Releases**](https://github.com/Kassi65/HS-HEIC2AVIF/releases/latest) gibt es:

| Datei | Beschreibung |
|---|---|
| `HS-HEIC2AVIF_Setup.exe` | Installationsprogramm (empfohlen). Installiert ohne Administratorrechte für den aktuellen Benutzer, wahlweise (mit Adminrechten) für alle Benutzer; Startmenü-Eintrag, Deinstallation über *Einstellungen › Apps*. |
| `HS-HEIC2AVIF.zip` | Portable Version: entpacken und `HS-HEIC2AVIF.exe` starten. Der Ordner `ImageMagick` muss daneben liegen bleiben. |

> **Hinweis zu SmartScreen:** Programm und Setup sind nicht digital signiert. Windows meldet beim ersten Start daher eventuell „Der Computer wurde durch Windows geschützt“. Starten über *Weitere Informationen › Trotzdem ausführen*.

## Bedienung

1. Fotos oder Ordner ins Fenster ziehen (oder auf die Ablagefläche klicken).
2. Speicherort wählen – Standard ist der Ordner des Originals.
3. Optional AVIF-Qualität, maximale Größe, „vorhandene AVIFs überschreiben“ und „Metadaten entfernen“ einstellen.
4. **In AVIF umwandeln** klicken.

| Stufe | Dateigröße* | Einsatz |
|---|---|---|
| Niedrig | ca. 2/5 | kleinste Dateien, Verluste bei genauem Hinsehen |
| Mittel | ca. 3/5 | Webseiten und E-Mail |
| Hoch | ca. 4/5 | kaum sichtbarer Unterschied |
| Sehr hoch | 100 % | kein sichtbarer Unterschied zum Original (Standard) |

\* bezogen auf „Sehr hoch“, gemessen an einem 18-MP-iPhone-Foto

Aus HEIC-Fotos entstehen ähnlich große AVIF-Dateien – beide Formate komprimieren ähnlich gut, der Gewinn ist hier die Browser-Unterstützung. Aus JPG und PNG entstehen deutlich kleinere Dateien; mit „Maximale Größe“ schrumpfen Handyfotos für das Web meist um über 90 %.

Kommandozeile (ein Ordner, mit Log-Datei):

```powershell
.\HEIC2AVIF_loc.ps1 -Source 'D:\Webseite\bilder' -Recurse -MaxEdge 1920 -StripMetadata
```

Weitere Hinweise stehen in der [ReadMe.de.txt](ReadMe.de.txt), die auch dem Programm beiliegt.

## Selbst bauen

Benötigt: ein aktuelles [.NET SDK](https://dotnet.microsoft.com/download) (getestet mit .NET 10) und für das Setup [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1             # Programm, ZIP und Setup → dist\
.\build.ps1 -OhneSetup  # ohne Inno Setup
```

Das Skript lädt beim ersten Lauf das portable ImageMagick von GitHub (Prüfung per SHA256), baut die App und erzeugt in `dist\` den Programmordner, das ZIP und das Setup. Die Version wird nur in `src\Directory.Build.props` gepflegt.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Programmdateien und Setup werden von GitHub Actions aus diesem Repository gebaut ([release.yml](.github/workflows/release.yml)) und über SignPath signiert; jede Signierung wird von Hand freigegeben.

Datenschutz: Das Programm überträgt keine Daten an andere Systeme im Netzwerk, außer der Benutzer oder die Person, die es installiert oder bedient, verlangt das ausdrücklich. (Original: „This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.“)

## Lizenz

HS-HEIC2AVIF steht unter der [MIT-Lizenz](LICENSE.txt) – © 2026 [HubeSoft](https://hubesoft.de).

Die Pakete enthalten unverändert das portable [ImageMagick](https://imagemagick.org) 7.1.2-36 ([ImageMagick-Lizenz](https://imagemagick.org/license/)). `magick.exe` enthält fest eingebundene Bibliotheken unter eigenen Lizenzen, u. a. libheif und libde265 (LGPL), aom (BSD) sowie cairo (MPL); vollständige Liste, Lizenztexte und Quellen in `ImageMagick\NOTICE.txt` im Paket. HS-HEIC2AVIF ruft `magick.exe` nur als eigenständiges Programm auf.

Programmseite: [hubesoft.de/projekte/hs-heic2avif](https://hubesoft.de/projekte/hs-heic2avif/)
