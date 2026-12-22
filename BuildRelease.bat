@echo off
rem ---------------------------------------------------------------------------------------------
rem BuildRelease.bat  (D:\repos\GreenFlashSoftware.WinForms\)
rem 2026-12-21 (George): rebuilds GreenFlashSoftware.WinForms in RELEASE; the csproj's Release build copies
rem GreenFlashSoftware.WinForms.dll to D:\repos\CommonGFSLibraries\ (the folder every app references).
rem Uses the .NET SDK's "dotnet build" (no Visual Studio needed). Rebuild the apps afterwards to pick it up.
rem ---------------------------------------------------------------------------------------------
setlocal
cd /d "%~dp0"

echo Rebuilding GreenFlashSoftware.WinForms in Release ...
dotnet build "GreenFlashSoftware.WinForms.csproj" -c Release --no-incremental -nologo -v minimal
if errorlevel 1 (
    echo.
    echo BUILD FAILED -- see the errors above.
    pause
    exit /b 1
)

echo.
echo Build OK. The shared copy:
dir /T:W "..\CommonGFSLibraries\GreenFlashSoftware.WinForms.dll" | find "GreenFlashSoftware.WinForms.dll"

echo.
pause
endlocal
