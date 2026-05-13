; Inno Setup script for Motion AI (GestureControlUI)
#define MyAppName "Motion AI"
#define MyAppExe "GestureControlUI.exe"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Motion AI"
#define PublishDir GetEnv('PublishDir')
#define DistDir GetEnv('DistDir')

[Setup]
AppId={{2BFB3E5D-0C4E-4F3C-9A8E-6F25D0A1D123}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={pf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir={#DistDir}
OutputBaseFilename=GestureControlUI-Setup
Compression=lzma2
SolidCompression=yes
DisableDirPage=no
DisableProgramGroupPage=no
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
SetupIconFile=..\assets\motionai.ico
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages/Turkish.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"
Name: "{commondesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ekstra görevler:"; Flags: unchecked

[Run]
Filename: "{app}\{#MyAppExe}"; Description: "{#MyAppName} uygulamasını çalıştır"; Flags: nowait postinstall skipifsilent
