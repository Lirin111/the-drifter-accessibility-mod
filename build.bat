@echo off
REM Build script for The Drifter Accessibility Mod
REM This script compiles the mod DLL using MSBuild

echo ================================================
echo   The Drifter Accessibility Mod - Build Script
echo ================================================
echo.

REM Set variables
set PROJECT_NAME=TheDrifterAccessibility
set PROJECT_FILE=%PROJECT_NAME%.csproj
set OUTPUT_DIR=bin\Release\net472
set GAME_DIR=E:\Steam\steamapps\common\The Drifter
set MODS_DIR=%GAME_DIR%\Mods

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 6.0 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [1/4] Cleaning previous build...
dotnet clean %PROJECT_FILE% -c Release
if errorlevel 1 (
    echo ERROR: Clean failed!
    pause
    exit /b 1
)

echo.
echo [2/4] Building mod...
dotnet build %PROJECT_FILE% -c Release
if errorlevel 1 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)

echo.
echo [3/4] Copying DLL to Mods folder...
if not exist "%MODS_DIR%" (
    echo Creating Mods directory...
    mkdir "%MODS_DIR%"
)

copy /Y "%OUTPUT_DIR%\%PROJECT_NAME%.dll" "%MODS_DIR%\" >nul
if errorlevel 1 (
    echo WARNING: Could not copy to Mods folder. Please copy manually.
) else (
    echo Successfully copied %PROJECT_NAME%.dll to Mods folder
)

echo.
echo [4/4] Copying dependencies to game folder...
copy /Y "..\Tolk.dll" "%GAME_DIR%\" >nul
copy /Y "..\nvdaControllerClient32.dll" "%GAME_DIR%\" >nul
copy /Y "..\nvdaControllerClient64.dll" "%GAME_DIR%\" >nul

if errorlevel 1 (
    echo WARNING: Could not copy dependencies. Please copy manually.
) else (
    echo Successfully copied dependencies to game folder
)

echo.
echo ================================================
echo   Build Complete!
echo ================================================
echo.
echo Output: %OUTPUT_DIR%\%PROJECT_NAME%.dll
echo Installed to: %MODS_DIR%\%PROJECT_NAME%.dll
echo.
echo You can now launch The Drifter with MelonLoader!
echo.
pause
