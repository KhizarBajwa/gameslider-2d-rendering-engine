@echo off
setlocal
cd /d "%~dp0" || exit /b 1
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\Current\Bin\MSBuild.exe`) do set "builder=%%i"
if not defined builder (
  echo Install Visual Studio MSBuild.
  exit /b 1
)
dotnet build "WindowsFormsApplication14\CSharp_Game_01.csproj" -c Debug || exit /b 1
"%builder%" PracticeProjects.slnf /p:Configuration=Debug /v:minimal
exit /b %errorlevel%
