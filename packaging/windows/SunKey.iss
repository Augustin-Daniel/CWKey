; Installer di SunKey per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=0.5.0 /DSrcDir=..\..\publish packaging\windows\SunKey.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
AppId={{6C1B8E2A-4D5F-4B7A-9E3C-5A2F7D1E8B40}
AppName=SunKey
AppVersion={#MyVersion}
AppVerName=SunKey {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/HF-Sun-SDR
AppSupportURL=https://github.com/IZ0JNY/HF-Sun-SDR/issues
AppUpdatesURL=https://github.com/IZ0JNY/HF-Sun-SDR/releases
DefaultDirName={autopf}\SunKey
DefaultGroupName=SunKey
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=SunKey-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\SunKey.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ShowLanguageDialog=yes
UsePreviousLanguage=no

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
it.LaunchApp=Avvia SunKey
en.LaunchApp=Start SunKey
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
it.Manual=Manuale di SunKey
en.Manual=SunKey manual

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; Flags: unchecked

[Files]
Source: "{#SrcDir}\SunKey.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\docs\SunKey-Manuale.pdf"; DestDir: "{app}"; Languages: it; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\..\docs\SunKey-Manual.pdf"; DestDir: "{app}"; Languages: en; Flags: ignoreversion skipifsourcedoesntexist

[INI]
; lingua scelta nell'installer: SunKey la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "SunKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\SunKey"; Filename: "{app}\SunKey.exe"
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\SunKey-Manuale.pdf"; Languages: it
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\SunKey-Manual.pdf"; Languages: en
Name: "{autodesktop}\SunKey"; Filename: "{app}\SunKey.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SunKey.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"
