#Requires -Version 5.1
<#
  Baut HS-HEIC2AVIF.exe (64 Bit) und erstellt die Weitergabe-Pakete:
    dist\HS-HEIC2AVIF\             (exe, ImageMagick\, HEIC2AVIF_loc.ps1, LICENSE.txt, ReadMe.txt)
    dist\HS-HEIC2AVIF.zip          (portable Version)
    dist\HS-HEIC2AVIF_Setup.exe    (Installationsprogramm, benötigt Inno Setup 6)
  Die Dateinamen enthalten bewusst keine Versionsnummer; ein neuer Build ersetzt den alten.
  Programmname (<AssemblyName>) steht in src\HSHEIC2AVIF\HSHEIC2AVIF.csproj, die Version (<Version>)
  ausschließlich in src\Directory.Build.props.
  -OhneTests überspringt die Tests (falls ein Ordner tests\ existiert), -OhneSetup das Installationsprogramm.
#>
param([switch]$OhneTests, [switch]$OhneSetup)
$ErrorActionPreference = 'Stop'
$root    = $PSScriptRoot
$projekt = Join-Path $root 'src\HSHEIC2AVIF\HSHEIC2AVIF.csproj'
$props   = Join-Path $root 'src\Directory.Build.props'

$version = ([xml](Get-Content -LiteralPath $props -Raw -Encoding UTF8)).Project.PropertyGroup.Version |
           Where-Object { $_ } | Select-Object -First 1
$prog    = ([xml](Get-Content -LiteralPath $projekt -Raw -Encoding UTF8)).Project.PropertyGroup.AssemblyName |
           Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw "<Version> fehlt in $props." }
if (-not $prog)    { throw "<AssemblyName> fehlt in $projekt." }

# Alle vier ReadMe-Dateien müssen zur Version passen (Kopfzeile und Versionsliste)
$v = [regex]::Escape($version)
foreach ($datei in 'ReadMe.txt', 'ReadMe.de.txt', 'ReadMe.es.txt', 'ReadMe.fr.txt') {
    $readme = Get-Content -LiteralPath (Join-Path $root $datei) -Raw -Encoding UTF8
    if ($readme -notmatch "(?m)^$([regex]::Escape($prog)) $v\s*$" -or $readme -notmatch "(?m)^$v\s") {
        throw "$datei nennt '$prog $version' nicht in Kopfzeile und Versionsliste – bitte nachtragen."
    }
}

# Texte: alle Schlüssel in allen vier Sprachen, gleiche Platzhalter
& (Join-Path $root 'tools\Pruefe-Sprachen.ps1')

# Portables ImageMagick (nicht im Git-Repository) bei Bedarf herunterladen und prüfen.
# Neue Version: Name und SHA256 aus dem GitHub-Release übernehmen (Feld "digest" des Assets).
$imVersion = '7.1.2-36'
$imSha256  = '1d8f948f7ed789a74f69bf3dedc60c3935bbef69f283406cee01d35868c6d971'
$imOrdner  = Join-Path $root 'ImageMagick'
$imExe     = Join-Path $imOrdner 'magick.exe'
$imAktuell = (Test-Path -LiteralPath $imExe) -and ((& $imExe -version | Select-Object -First 1) -match [regex]::Escape($imVersion))
if (-not $imAktuell) {
    $imName = "ImageMagick-$imVersion-portable-Q16-x64.7z"
    $tmp    = Join-Path ([IO.Path]::GetTempPath()) ("im_" + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $tmp | Out-Null
    try {
        Write-Host "Lade ImageMagick $imVersion …"
        $archiv = Join-Path $tmp $imName
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $alt = $ProgressPreference; $ProgressPreference = 'SilentlyContinue'   # sonst sehr langsam in PS 5.1
        Invoke-WebRequest -UseBasicParsing -Uri "https://github.com/ImageMagick/ImageMagick/releases/download/$imVersion/$imName" -OutFile $archiv
        $ProgressPreference = $alt
        $hash = (Get-FileHash -LiteralPath $archiv -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($hash -ne $imSha256) { throw "Prüfsumme von $imName stimmt nicht (erwartet $imSha256, erhalten $hash)." }
        $entpackt = Join-Path $tmp 'x'
        New-Item -ItemType Directory -Path $entpackt | Out-Null
        & "$env:SystemRoot\System32\tar.exe" -xf $archiv -C $entpackt   # Windows-tar kann 7z
        if ($LASTEXITCODE -ne 0) { throw "Entpacken von $imName fehlgeschlagen." }
        # Die übrigen .exe sind identische 31-MB-Kopien von magick.exe → weglassen
        Get-ChildItem -LiteralPath $entpackt -Filter *.exe | Where-Object Name -ne 'magick.exe' | Remove-Item -Force
        if (Test-Path -LiteralPath $imOrdner) { Remove-Item -LiteralPath $imOrdner -Recurse -Force }
        Move-Item -LiteralPath $entpackt -Destination $imOrdner
    } finally { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }
}

$tests = Join-Path $root 'tests'
if (-not $OhneTests -and (Test-Path -LiteralPath $tests)) {
    Write-Host 'Führe Tests aus …'
    Get-ChildItem -LiteralPath $tests -Directory | ForEach-Object {
        & dotnet test $_.FullName --nologo -v quiet
        if ($LASTEXITCODE -ne 0) { throw "Tests fehlgeschlagen (Exitcode $LASTEXITCODE)." }
    }
}

$dist  = Join-Path $root 'dist'
$paket = Join-Path $dist $prog
if (Test-Path -LiteralPath $paket) { Remove-Item -LiteralPath $paket -Recurse -Force }

Write-Host "Baue $prog $version …"
& dotnet build $projekt -c Release -o $paket --nologo -v minimal
if ($LASTEXITCODE -ne 0) { throw "dotnet build fehlgeschlagen (Exitcode $LASTEXITCODE)." }

# Nur weitergeben, was zum Ausführen nötig ist (die .exe.config bleibt)
Get-ChildItem -LiteralPath $paket -File |
    Where-Object { $_.Extension -in '.pdb', '.config' -and $_.Name -notlike '*.exe.config' } |
    Remove-Item -Force

$zip = "$paket.zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path $paket -DestinationPath $zip

if ($OhneSetup) { Write-Host "Fertig: $paket`n        $zip"; return }

# Installationsprogramm mit Inno Setup 6 (https://jrsoftware.org/isinfo.php)
$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
          "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
          "$env:ProgramFiles\Inno Setup 6\ISCC.exe") |
        Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 nicht gefunden (ISCC.exe). Installieren: winget install JRSoftware.InnoSetup --scope user' }

$setup = Join-Path $dist "${prog}_Setup.exe"
if (Test-Path -LiteralPath $setup) { Remove-Item -LiteralPath $setup -Force }
Write-Host "Erstelle Installationsprogramm …"
& $iscc /Q "/DAppVersion=$version" "/DSourceDir=$paket" "/DOutputDir=$dist" (Join-Path $root 'installer\HS-HEIC2AVIF.iss')
if ($LASTEXITCODE -ne 0) { throw "Inno Setup fehlgeschlagen (Exitcode $LASTEXITCODE)." }

Write-Host "Fertig: $paket"
Write-Host "        $zip"
Write-Host "        $setup"
