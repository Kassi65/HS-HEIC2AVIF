HS-HEIC2AVIF 1.1.1
==================
HubeSoft – MIT-Lizenz – https://hubesoft.de

Wandelt HEIC/HEIF-Fotos (z. B. vom iPhone) sowie JPG- und PNG-Bilder in
AVIF um. AVIF zeigen alle großen Browser an; es eignet sich daher besonders
für Webseiten: bei gleicher Bildqualität deutlich kleinere Dateien als JPG.
Die Umwandlung läuft lokal auf dem eigenen PC, es wird nichts hochgeladen.

Installation
------------
Voraussetzung: Windows 10 oder 11 (64 Bit).

Mit Installationsprogramm (empfohlen):
  HS-HEIC2AVIF_Setup.exe starten und dem Assistenten folgen.
  Administratorrechte sind nicht nötig. Danach ist HS-HEIC2AVIF im
  Startmenü zu finden; entfernen über Windows-Einstellungen > Apps.

Hinweis zu Windows SmartScreen:
  Programm und Installationsprogramm sind nicht digital signiert. Beim
  ersten Start kann Windows daher "Der Computer wurde durch Windows
  geschützt" bzw. "Unbekannter Herausgeber" melden. Starten über
  "Weitere Informationen" > "Trotzdem ausführen".

Ohne Installation (portabel):
  ZIP-Datei entpacken und HS-HEIC2AVIF.exe per Doppelklick starten.
  Den Ordner "ImageMagick" nicht löschen oder verschieben – er muss
  neben HS-HEIC2AVIF.exe liegen.

Bedienung
---------
1. HEIC-, HEIF-, JPG- oder PNG-Dateien oder ganze Ordner in das Fenster
   ziehen (Ordner werden samt Unterordnern durchsucht). Alternativ
   "Fotos hinzufügen …" oder Dateien direkt auf HS-HEIC2AVIF.exe ziehen.
2. Speicherort wählen: Standard ist der Ordner des Originals, wahlweise
   ein anderer Ordner.
3. Optional einstellen:
   AVIF-Qualität
     Niedrig    kleinste Dateien (ca. 2/5), Verluste bei genauem Hinsehen
     Mittel     gut für Webseiten und E-Mail (ca. 3/5 der Dateigröße)
     Hoch       kaum sichtbarer Unterschied (ca. 4/5 der Dateigröße)
     Sehr hoch  kein sichtbarer Unterschied zum Original (Standard)
     Die Größenangaben beziehen sich auf "Sehr hoch". "Sehr hoch"
     entspricht etwa einem JPG mit Qualität 92 bei rund 40-60 % weniger
     Dateigröße.
   Maximale Größe
     Originalgröße (Standard) oder lange Kante höchstens 3840, 2560, 1920
     bzw. 1280 Pixel. Es wird nur verkleinert, nie vergrößert.
   Optionen
     "vorhandene AVIFs überschreiben" – sonst werden sie übersprungen.
     "Metadaten entfernen" – entfernt EXIF- und XMP-Daten (Aufnahmeort/
     GPS, Kamera, Aufnahmedatum). Empfohlen für Bilder, die veröffentlicht
     werden. Das Farbprofil bleibt erhalten, damit die Farben stimmen.
   Die Einstellungen werden gespeichert.
4. "In AVIF umwandeln" klicken. In der Liste und der Statuszeile steht,
   wie viel kleiner die Dateien geworden sind.

Hinweise
--------
- Ohne "Metadaten entfernen" bleiben EXIF-, XMP- und Farbprofildaten
  erhalten (Aufnahmedatum, Kamera, Objektiv, GPS usw.).
- Hochkant aufgenommene Fotos werden richtig gedreht.
- Die AVIF-Datei erhält Erstell- und Änderungsdatum des Originals.
- Aus HEIC-Fotos entstehen ähnlich große AVIF-Dateien (beide Formate
  komprimieren ähnlich gut) – der Gewinn ist hier, dass Browser AVIF
  anzeigen können. Aus JPG und PNG entstehen deutlich kleinere Dateien.
