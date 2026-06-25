@echo off
setlocal

where dotnet >nul 2>&1
if errorlevel 1 (
    echo .NET 8 SDK was not found.
    echo Install it from Microsoft or let GitHub Actions build the EXE.
    pause
    exit /b 1
)

set "PROJECT=%~dp0src\KeyboardToggler\KeyboardToggler.csproj"
set "PUBLISH=%~dp0publish"
set "OUTPUT=%~dp0dist"
set "INSTALLER=%~dp0installer\KeyboardToggler.iss"
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"

if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LocalAppData%\Programs\Inno Setup 6\ISCC.exe"

if exist "%OUTPUT%" rmdir /s /q "%OUTPUT%"
if exist "%PUBLISH%" rmdir /s /q "%PUBLISH%"

dotnet publish "%PROJECT%" ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:PublishTrimmed=false ^
    --output "%PUBLISH%"

if errorlevel 1 (
    echo.
    echo Build failed.
    pause
    exit /b 1
)

mkdir "%OUTPUT%"
copy /y "%PUBLISH%\KeyboardToggler.exe" "%OUTPUT%\KeyboardToggler.exe" >nul

if not exist "%ISCC%" (
    echo.
    echo Inno Setup 6 was not found.
    echo Install it with: winget install --id JRSoftware.InnoSetup -e
    pause
    exit /b 1
)

"%ISCC%" /DMyAppVersion=1.1.0 "%INSTALLER%"

if errorlevel 1 (
    echo.
    echo Installer build failed.
    pause
    exit /b 1
)

echo.
echo Build complete:
echo %OUTPUT%\KeyboardToggler.exe
echo %OUTPUT%\KeyboardToggler-Setup.exe
pause
