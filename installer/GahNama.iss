#define MyAppName "گاه‌نما"
#define MyAppEnglishName "GahNama"
#ifndef MyAppVersion
  #define MyAppVersion "3.10.0"
#endif
#define MyAppPublisher "محمد شیخی - تیم ققنوس"
#define MyAppExeName "GahNama.exe"
#ifndef MyAppSourceDir
  #define MyAppSourceDir "..\src\GahNama.Modern\bin\Release\publish-v310-lite"
#endif
#ifndef MyAppOutputBaseFilename
  #define MyAppOutputBaseFilename "GahNama-Setup-" + MyAppVersion
#endif
#ifndef MyAppSelfContained
  #define MyAppSelfContained "0"
#endif

[Setup]
AppId={{416F6AAF-A162-413B-BE6C-D88491EBE34F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://quqnoos.ir
AppSupportURL=https://quqnoos.ir
AppSupportPhone=09359006837
AppUpdatesURL=https://quqnoos.ir
AppContact=محمد شیخی | 09359006837
AppCopyright=© 2026 محمد شیخی - تیم ققنوس
AppComments=گاه‌نما؛ تقویم شمسی، اوقات شرعی و رادیوی رسمی ایران، ساخته محمد شیخی و تیم ققنوس
DefaultDirName={localappdata}\Programs\{#MyAppEnglishName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename={#MyAppOutputBaseFilename}
SetupIconFile=..\src\GahNama.Modern\Assets\GahNama.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
VersionInfoVersion={#MyAppVersion}.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=گاه‌نما - ساخته محمد شیخی از تیم ققنوس
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}
VersionInfoCopyright=© 2026 محمد شیخی - تیم ققنوس
WizardStyle=modern dynamic
WizardSmallImageFile=..\assets\Brand\GahNama-logo.png
LicenseFile=..\docs\TERMS-INSTALLER-FA.txt
InfoBeforeFile=..\docs\INSTALLER-INFO-FA.txt
InfoAfterFile=..\docs\INSTALLER-AFTER-FA.txt
Compression=lzma2
SolidCompression=no
CloseApplications=yes
CloseApplicationsFilter={#MyAppExeName}
SetupLogging=yes
MinVersion=10.0.14393
ArchitecturesAllowed=x64compatible

[Languages]
Name: "farsi"; MessagesFile: "Farsi.isl"

[Messages]
#if MyAppSelfContained == "1"
farsi.WelcomeLabel2=گاه‌نما {#MyAppVersion}؛ نسخه کامل با مرکز اطلاعات داخلی، اوقات شرعی محلی و رادیوی استان‌محور پایدار برای ویندوز ۱۰ و ۱۱ نسخه ۶۴ بیتی.%n%nرادیو به اینترنت نیاز دارد؛ سایر امکانات آفلاین هستند و نیازی به نصب جداگانه .NET نیست.%n%nمالک و سازنده: محمد شیخی%nبرند و تیم توسعه: ققنوس%nوب‌سایت رسمی: quqnoos.ir%nپشتیبانی: 09359006837
#else
farsi.WelcomeLabel2=گاه‌نما {#MyAppVersion}؛ ویجت سبک با مرکز اطلاعات داخلی، اوقات شرعی محلی و رادیوی استان‌محور پایدار.%n%nنسخه سبک؛ نیازمند Microsoft .NET Desktop Runtime 8 نسخه ۶۴ بیتی؛ رادیو نیازمند اینترنت%n%nمالک و سازنده: محمد شیخی%nبرند و تیم توسعه: ققنوس%nوب‌سایت رسمی: quqnoos.ir%nپشتیبانی: 09359006837
#endif
farsi.BeveledLabel=محمد شیخی • تیم ققنوس • quqnoos.ir • 09359006837

[Tasks]
Name: "desktopicon"; Description: "ایجاد میان‌بر روی دسکتاپ"; GroupDescription: "میان‌برها:"; Flags: unchecked
Name: "startup"; Description: "اجرای خودکار گاه‌نما همراه با ویندوز"; GroupDescription: "راه‌اندازی:"; Flags: checkedonce

[Files]
Source: "{#MyAppSourceDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.xml"; Flags: ignoreversion recursesubdirs createallsubdirs

[InstallDelete]
; Version 3.0 was self-contained. Remove its bundled runtime before the lightweight upgrade.
Type: filesandordirs; Name: "{app}\*"

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}\معرفی محصول"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--product-info Product"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}\راهنمای نصب"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--product-info Install"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}\حریم خصوصی"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--product-info Privacy"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}\شرایط استفاده"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--product-info Terms"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}\وب‌سایت رسمی ققنوس"; Filename: "https://quqnoos.ir"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "GahNama"; ValueData: """{app}\{#MyAppExeName}"" --background"; Tasks: startup; Flags: uninsdeletevalue

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "اجرای گاه‌نما"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[Code]
#if MyAppSelfContained == "0"
function HasDesktopRuntime8: Boolean;
var
  FindRec: TFindRec;
begin
  Result := FindFirst(
    ExpandConstant('{pf64}\dotnet\shared\Microsoft.WindowsDesktop.App\8.*'),
    FindRec);
  if Result then
    FindClose(FindRec);
end;

function InitializeSetup: Boolean;
var
  ErrorCode: Integer;
begin
  Result := True;
  if HasDesktopRuntime8 then
    Exit;

  if MsgBox(
    'برای اجرای نسخه سبک گاه‌نما، Microsoft .NET Desktop Runtime 8 لازم است.' + #13#10 + #13#10 +
    'آیا دانلود رسمی مایکروسافت باز شود؟ پس از نصب Runtime، نصاب گاه‌نما را دوباره اجرا کنید.',
    mbConfirmation, MB_YESNO) = IDYES then
  begin
    ShellExec('open',
      'https://aka.ms/dotnet/8.0/windowsdesktop-runtime-win-x64.exe',
      '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
  end;
  Result := False;
end;
#endif

