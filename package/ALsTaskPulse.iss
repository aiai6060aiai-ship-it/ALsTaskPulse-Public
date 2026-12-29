; SPDX-License-Identifier: MPL-2.0
; Build with tools/Build-Setup.ps1 and the matching public portable archive.
#define Product "ALsTaskPulse"
#define Binary "ALsTaskPulse.exe"
#define ProjectURL "https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public"

[Setup]
AppId=ALsTaskPulse.Desktop.User.x64
AppName={#Product}
AppVersion={#ReleaseVersion}
AppPublisher=ALsTaskPulse contributors
AppPublisherURL={#ProjectURL}
AppSupportURL={#ProjectURL}/issues
AppUpdatesURL={#ProjectURL}/releases
VersionInfoVersion={#ReleaseVersion}.0
VersionInfoDescription=ALsTaskPulse 安装程序
VersionInfoCopyright=Copyright (c) ALsTaskPulse contributors
OutputBaseFilename=ALsTaskPulse-{#ReleaseVersion}-win-x64-Setup
SetupIconFile=..\src\Assets\Pulse.ico
SetupArchitecture=x64
ArchitecturesAllowed=x64os
MinVersion=10.0.19041
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\{#Product}
DefaultGroupName={#Product}
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableWelcomePage=yes
DisableReadyPage=yes
WizardStyle=modern dynamic
WizardSmallImageFile=..\src\Assets\Logo44.png
LicenseFile={#Stage}\Components.txt
UninstallDisplayName={#Product} {#ReleaseVersion} (EXE)
UninstallDisplayIcon={app}\{#Binary}
Compression=lzma2/fast
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
SetupMutex=ALsTaskPulse.Desktop.User.Setup

[Languages]
Name: "zhCN"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Messages]
WizardLicense=安装 ALsTaskPulse {#ReleaseVersion}
LicenseLabel=Windows x64  ·  仅为当前用户安装，无需导入证书。
LicenseLabel3=安装包内含 .NET 运行时和 Windows SDK 组件。以下条款仅适用于相应的微软组件。
LicenseAccepted=我同意上述微软组件的使用条款(&A)
LicenseNotAccepted=我不同意(&D)
WizardSelectTasks=安装选项
SelectTasksDesc=仅为当前 Windows 用户安装，无需导入证书。
SelectTasksLabel2=安装完成后，可从开始菜单启动 ALsTaskPulse。程序默认随 Windows 登录启动，可在程序设置中关闭。
FinishedHeadingLabel=ALsTaskPulse 已安装
FinishedLabel=没有活动任务时面板会自动隐藏。右键单击系统托盘图标，即可打开设置或皮肤管理。%n%n如有其他版本正在运行，请先从托盘退出，再从开始菜单启动本版。

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式 ALsTaskPulse (EXE)"; Check: MayAddDesktopIcon

[Files]
Source: "{#Stage}\ALsTaskPulse\{#Binary}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Stage}\ALsTaskPulse\Legal\*"; DestDir: "{app}\Legal"; Flags: ignoreversion recursesubdirs
Source: "compiler:license.txt"; DestDir: "{app}\Legal\licenses"; DestName: "Inno-Setup.txt"; Flags: ignoreversion

[Icons]
Name: "{group}\{#Product} (EXE)"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"
Name: "{userdesktop}\{#Product} (EXE)"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#Binary}"; WorkingDir: "{app}"; Description: "{cm:LaunchProgram,{#Product}}"; Flags: nowait postinstall skipifsilent; Check: CanStart

[Code]
function MayAddDesktopIcon: Boolean;
begin
  Result := not FileExists(ExpandConstant('{userdesktop}\{#Product} (EXE).lnk'));
end;

function CanStart: Boolean;
begin
  Result := not CheckForMutexes('Local\ALsTaskPulse.Single');
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Key, Command, InstalledCommand: String;
begin
  if CurUninstallStep <> usPostUninstall then
    Exit;
  { The portable program can own this same value. Remove only our exact command. }
  Key := 'Software\Microsoft\Windows\CurrentVersion\Run';
  InstalledCommand := '"' + ExpandConstant('{app}\{#Binary}') + '" --login';
  if RegQueryStringValue(HKCU, Key, '{#Product}', Command) then
    if CompareText(Command, InstalledCommand) = 0 then
      RegDeleteValue(HKCU, Key, '{#Product}');
end;
