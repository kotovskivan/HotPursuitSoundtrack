@echo off
setlocal
rem Build Hot Pursuit Soundtrack.exe with the C# compiler of .NET Framework 4.8 (built into Windows 10/11 - nothing to install).
rem Usage:  build.cmd "<folder with the EA encoder files>"
rem Result: out\Hot Pursuit Soundtrack\  (same layout as the release zip)

set "ENC=%~1"
if "%ENC%"=="" (
  echo Usage: build.cmd "path\to\encoder files"   ^(Tool.exe, libmp3lame.dll^)
  exit /b 1
)
if not exist "%ENC%\Tool.exe" (
  echo Tool.exe not found in "%ENC%" - the EA encoder comes from the Sound Editor plugin of Frosty Editor.
  exit /b 1
)
set "NET=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "WPF=%NET%\WPF"
set "HERE=%~dp0"
set "OUT=%HERE%out\Hot Pursuit Soundtrack"
mkdir "%OUT%\app\web" "%OUT%\app\encoder" 2>nul

rem The assembly name (= file name in -out) is HotPursuitSoundtrack without spaces: with spaces some antivirus engines
rem (BitDefender family) flag the exe as a false positive. The file is renamed afterwards; behavior is the same.
"%NET%\csc.exe" -nologo -optimize+ -platform:x64 -target:winexe -win32icon:"%HERE%res\app.ico" ^
  -out:"%OUT%\HotPursuitSoundtrack.exe" ^
  -r:Microsoft.CSharp.dll -r:System.Web.Extensions.dll -r:System.Drawing.dll -r:System.Windows.Forms.dll -r:System.Management.dll -r:System.IO.Compression.dll ^
  -r:"%WPF%\PresentationCore.dll" -r:"%WPF%\PresentationFramework.dll" -r:"%WPF%\WindowsBase.dll" -r:System.Xaml.dll ^
  "%HERE%src\*.cs"
if errorlevel 1 exit /b 1
move /y "%OUT%\HotPursuitSoundtrack.exe" "%OUT%\Hot Pursuit Soundtrack.exe" >nul

for %%f in (Tool.exe libmp3lame.dll) do copy /y "%ENC%\%%f" "%OUT%\app\encoder\" >nul
rem libatrac9.dll: our own empty stub (stub\, no Sony code). Do not take the file of this name from the Frosty plugin.
where gcc >nul 2>nul
if errorlevel 1 goto nogcc
pushd "%HERE%stub"
windres libatrac9.rc -O coff -o version.o
gcc -shared -Os -s -nostdlib -e DllMain -Wl,--no-insert-timestamp -o "%OUT%\app\encoder\libatrac9.dll" libatrac9.c libatrac9.def version.o
del version.o
popd
goto stubdone
:nogcc
echo libatrac9.dll: gcc is not on PATH - copy app\encoder\libatrac9.dll from the release zip
:stubdone
xcopy /e /i /y /q "%HERE%web" "%OUT%\app\web" >nul
xcopy /e /i /y /q "%HERE%docs" "%OUT%" >nul
echo Built: %OUT%
echo yt-dlp: put the official yt-dlp.exe into "%OUT%\app\"
