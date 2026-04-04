; FluentCleaner WinUI installer. Build publish output first: publish\win-x64\
; Version can be overridden: ISCC /DMyAppVersion=1.2.3 FluentCleaner.iss

#define MyAppName "FluentCleaner"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "FluentCleaner"
#define MyAppURL "https://github.com/waynegeng/FluentCleaner"
#define MyAppExeName "FluentCleaner.exe"

[Setup]
AppId={{C4E8F1A2-9B3D-4E7C-8F61-2A5B9D0E1C47}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
; ASCII-only: non-English comments break ISCC on some CI runners (UTF-8 vs ANSI).
OutputDir=setup-output
OutputBaseFilename=FluentCleaner-x64-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; PublishRoot defaults for local builds; CI passes /DPublishRoot=<absolute path with forward slashes>
#ifndef PublishRoot
#define PublishRoot "..\publish\win-x64"
#endif
Source: "{#PublishRoot}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
