; Installer for Password Card. Run build.ps1 to publish the app and compile this script.
#ifndef AppVersion
  #define AppVersion "1.0"
#endif
#ifndef PublishDir
  #define PublishDir "publish"
#endif

[Setup]
; Never change AppId: Windows uses it to recognize upgrades.
AppId={{8E0B6C52-3F0D-4C1B-9B57-6D2A41F7C9E3}
AppName=Password Card
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}
; Installs for the current user, so no administrator rights are needed.
PrivilegesRequired=lowest
DefaultDirName={autopf}\Password Card
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
WizardStyle=modern
SetupIconFile=..\Platforms\Windows\appicon.ico
WizardSmallImageFile=wizard-small.bmp
WizardImageFile=wizard-large.bmp
UninstallDisplayIcon={app}\PasswordCard.exe
UninstallDisplayName=Password Card
OutputDir=output
OutputBaseFilename=PasswordCard-Setup-{#AppVersion}
Compression=lzma2/max
SolidCompression=yes
LZMAUseSeparateProcess=yes
LZMANumBlockThreads=4

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[InstallDelete]
; Start clean on upgrade, so files from an older version don't stay behind.
Type: files; Name: "{app}\*.dll"

[Files]
; The app with the .NET runtime, the Windows App SDK and the JetBrains Mono fonts.
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
; The font's license has to travel with the font.
Source: "..\Resources\JetBrainsMono-OFL.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Password Card"; Filename: "{app}\PasswordCard.exe"
Name: "{autodesktop}\Password Card"; Filename: "{app}\PasswordCard.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PasswordCard.exe"; Description: "{cm:LaunchProgram,Password Card}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; The saved theme and any leftover PDF, which would hold a real password.
Type: filesandordirs; Name: "{localappdata}\User Name\com.alawnah.passwordcard"
; The same, from version 1.2 and earlier.
Type: filesandordirs; Name: "{localappdata}\User Name\com.example.passwordcard"
Type: dirifempty; Name: "{localappdata}\User Name"
