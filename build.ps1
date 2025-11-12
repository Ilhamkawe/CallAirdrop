# Build script for CallAirDrop Plugin
# Usage: .\build.ps1

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Building CallAirDrop Plugin" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Assembly-CSharp.dll exists
if (-not (Test-Path "temporal\Assembly-CSharp.dll")) {
    Write-Host "[WARNING] Assembly-CSharp.dll not found in temporal folder!" -ForegroundColor Yellow
    Write-Host "Please copy it from Unturned installation:" -ForegroundColor Yellow
    Write-Host "  From: Unturned_Data\Managed\Assembly-CSharp.dll" -ForegroundColor Yellow
    Write-Host "  To:   CallAirDrop\temporal\Assembly-CSharp.dll" -ForegroundColor Yellow
    Write-Host ""
    $continue = Read-Host "Press Enter to continue anyway (or Ctrl+C to cancel)"
}

# Step 1: Restore NuGet packages
Write-Host "[1/3] Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore

if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Failed to restore NuGet packages!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Step 2: Build plugin
Write-Host "[2/3] Building plugin (Release configuration)..." -ForegroundColor Cyan
dotnet build --configuration Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Build failed!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Step 3: Success
Write-Host "[3/3] Build completed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "DLL location: bin\Release\net48\CallAirDrop.dll" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Copy CallAirDrop.dll to server Plugins folder"
Write-Host "2. Copy CallAirDropItems.xml.example and rename to CallAirDropItems.xml"
Write-Host "3. Edit CallAirDropItems.xml with your item configurations"
Write-Host "4. Restart server or reload plugin"
Write-Host ""

Read-Host "Press Enter to exit"

