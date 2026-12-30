[Setup]
AppId={{1CE6BE53-318A-40D3-92D9-214EAB190B36}
AppName=SmartCarRental
AppVersion=1.2.2
VersionInfoVersion=1.2.2.0
AppPublisher=SmartCarRental
DefaultDirName={localappdata}\Programs\SmartCarRental
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
DisableProgramGroupPage=yes
DisableWelcomePage=no
DisableDirPage=no
WizardStyle=modern
SetupIconFile=..\src\Kiralama.Win\Gorseller\MTK-Sedan.ico
UninstallDisplayIcon={app}\Kiralama.Win.exe
OutputBaseFilename=SmartCarRental-Setup
OutputDir=..\artifacts
Compression=lzma2/fast
SolidCompression=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userprograms}\SmartCarRental"; Filename: "{app}\Kiralama.Win.exe"; WorkingDir: "{app}"

[Run]
Filename: "{app}\Kiralama.Win.exe"; Description: "SmartCarRental uygulamasını başlat"; Flags: nowait postinstall skipifsilent
