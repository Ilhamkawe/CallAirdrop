@echo off
echo ========================================
echo Building CallAirDrop Plugin
echo ========================================
echo.

REM Check if Assembly-CSharp.dll exists
if not exist "temporal\Assembly-CSharp.dll" (
    echo [WARNING] Assembly-CSharp.dll not found in temporal folder!
    echo Please copy it from Unturned installation:
    echo   From: Unturned_Data\Managed\Assembly-CSharp.dll
    echo   To:   CallAirDrop\temporal\Assembly-CSharp.dll
    echo.
    echo Press any key to continue anyway...
    pause > nul
)

echo [1/3] Restoring NuGet packages...
dotnet restore
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Failed to restore NuGet packages!
    pause
    exit /b 1
)

echo [2/3] Building plugin (Release configuration)...
dotnet build --configuration Release
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Build failed!
    pause
    exit /b 1
)

echo [3/3] Build completed successfully!
echo.
echo DLL location: bin\Release\net48\CallAirDrop.dll
echo.
echo Next steps:
echo 1. Copy CallAirDrop.dll to server Plugins folder
echo 2. Copy CallAirDropItems.xml.example and rename to CallAirDropItems.xml
echo 3. Edit CallAirDropItems.xml with your item configurations
echo 4. Restart server or reload plugin
echo.
pause

