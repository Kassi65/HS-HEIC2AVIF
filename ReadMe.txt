HS-HEIC2AVIF 1.1.1
==================
HubeSoft – MIT License – https://hubesoft.de

Converts HEIC/HEIF photos (e.g. from an iPhone) as well as JPG and PNG
images to AVIF. All major browsers display AVIF, which makes it ideal for
websites: considerably smaller files than JPG at the same image quality.
The conversion runs locally on your own PC, nothing is uploaded.

Installation
------------
Requirement: Windows 10 or 11 (64-bit).

With the installer (recommended):
  Run HS-HEIC2AVIF_Setup.exe and follow the wizard. Administrator rights
  are not required. HS-HEIC2AVIF then appears in the Start menu; remove it
  via Windows Settings > Apps.

Note on Windows SmartScreen:
  The program and the installer are not digitally signed, so Windows may
  report "Windows protected your PC" or "Unknown publisher" on first start.
  Choose "More info" > "Run anyway".

Without installation (portable):
  Extract the ZIP file and double-click HS-HEIC2AVIF.exe. Do not delete or
  move the folder "ImageMagick" - it must stay next to HS-HEIC2AVIF.exe.

Usage
-----
1. Drag HEIC, HEIF, JPG or PNG files or whole folders into the window
   (folders are searched including subfolders). Alternatively use
   "Add photos …" or drop files directly onto HS-HEIC2AVIF.exe.
2. Choose where to save: by default the folder of the original, or another
   folder.
3. Optional settings:
   AVIF quality
     Low        smallest files (about 2/5), losses visible on close look
     Medium     good for websites and e-mail (about 3/5 of the file size)
     High       barely visible difference (about 4/5 of the file size)
     Very high  no visible difference from the original (default)
     The sizes are relative to "Very high". "Very high" corresponds roughly
     to a JPG with quality 92 at about 40-60 % smaller files.
   Maximum size
     Original size (default) or long edge at most 3840, 2560, 1920 or
     1280 pixels. Images are only scaled down, never up.
   Options
     "overwrite existing AVIFs" - otherwise they are skipped.
     "Remove metadata" - removes EXIF and XMP data (location/GPS, camera,
     capture date). Recommended for images you publish. The colour profile
     is kept so that colours stay correct.
   The settings are saved.
4. Click "Convert to AVIF". The list and the status line show how much
   smaller the files have become.

Notes
-----
- Without "Remove metadata", EXIF, XMP and colour profile data are kept
  (capture date, camera, lens, GPS and so on).
- Portrait photos are rotated correctly.
- The AVIF file gets the creation and modification date of the original.
- HEIC photos produce AVIF files of a similar size (both formats compress
  about equally well) - the benefit is that browsers can display AVIF.
  JPG and PNG produce considerably smaller files.
- Depending on image size and PC, converting takes a few seconds per photo
  (AVIF is expensive to compute). With "Maximum size" it is much faster.
- Double-clicking a row shows the file in Explorer; Del removes selected
  entries from the list.
- The conversion can be cancelled at any time; no half-written files remain.
- Menu "Language": "Same as Windows" (default) follows the Windows display
  language (German, English, Spanish or French, otherwise English). The
  change takes effect immediately and is saved. The start parameter
  /lang:de, /lang:en, /lang:es or /lang:fr applies to that start only.
- Menu "Appearance": "System" (default) follows the Windows light/dark app
  mode; alternatively "Light" or "Dark".
  The choices are stored in
  %APPDATA%\HubeSoft\HS-HEIC2AVIF\einstellungen.ini
- Keyboard: Alt shows the access keys (e.g. Alt+V to convert, Alt+A for the
  Appearance menu); Tab moves between fields.
- Accessibility: the font follows the Windows "Text size" setting (at least
  10 pt), all text meets the WCAG 2.1 AA minimum contrast, status messages
  are announced to screen readers. Windows contrast themes are applied.

Command line
------------
For advanced users, HEIC2AVIF_loc.ps1 is included. It converts a whole
folder without a user interface and writes a log file there:
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Website\images' -MaxEdge 1920 -StripMetadata
Further parameters: -Quality 1-100 (default 80), -Overwrite,
-Language de|en|es|fr (default: same as Windows). The German parameter names
(-Quelle, -Qualitaet, -MaxKante, ...) work as well.
It uses the same bundled ImageMagick and therefore also has to stay next to
the folder "ImageMagick".

License
-------
HS-HEIC2AVIF: MIT License, Copyright (c) 2026 HubeSoft (see LICENSE.txt).
Includes ImageMagick 7 (ImageMagick licence, see ImageMagick\LICENSE.txt).

Third-party components
----------------------
The portable ImageMagick 7.1.2-36 Q16 x64 (ImageMagick\magick.exe) from
https://imagemagick.org is included unmodified, obtained from
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contains statically linked libraries under their own licences,
among others libheif and libde265 (HEIC decoding), glib, fribidi, libraw
and liblzma under the GNU LGPL, cairo under the Mozilla Public License and
aom (AV1 encoding, BSD licence of the Alliance for Open Media).
Complete list, versions and licence texts: ImageMagick\NOTICE.txt.
The source code of these libraries is available in the repositories named
there under https://github.com/ImageMagick (exact revisions in NOTICE.txt).
HS-HEIC2AVIF only calls magick.exe as a separate program; the MIT License of
HS-HEIC2AVIF does not apply to ImageMagick.

Website: https://hubesoft.de

Version history
---------------
1.1.1  Command-line script: the parameter names are now English (the German
       names still work); no more error message on other Windows languages.
1.1.0  User interface, installer and documentation in German, English,
       Spanish and French.
1.0.0  First version.
