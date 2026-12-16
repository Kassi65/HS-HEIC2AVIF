# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Überblick

HS-HEIC2AVIF (Hersteller: HubeSoft, https://hubesoft.de; MIT-Lizenz) – HEIC-, JPG- und PNG-Fotos in AVIF für das Web umwandeln, lokal mit einem mitgelieferten portablen ImageMagick. Schwesterprogramm von HS-HEIC2JPG (`D:\Claude\HEIC2JPG`, gleicher Ablauf, dort ältere Design-Kopien).
Aufbau, Design und Auslieferung folgen dem HubeSoft-Design aus `D:\Claude\HS-CoopDesign` (Richtlinien: `DESIGN.md` dort) wie HS-Backup und HS-HEIC2JPG.
Öffentliches GitHub-Repository `Kassi65/HS-HEIC2AVIF` (Commits mit der GitHub-noreply-Adresse, nicht der privaten E-Mail); erscheint automatisch auf hubesoft.de (`D:\Claude\hubesoft_de_Strato`). Keine automatisierten Tests.

- C# für **.NET Framework 4.8**, `PlatformTarget x64` (echtes 64-Bit-Programm, keine Laufzeit-Installation), SDK-Projektformat, `LangVersion latest`. Version, Hersteller, Copyright und Lizenz stehen nur in `src\Directory.Build.props`.
- `src\HSHEIC2AVIF\` – WinForms-Oberfläche `HS-HEIC2AVIF.exe`:
  - `Program.cs` – Start, Exitcodes.
  - `MainForm.cs` – komplette Oberfläche im Code (kein Designer), abgeleitet von `ThemedForm`: Menüzeile → `HeaderBanner` → Karte mit Liste bzw. `DropZone` → Einstellungskarte → Aktionsleiste. Die vergebenen Tastenkürzel stehen als Kommentar oben in der Datei.
  - `Converter.cs` – ein Aufruf von `magick.exe` pro Datei, asynchron; `ConvertOptions` (Qualität, maximale Kante, Metadaten entfernen); `BuildArguments` baut die Kommandozeile.
  - `Settings.cs` – `%APPDATA%\HubeSoft\HS-HEIC2AVIF\einstellungen.ini` (Zeilen `Schlüssel=Wert`: `Darstellung`, `Qualitaet`, `MaxKante`, `MetadatenEntfernen`).
  - `AppInfo.cs` – Name (muss zu `<AssemblyName>` passen), Kurzbeschreibung, Version/Copyright aus den Assembly-Attributen, Datenordner.
  - `Texte.cs` + `Texte[.de|.es|.fr].resx` – alle Texte (Englisch = Rückfall), Zugriff per `T("…")`/`F("…")`. Sichtbare Texte setzt `MainForm.ApplyTexts()`, Statusmeldungen und Listenstatus werden als Funktion gemerkt (Sprachwechsel sofort). Regeln: `DESIGN.md` in HS-CoopDesign, „Texte und Sprachen“. `tools\Pruefe-Sprachen.ps1` prüft die Vollständigkeit (läuft in `build.ps1`).
  - `Design\` – **gemeinsame Design-Dateien aus HS-CoopDesign** (`Theme.cs`, `UiControls.cs`, `ThemedForm.cs`, `Sprache.cs`, `SprachMenu.cs`, `DesignTexte*`, Namespace `HubeSoft.Design`). Nicht hier ändern, sondern in `D:\Claude\HS-CoopDesign\design\` und per `Design-Abgleich.ps1` übernehmen.
- `ImageMagick\` – portables ImageMagick 7.1.2-36 Q16 x64 (dieselbe Version wie HS-HEIC2JPG; kann AVIF schreiben über libheif + aom). Nur `magick.exe` + Konfig-XMLs + Lizenzdateien. **Nicht im Repository** (`.gitignore`): `build.ps1` lädt das Archiv bei fehlender/abweichender Version von GitHub, prüft SHA256 (`$imVersion`/`$imSha256`) und entpackt mit Windows-`tar`. Die csproj kopiert es neben die exe; `AppInfo.MagickPath` = `<exe-Ordner>\ImageMagick\magick.exe`.
- `HEIC2AVIF_loc.ps1` – Kommandozeilen-Variante (Ordner umwandeln, Log-Datei); gleiche ImageMagick-Regeln wie `Converter.BuildArguments` – Änderungen in beiden nachziehen.
- `installer\HS-HEIC2AVIF.iss` – Inno Setup 6 (pro Benutzer ohne Adminrechte, x64). Die `AppId`-GUID nach der ersten Veröffentlichung nie ändern.
- `tools\New-AppIcon.ps1` – erzeugt `app.ico`; `tools\Screenshot.ps1` – Fensteraufnahme per `PrintWindow`; `tools\Pruefe-Barrierefreiheit.ps1` – MSAA-Angaben aller Steuerelemente.

## Bauen

```powershell
.\build.ps1                 # (Tests, falls tests\ vorhanden) + dist\HS-HEIC2AVIF\, .zip, _Setup.exe
.\build.ps1 -OhneSetup      # ohne Inno Setup
dotnet build src\HSHEIC2AVIF\HSHEIC2AVIF.csproj
```

- `build.ps1` bricht ab, wenn eine der vier `ReadMe*.txt` (`ReadMe.txt` = Englisch, `.de`, `.es`, `.fr`) die Version nicht in der Kopfzeile (`HS-HEIC2AVIF x.y.z`) **und** in der Versionsliste nennt.
- Sprachen: GitHub-Seite `README.md` (Englisch) und `README.de/.es/.fr.md` mit Screenshots `docs\screenshot-<sprache>-hell|dunkel.png`. „About“ und Release-Texte englisch + deutsch.
- Installer testen ohne Spuren: `Setup.exe /VERYSILENT /CURRENTUSER /DIR=<Testordner>`, danach `<Testordner>\unins000.exe /VERYSILENT`.

## ImageMagick und AVIF

- **Aufruf:** `"<quelle>[0]" -auto-orient [-resize "NxN>"] [+profile "!icc,*"] -quality Q -define heic:speed=8 "avif:<ziel>.avif.part"`, danach Umbenennen.
  - `[0]` = nur das Hauptbild (HEICs enthalten teils mehrere Bilder → sonst `-0`/`-1`-Dateien).
  - `-auto-orient` dreht die Pixel und setzt EXIF-Orientation auf 1.
  - `-resize "NxN>"` verkleinert nur (lange Kante ≤ N).
  - Metadaten entfernen mit `+profile "!icc,*"`, **nicht** mit `-strip`: iPhone-Fotos sind Display P3; ohne ICC-Profil zeigen Browser sie als sRGB mit blassen Farben.
  - `heic:speed=8`: an einem 18-MP-iPhone-Foto 4,7 s statt 10 s (speed 6) bei ~7 % größerer Datei; speed 9 nur 2,2 s, aber spürbar schlechteres Verhältnis.
  - Erst `.part`, dann umbenennen: abgebrochene Läufe hinterlassen keine halben AVIFs. stderr von `magick.exe` ist UTF-8.
- **Qualitätsstufen** (`QualityLevels` in `MainForm.cs`): Niedrig 50 / Mittel 60 / Hoch 70 / Sehr hoch 80 = Standard. Gemessen (18-MP-HEIC, Abweichung per `magick compare -metric SSIM`): q80 ≈ JPG 92 in der Bildtreue bei 58 % der JPG-Größe; Größen relativ zu q80: 42 / 59 / 79 %. Aus HEIC wird AVIF kaum kleiner (−5 %), aus JPG/PNG deutlich. Bei geänderten Werten die Hinweistexte (`Texte*.resx`), alle `ReadMe*.txt` und `README*.md` anpassen.
- **Quellformate:** `.heic .heif .jpg .jpeg .png` (`Extensions` in `MainForm.cs` und im Skript); `.avif` bewusst nicht.
- **Zeitstempel:** AVIF übernimmt `CreationTime`/`LastWriteTime` des Originals. Vorhandene AVIFs werden standardmäßig übersprungen.
- **Testen ohne Klicken:** exe mit Ordner als Argument starten (lädt die Fotos vor); WinForms-Knöpfe per `PostMessage(hwnd, BM_CLICK=0xF5)` auslösen. Metadaten prüfen: `ImageMagick\magick.exe identify -format '%[profiles] %[icc:description] %[EXIF:*]' <datei>`.

## Konventionen (HubeSoft-Design)

- **Farben** nur aus der `Palette` (Hell, Dunkel, Windows-Kontrastdesign). `ThemedForm.ApplyTheme()` färbt Steuerelemente nach Typ; Sonderfälle in `OnApplyTheme(Palette)`. Hinweistexte als `HintLabel`, Listen als `ThemedListView`.
- **Maße** nur über `S()` (Pixel für 10 pt bei 96 dpi), Schrift = Systemschrift, mindestens 10 pt; Varianten über `FontOf(+n)`.
- **Barrierefreiheit:** Textfarben erfüllen WCAG 2.1 AA (neue Farben nachrechnen). Jedes Bedienelement hat ein eindeutiges Tastenkürzel. Eine Bezeichnung (`Label` mit `&`) liegt im **selben Container direkt vor** ihrem Eingabefeld (`SettingsRow`). Elemente ohne sprechenden Text brauchen `AccessibleName`. Wichtige Meldungen per `SetStatus(label, text, announce: true)`.
- Höchstens **ein Hauptknopf** (`PrepareButton(b, primary: true)`) je Fenster, rechts unten in der Aktionsleiste.
- Während eines Laufs ist die Bearbeitung gesperrt; Schließen bricht erst ab und schließt danach.
- **Screenshots** für `docs\` nur mit neutralen Demo-Inhalten (keine Benutzernamen, privaten Pfade).
- **Urheber/Lizenz:** Als Urheber wird ausschließlich HubeSoft genannt.
- **Dateikodierung:** `.ps1` und `.iss` als UTF-8 **mit BOM** (Windows PowerShell 5.1, Inno Setup), `ReadMe.txt`/`LICENSE.txt` mit CRLF. Bezeichner und Kommentare sind deutsch; UI-Texte, ReadMe und README gibt es in de, en, es, fr (Installer ebenso).
