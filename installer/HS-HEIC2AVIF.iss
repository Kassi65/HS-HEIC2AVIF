; Inno-Setup-Skript für HS-HEIC2AVIF (Inno Setup 6).
; Wird von build.ps1 aufgerufen, das Version und Quellordner übergibt:
;   ISCC.exe /DAppVersion=1.0.0 /DSourceDir=<Paketordner> /DOutputDir=<dist> HS-HEIC2AVIF.iss

#ifndef AppVersion
  #error AppVersion fehlt – bitte über build.ps1 bauen.
#endif
#ifndef SourceDir
  #error SourceDir fehlt – bitte über build.ps1 bauen.
#endif
#ifndef OutputDir
  #define OutputDir "..\dist"
#endif

#define AppName "HS-HEIC2AVIF"
#define AppExe  "HS-HEIC2AVIF.exe"

[Setup]
; Die AppId darf sich nach der ersten Veröffentlichung nie mehr ändern – sie verbindet Updates und
; Deinstallation mit früheren Versionen. Neues-Programm.ps1 setzt für jedes Programm eine eigene.
AppId={{55CD503C-AA69-4266-948D-18531B871944}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=HubeSoft
AppPublisherURL=https://hubesoft.de
AppSupportURL=https://hubesoft.de
AppCopyright=Copyright © 2026 HubeSoft – MIT-Lizenz
AppComments=HEIC-, JPG- und PNG-Fotos in AVIF für das Web umwandeln
VersionInfoVersion={#AppVersion}
VersionInfoCompany=HubeSoft
VersionInfoDescription={#AppName} Setup
VersionInfoProductName={#AppName}

; Ohne Administratorrechte für den aktuellen Benutzer installieren;
; im Dialog kann man stattdessen „für alle Benutzer“ wählen (dann mit Adminrechten).
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DefaultDirName={autopf}\HubeSoft\{#AppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}

; 64-Bit-Programm
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0

LicenseFile=..\LICENSE.txt
SetupIconFile=..\src\HSHEIC2AVIF\app.ico
WizardStyle=modern
OutputDir={#OutputDir}
OutputBaseFilename={#AppName}_Setup
Compression=lzma2/max
SolidCompression=yes
; Läuft die App beim Update noch, wird sie zum Schließen aufgefordert
CloseApplications=yes

[Languages]
Name: "de"; MessagesFile: "compiler:Languages\German.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "HEIC-, JPG- und PNG-Fotos in AVIF für das Web umwandeln"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "HEIC-, JPG- und PNG-Fotos in AVIF für das Web umwandeln"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
