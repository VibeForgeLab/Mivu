[Setup]
AppId=VibeForgeLab.Mivu
AppName=Mivu
AppVersion=1.7.0
VersionInfoVersion=1.7.0.0
AppPublisher=VibeForgeLab
AppPublisherURL=https://github.com/VibeForgeLab/Mivu
DefaultDirName={localappdata}\Programs\Mivu
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
WizardStyle=modern
SetupIconFile=src\Assets\mivu.ico
UninstallDisplayIcon={app}\mivu.ico
OutputBaseFilename=MivuSetup
OutputDir=dist
Compression=lzma2/fast
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
AllowNoIcons=yes
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "chinese"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
[Files]
Source: "artifacts\portable\Mivu.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "example.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE*"; DestDir: "{app}"; Flags: ignoreversion
Source: "src\Assets\mivu.ico"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\Mivu"; Filename: "{app}\Mivu.exe"; IconFilename: "{app}\mivu.ico"
Name: "{userdesktop}\Mivu"; Filename: "{app}\Mivu.exe"; IconFilename: "{app}\mivu.ico"; Tasks: desktopicon
[Run]
Filename: "{app}\Mivu.exe"; Description: "{cm:LaunchProgram,Mivu}"; Flags: nowait postinstall skipifsilent
Filename: "{app}\Mivu.exe"; Flags: nowait; Check: IsUpdate
[Code]
function IsUpdate: Boolean;
begin
  Result := ExpandConstant('{param:UPDATE|0}') = '1';
end;

