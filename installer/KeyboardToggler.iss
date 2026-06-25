#define MyAppName "Keyboard Toggler"
#ifndef MyAppVersion
  #define MyAppVersion "1.1.0"
#endif
#define MyAppPublisher "Byron Iniotakis"
#define MyAppURL "https://iniotakis.com"
#define MyAppExeName "KeyboardToggler.exe"

[Setup]
AppId={{A2D532B1-A546-4D6E-A690-08948BFA578F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL=https://github.com/orloxgr/Numpad-Toggler
AppUpdatesURL=https://github.com/orloxgr/Numpad-Toggler/releases
DefaultDirName={localappdata}\Programs\Keyboard Toggler
DefaultGroupName=Keyboard Toggler
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=KeyboardToggler-Setup
SetupIconFile=..\assets\KeyboardToggler.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no
AppMutex=Local\KeyboardToggler.SingleInstance

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "startup"; Description: "Run Keyboard Toggler when Windows starts"; GroupDescription: "Windows startup:"; Flags: checkedonce

[Files]
Source: "..\publish\KeyboardToggler.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Keyboard Toggler"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall Keyboard Toggler"; Filename: "{uninstallexe}"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "KeyboardToggler"; ValueData: """{app}\{#MyAppExeName}"""; Tasks: startup; Flags: uninsdeletevalue

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch Keyboard Toggler"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{sys}\reg.exe"; Parameters: "delete HKCU\Software\Microsoft\Windows\CurrentVersion\Run /v KeyboardToggler /f"; Flags: runhidden; RunOnceId: "RemoveKeyboardTogglerStartup"
Filename: "{sys}\reg.exe"; Parameters: "delete ""HKCU\Software\Byron Iniotakis\Keyboard Toggler"" /f"; Flags: runhidden; RunOnceId: "RemoveKeyboardTogglerSettings"
