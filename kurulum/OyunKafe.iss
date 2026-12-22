; Oyun Kafe Otomasyonu kurulum betigi (Inno Setup 6)
; Once "kurulum\olustur.ps1" calistirilir; o betik uygulamayi yayimlar ve bu dosyayi derler.

#define Ad "Oyun Kafe Otomasyonu"
#define Surum "1.0.1"
#define Exe "OyunKafe.UI.exe"

[Setup]
AppId={{6E0B7C52-5B0C-4C35-9C64-7B1B6B0E2A41}
AppName={#Ad}
AppVersion={#Surum}
AppPublisher=Cumali Bilgiç
; Veritabani uygulama klasorunde tutuldugu icin yazma izni olan kullanici klasorune kurulur.
; Bu sayede yonetici izni de gerekmez.
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\OyunKafe
DefaultGroupName={#Ad}
DisableProgramGroupPage=yes
; Kaldirinca veritabani klasorde kalir; yeniden kurarken klasor uyarisi cikmasin
DirExistsWarning=no
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=cikti
OutputBaseFilename=OyunKafeKurulum
UninstallDisplayIcon={app}\{#Exe}
Compression=lzma2
SolidCompression=yes
LZMAUseSeparateProcess=yes
LZMANumBlockThreads=4
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Veritabani kuruluma eklenmez; ilk acilista ornek verilerle olusur, guncellemede korunur
Source: "publish\*"; DestDir: "{app}"; Excludes: "oyunkafe.db*,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#Ad}"; Filename: "{app}\{#Exe}"
Name: "{autodesktop}\{#Ad}"; Filename: "{app}\{#Exe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#Exe}"; Description: "{cm:LaunchProgram,{#Ad}}"; Flags: nowait postinstall skipifsilent