- Die Umwandlung braucht je nach Bildgröße und PC einige Sekunden pro
  Foto (AVIF ist aufwendig zu berechnen). Mit "Maximale Größe" geht es
  deutlich schneller.
- Doppelklick auf eine Zeile zeigt die Datei im Explorer;
  Entf entfernt markierte Einträge aus der Liste.
- Die Umwandlung lässt sich jederzeit abbrechen; es bleiben keine halb
  geschriebenen Dateien zurück.
- Menü "Sprache": "Wie Windows" (Standard) folgt der Anzeigesprache von
  Windows (Deutsch, Englisch, Spanisch oder Französisch, sonst Englisch).
  Der Wechsel wirkt sofort und wird gespeichert. Der Startparameter
  /lang:de, /lang:en, /lang:es oder /lang:fr gilt nur für diesen Start.
- Menü "Darstellung": "System" (Standard) folgt der Windows-Einstellung für
  den hellen/dunklen App-Modus; alternativ fest "Hell" oder "Dunkel".
  Die Auswahl wird gespeichert unter
  %APPDATA%\HubeSoft\HS-HEIC2AVIF\einstellungen.ini
- Bedienung per Tastatur: Alt zeigt die Tastenkürzel an (z. B. Alt+U zum
  Umwandeln, Alt+A für das Menü Darstellung); Tab wechselt zwischen den
  Feldern.
- Barrierefreiheit: Die Schrift folgt der Windows-Einstellung "Textgröße"
  (mindestens 10 pt), alle Texte erfüllen den Mindestkontrast nach
  WCAG 2.1 AA, Statusmeldungen werden Screenreadern angesagt. Ein
  Windows-Kontrastdesign wird automatisch übernommen.

Kommandozeile
-------------
Für Fortgeschrittene liegt HEIC2AVIF_loc.ps1 bei. Es wandelt einen ganzen
Ordner ohne Oberfläche um und schreibt dort eine Log-Datei:
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Webseite\bilder' -MaxEdge 1920 -StripMetadata
Weitere Parameter: -Quality 1-100 (Standard 80), -Overwrite,
-Language de|en|es|fr (Standard: wie Windows). Die früheren deutschen Namen
(-Quelle, -Qualitaet, -MaxKante, ...) funktionieren weiterhin.
Es nutzt dasselbe mitgelieferte ImageMagick und muss daher ebenfalls neben
dem Ordner "ImageMagick" liegen.

Lizenz
------
HS-HEIC2AVIF: MIT-Lizenz, Copyright (c) 2026 HubeSoft (siehe LICENSE.txt).
Enthält ImageMagick 7 (ImageMagick-Lizenz, siehe ImageMagick\LICENSE.txt).

Drittkomponenten
----------------
Mitgeliefert wird unverändert das portable ImageMagick 7.1.2-36 Q16 x64
(ImageMagick\magick.exe) von https://imagemagick.org, bezogen aus
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe enthält fest eingebundene Bibliotheken unter eigenen Lizenzen,
u. a. libheif und libde265 (HEIC-Dekodierung), glib, fribidi, libraw und
liblzma unter der GNU LGPL, cairo unter der Mozilla Public License sowie
aom (AV1-Kodierung, BSD-Lizenz der Alliance for Open Media).
Vollständige Liste, Versionen und Lizenztexte: ImageMagick\NOTICE.txt.
Der Quellcode dieser Bibliotheken ist in den dort genannten Repositories
unter https://github.com/ImageMagick verfügbar (genaue Stände in
NOTICE.txt). HS-HEIC2AVIF ruft magick.exe nur als eigenständiges Programm
auf; die MIT-Lizenz von HS-HEIC2AVIF gilt nicht für ImageMagick.

Webseite: https://hubesoft.de

Versionen
---------
1.1.1  Befehlszeilen-Skript: Parameternamen jetzt englisch (die deutschen gelten
       weiter); keine Fehlermeldung mehr bei anderen Windows-Sprachen.
1.1.0  Oberfläche, Installationsprogramm und Anleitung in Deutsch, Englisch,
       Spanisch und Französisch.
1.0.0  Erste Version.
