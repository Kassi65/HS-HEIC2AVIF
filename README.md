**English** · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md)

# HS-HEIC2AVIF

Convert HEIC/HEIF photos (e.g. from an iPhone) as well as JPG and PNG images to **AVIF** on Windows – by drag & drop, locally, without uploading anything. All major browsers display AVIF, which makes it the right format for websites: considerably smaller files than JPG at the same image quality. On request the program also scales images down and removes GPS and camera data. A portable ImageMagick is included; nothing else needs to be installed.

<p>
  <img src="docs/screenshot-en-hell.png" alt="HS-HEIC2AVIF in light appearance" width="49%">
  <img src="docs/screenshot-en-dunkel.png" alt="HS-HEIC2AVIF in dark appearance" width="49%">
</p>

## Features

- Drag HEIC, HEIF, JPG and PNG files or whole folders (including subfolders) into the window and convert them
- AVIF quality in four plain levels; “Very high” corresponds roughly to a JPG with quality 92 at about 40–60 % smaller files
- Selectable maximum image size for the web (long edge 3840, 2560, 1920 or 1280 pixels) – images are only scaled down
- Optionally remove metadata (GPS, camera, capture date); the colour profile is kept so colours stay correct in the browser
- Without that option, EXIF, XMP and colour profile data are kept; portrait photos are rotated correctly
- List and status line show how much smaller the files have become
- The AVIF keeps the creation and modification date of the original; output next to the original or into any folder
- Existing AVIFs are skipped; cancel at any time without leaving half-written files
- Light and dark appearance (follows Windows by default), Windows contrast themes
- Accessible: WCAG 2.1 AA minimum contrast, font follows the Windows text size, fully keyboard operable, status messages for screen readers
- User interface and installer in German, English, Spanish and French – follows the Windows language, switchable at any time
- Command-line script `HEIC2AVIF_loc.ps1` for converting whole folders without a user interface

## Download and installation

Requirement: Windows 10 or 11 (64-bit). The required .NET Framework 4.8 is part of Windows.

Available under [**Releases**](https://github.com/Kassi65/HS-HEIC2AVIF/releases/latest):

| File | Description |
|---|---|
| `HS-HEIC2AVIF_Setup.exe` | Installer (recommended). Installs without administrator rights for the current user, optionally (with admin rights) for all users; Start menu entry, uninstall via *Settings › Apps*. |
| `HS-HEIC2AVIF.zip` | Portable version: extract and run `HS-HEIC2AVIF.exe`. The folder `ImageMagick` must stay next to it. |

> **SmartScreen note:** Program and setup are not digitally signed. Windows may report “Windows protected your PC” on first start. Choose *More info › Run anyway*.

## Usage

1. Drag photos or folders into the window (or click the drop area).
2. Choose where to save – by default the folder of the original.
3. Optionally set AVIF quality, maximum size, “overwrite existing AVIFs” and “Remove metadata”.
4. Click **Convert to AVIF**.

| Level | File size* | Use |
|---|---|---|
| Low | about 2/5 | smallest files, losses visible on close inspection |
| Medium | about 3/5 | websites and e-mail |
| High | about 4/5 | barely visible difference |
| Very high | 100 % | no visible difference from the original (default) |

\* relative to “Very high”, measured on an 18 MP iPhone photo

HEIC photos produce AVIF files of a similar size – both formats compress about equally well, the benefit is browser support. JPG and PNG produce considerably smaller files; with “Maximum size”, phone photos for the web usually shrink by more than 90 %.

Command line (one folder, with log file):

```powershell
.\HEIC2AVIF_loc.ps1 -Source 'D:\Website\images' -Recurse -MaxEdge 1920 -StripMetadata
```

Further notes are in [ReadMe.txt](ReadMe.txt), which also ships with the program.

## Build it yourself

Required: a current [.NET SDK](https://dotnet.microsoft.com/download) (tested with .NET 10) and, for the setup, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1             # program, ZIP and setup → dist\
.\build.ps1 -OhneSetup  # without Inno Setup
```

On first run the script downloads the portable ImageMagick from GitHub (verified by SHA256), builds the app and creates the program folder, ZIP and setup in `dist\`. The version is maintained only in `src\Directory.Build.props`. Source code identifiers and comments are in German.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Program files and setup are built from this repository by GitHub Actions ([release.yml](.github/workflows/release.yml)) and signed through SignPath; every signing request is approved manually.

Privacy policy: This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

## License

HS-HEIC2AVIF is licensed under the [MIT License](LICENSE.txt) – © 2026 [HubeSoft](https://hubesoft.de).

The packages contain the portable [ImageMagick](https://imagemagick.org) 7.1.2-36 unmodified ([ImageMagick licence](https://imagemagick.org/license/)). `magick.exe` contains statically linked libraries under their own licences, among others libheif and libde265 (LGPL), aom (BSD) and cairo (MPL); the complete list, licence texts and sources are in `ImageMagick\NOTICE.txt` in the package. HS-HEIC2AVIF only calls `magick.exe` as a separate program.

Program page: [hubesoft.de/projekte/hs-heic2avif](https://hubesoft.de/projekte/hs-heic2avif/)
