#Requires -Version 5.1
<#
  Wandelt HEIC/HEIF-, JPG- und PNG-Fotos lokal in AVIF um (Kommandozeilen-Variante von HS-HEIC2AVIF).
  Nutzt das mitgelieferte ImageMagick im Unterordner .\ImageMagick neben diesem Skript;
  nur wenn es dort fehlt, wird ein installiertes ImageMagick 7 aus dem PATH verwendet.

  Beispiele:
    .\HEIC2AVIF_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse
    .\HEIC2AVIF_loc.ps1 -Source 'D:\Webseite\bilder' -MaxEdge 1920 -StripMetadata -Quality 70

  Parameter:
    -Source         Ordner mit den Fotos (AVIFs entstehen daneben)
    -Quality        AVIF-Qualität 1-100 (Standard 80; Programmstufen: 50 / 60 / 70 / 80)
    -MaxEdge        lange Kante höchstens so viele Pixel (0 = Originalgröße); es wird nur verkleinert
    -StripMetadata  EXIF/XMP (GPS, Kamera, Aufnahmedatum) entfernen; das Farbprofil bleibt
    -Recurse        Unterordner einbeziehen
    -Overwrite      vorhandene AVIFs neu erzeugen (sonst übersprungen)
    -Language       Meldungen in de, en, es oder fr (Standard: wie Windows, sonst Englisch)
  Die früheren deutschen Namen (-Quelle, -Qualitaet, -MaxKante, -OhneMetadaten, -Rekursiv,
  -Ueberschreiben, -Sprache) funktionieren weiterhin.
#>
param(
    [Parameter(Mandatory)][ValidateScript({ Test-Path -LiteralPath $_ -PathType Container })]
    [Alias('Quelle')][string]$Source,
    [ValidateRange(1,100)][Alias('Qualitaet')][int]$Quality = 80,
    [ValidateRange(0,65535)][Alias('MaxKante')][int]$MaxEdge = 0,
    [Alias('OhneMetadaten')][switch]$StripMetadata,
    [Alias('Rekursiv')][switch]$Recurse,
    [Alias('Ueberschreiben')][switch]$Overwrite,
    [ValidateSet('de', 'en', 'es', 'fr')][Alias('Sprache')][string]$Language
)

# Eigene Variable: $Language ist auf vier Werte geprüft und nähme z. B. "it" nicht an
$lang = if ($Language) { $Language } else { (Get-UICulture).TwoLetterISOLanguageName }
if ($lang -notin 'de', 'en', 'es', 'fr') { $lang = 'en' }
$texte = @{
    de = @{ Wandle = 'Wandle um: {0}'; Fehler = 'FEHLER'; Gesamt = ' Zusammen {0:N1} MB -> {1:N1} MB.'
            Fertig = 'Fertig: {0} umgewandelt, {1} übersprungen, {2} Fehler.{3} Log: {4}' }
    en = @{ Wandle = 'Converting: {0}'; Fehler = 'ERROR'; Gesamt = ' Total {0:N1} MB -> {1:N1} MB.'
            Fertig = 'Finished: {0} converted, {1} skipped, {2} errors.{3} Log: {4}' }
    es = @{ Wandle = 'Convirtiendo: {0}'; Fehler = 'ERROR'; Gesamt = ' En total {0:N1} MB -> {1:N1} MB.'
            Fertig = 'Terminado: {0} convertidas, {1} omitidas, {2} errores.{3} Registro: {4}' }
    fr = @{ Wandle = 'Conversion : {0}'; Fehler = 'ERREUR'; Gesamt = ' Au total {0:N1} Mo -> {1:N1} Mo.'
            Fertig = 'Terminé : {0} converties, {1} ignorées, {2} erreurs.{3} Journal : {4}' }
}[$lang]

$magick = Join-Path $PSScriptRoot 'ImageMagick\magick.exe'
if (Test-Path -LiteralPath $magick) {
    $env:MAGICK_HOME = Split-Path -LiteralPath $magick
}
else {
    $magick = (Get-Command magick -ErrorAction Stop).Source   # Abbruch, falls gar kein ImageMagick vorhanden
}
$log = Join-Path $Source ('heic2avif_{0:yyyyMMdd_HHmmss}.log' -f (Get-Date))

$dateien = Get-ChildItem -LiteralPath $Source -File -Recurse:$Recurse |
           Where-Object { $_.Extension -in '.heic', '.heif', '.jpg', '.jpeg', '.png' }

# Gleiche Regeln wie Converter.BuildArguments in der App – Änderungen in beiden nachziehen.
#   [0]                nur das Hauptbild (HEICs können weitere Bilder enthalten → sonst -0/-1-Dateien)
#   -auto-orient       Pixel richtig drehen, EXIF-Orientation wird auf 1 gesetzt
#   -resize "NxN>"     nur verkleinern
#   +profile "!icc,*"  alle Profile außer ICC entfernen (EXIF/XMP weg, Farben bleiben richtig)
#   -define heic:speed=8  rund doppelt so schnell wie der Standard bei kaum größeren Dateien
$optionen = @('-auto-orient')
if ($MaxEdge -gt 0) { $optionen += '-resize', "${MaxEdge}x${MaxEdge}>" }
if ($StripMetadata)  { $optionen += '+profile', '!icc,*' }
$optionen += '-quality', $Quality, '-define', 'heic:speed=8'

$ok = 0; $skip = 0; $err = 0; $vorher = 0L; $nachher = 0L
foreach ($f in $dateien) {
    $ziel = Join-Path $f.DirectoryName ($f.BaseName + '.avif')
    $tmp  = "$ziel.part"

    # Idempotenz: vorhandene AVIFs nicht überschreiben
    if ((Test-Path -LiteralPath $ziel) -and -not $Overwrite) {
        $skip++; "SKIP   $($f.FullName)" | Add-Content -LiteralPath $log -Encoding UTF8; continue
    }

    try {
        # Erst .part schreiben, damit Abbrüche keine halben AVIFs hinterlassen.
        Write-Host ($texte.Wandle -f $f.Name)
        $out = & $magick "$($f.FullName)[0]" @optionen "avif:$tmp" 2>&1
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $tmp)) { throw ($out -join ' ') }
        if (Test-Path -LiteralPath $ziel) { Remove-Item -LiteralPath $ziel -Force }
        Move-Item -LiteralPath $tmp -Destination $ziel
        $neu = Get-Item -LiteralPath $ziel
        $neu.CreationTime  = $f.CreationTime
        $neu.LastWriteTime = $f.LastWriteTime
        $vorher += $f.Length; $nachher += $neu.Length
        $ok++; "OK     $($f.FullName)" | Add-Content -LiteralPath $log -Encoding UTF8
    }
    catch {
        Remove-Item -LiteralPath $tmp -Force -ErrorAction SilentlyContinue
        $err++; "$($texte.Fehler) $($f.FullName): $_" | Add-Content -LiteralPath $log -Encoding UTF8
    }
}
$groesse = if ($ok -gt 0) { $texte.Gesamt -f ($vorher / 1MB), ($nachher / 1MB) } else { '' }
Write-Host ($texte.Fertig -f $ok, $skip, $err, $groesse, $log)
