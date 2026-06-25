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
set "OUTPUT=%~dp0dist"

if exist "%OUTPUT%" rmdir /s /q "%OUTPUT%"

dotnet publish "%PROJECT%" ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:PublishTrimmed=false ^
    --output "%OUTPUT%"

if errorlevel 1 (
    echo.
    echo Build failed.
    pause
    exit /b 1
)

echo.
echo Build complete:
echo %OUTPUT%\KeyboardToggler.exe
pause
