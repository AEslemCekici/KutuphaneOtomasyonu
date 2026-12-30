#define AppName "Kütüphane Otomasyonu"
#define AppVersion "1.0.0"
#define AppPublisher "Ayşe Eslem ÇEKİCİ"
#define AppExe "Kutuphane.UI.exe"
#define ProjectDir "C:\Users\ASUS\source\repos\KutuphaneOtomasyonu\Kutuphane.UI"
#define SourceDir ProjectDir + "\bin\Release\net10.0-windows\publish\win-x64"

[Setup]
AppId={{6B1F2C3A-8D4E-4F7A-9C21-3E5D7A9B1C42}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\Kutuphane Otomasyonu
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir=C:\Users\ASUS\KutuphaneKurulum
OutputBaseFilename=KutuphaneOtomasyonu_Kurulum
SetupIconFile={#ProjectDir}\Uygulama.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
UninstallDisplayIcon={app}\{#AppExe}

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Gerçek appsettings.json (API anahtarı içerir) kuruluma alınmaz
Source: "{#SourceDir}\*"; DestDir: "{app}"; Excludes: "appsettings.json"; Flags: ignoreversion recursesubdirs createallsubdirs
; Yerine anahtarsız örnek ayar dosyası appsettings.json adıyla kurulur
Source: "{#ProjectDir}\appsettings.ornek.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
begin
  Result := True;
  if not RegKeyExists(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions') then
    MsgBox('Bu program SQL Server LocalDB gerektirir ve bilgisayarınızda LocalDB bulunamadı.' + #13#10 + #13#10 +
      'Kurulum devam edecek; programı çalıştırmadan önce Microsoft''un sitesinden SQL Server Express LocalDB''yi kurmanız gerekir.',
      mbInformation, MB_OK);
end;