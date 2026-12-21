; 应龙工具箱 Inno Setup 安装脚本
; 由 tools\release.ps1 调用；标准安装版额外定义 IncludeSource 以打包全部源码。

#ifndef MyVersion
  #define MyVersion "1.1.0"
#endif

#define MyAppName "应龙工具箱"
#define MyAppExeName "YingLongToolbox.exe"

[Setup]
AppId={{8F3E42B1-7C2A-4D6E-9B51-3A6D2E8C4F10}
AppName={#MyAppName}
AppVersion={#MyVersion}
AppVerName={#MyAppName} {#MyVersion}
AppPublisher=YingLong
VersionInfoVersion={#MyVersion}.0
VersionInfoTextVersion={#MyVersion}
VersionInfoProductTextVersion={#MyVersion}
VersionInfoProductName={#MyAppName}
VersionInfoCompany=YingLong
VersionInfoDescription={#MyAppName} 安装程序
DefaultDirName={autopf}\应龙工具箱
DefaultGroupName=应龙工具箱
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=应龙工具箱-{#MyVersion}-标准安装版
SetupIconFile=..\shell\YingLongToolbox\app.ico
WizardImageFile=assets\yinglong-wizard-large.png
WizardSmallImageFile=assets\yinglong-wizard-small.png
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no
AppMutex=Local\YingLongToolbox.SingleInstance,Local\YingLongService.Single
ShowLanguageDialog=yes
LanguageDetectionMethod=uilanguage
#ifdef EnableYingLongSign
SignTool=YingLongSign
SignedUninstaller=yes
#endif

[Languages]
Name: "chinesesimplified"; MessagesFile: "Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
chinesesimplified.AdditionalTasks=附加任务:
english.AdditionalTasks=Additional tasks:
chinesesimplified.CreateDesktopShortcut=创建桌面快捷方式
english.CreateDesktopShortcut=Create a desktop shortcut
chinesesimplified.LaunchApplication=启动应龙工具箱
english.LaunchApplication=Launch YingLong Toolbox

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopShortcut}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: checkedonce

[Files]
Source: "..\_build\stage\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\README.md"; DestDir: "{app}\文档"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}\文档"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "..\CHANGELOG.md"; DestDir: "{app}\文档"; Flags: ignoreversion
Source: "..\CONTRIBUTING.md"; DestDir: "{app}\文档"; Flags: ignoreversion
Source: "..\开源说明.md"; DestDir: "{app}\文档"; Flags: ignoreversion
Source: "..\docs\使用说明.md"; DestDir: "{app}\文档"; Flags: ignoreversion
#ifdef IncludeSource
Source: "..\_build\source\应龙工具箱-{#MyVersion}-源码.zip"; DestDir: "{app}\源码"; Flags: ignoreversion
#endif

[Icons]
Name: "{group}\应龙工具箱"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\app.ico"
Name: "{autodesktop}\应龙工具箱"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\app.ico"; Tasks: desktopicon

[Run]
Filename: "{sys}\ie4uinit.exe"; Parameters: "-show"; Flags: runhidden waituntilterminated skipifdoesntexist
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchApplication}"; Flags: nowait postinstall skipifsilent

[Code]
const
  RunKeyPath = 'Software\Microsoft\Windows\CurrentVersion\Run';
  RunValueName = 'YingLongToolbox';

function ExtractAutoStartPath(const Command: String): String;
var
  S: String;
  P: Integer;
begin
  S := Trim(Command);
  Result := '';
  if S = '' then
    Exit;

  if S[1] = '"' then
  begin
    P := Pos('"', Copy(S, 2, Length(S) - 1));
    if P > 0 then
      Result := Copy(S, 2, P - 1)
    else
      Result := S;
  end
  else
  begin
    P := Pos(' --', S);
    if P > 0 then
      Result := Trim(Copy(S, 1, P - 1))
    else
      Result := S;
  end;

  Result := Trim(Result);
end;

function IsInsideInstallDir(const TargetPath, InstallDir: String): Boolean;
begin
  Result := (TargetPath <> '') and
    (Pos(UpperCase(InstallDir), UpperCase(TargetPath)) = 1);
end;

procedure RemoveInstallDirAutoStart;
var
  Command, TargetPath, InstallDir: String;
begin
  InstallDir := AddBackslash(ExpandConstant('{app}'));
  if not RegQueryStringValue(HKEY_CURRENT_USER, RunKeyPath, RunValueName, Command) then
    Exit;

  TargetPath := ExtractAutoStartPath(Command);
  if IsInsideInstallDir(TargetPath, InstallDir) then
    RegDeleteValue(HKEY_CURRENT_USER, RunKeyPath, RunValueName);
end;

procedure KillInstalledProcesses(const ExeName: String);
var
  Locator, Service, Processes, Process: Variant;
  InstallDir, ProcessPath: String;
  I: Integer;
begin
  InstallDir := AddBackslash(ExpandConstant('{app}'));

  try
    Locator := CreateOleObject('WbemScripting.SWbemLocator');
    Service := Locator.ConnectServer('.', 'root\CIMV2');
    Processes := Service.ExecQuery(
      'SELECT ExecutablePath FROM Win32_Process WHERE Name = ''' + ExeName +
      ''' AND ExecutablePath IS NOT NULL');

    for I := 0 to Processes.Count - 1 do
    begin
      Process := Processes.ItemIndex(I);
      ProcessPath := Process.ExecutablePath;
      if IsInsideInstallDir(ProcessPath, InstallDir) then
        Process.Terminate(0);
    end;
  except
    Log('结束安装目录内进程失败：' + GetExceptionMessage);
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
  begin
    KillInstalledProcesses('YingLongService.exe');
    KillInstalledProcesses('YingLongToolbox.exe');
    Sleep(1200);
  end
  else if CurUninstallStep = usPostUninstall then
    RemoveInstallDirAutoStart;
end;