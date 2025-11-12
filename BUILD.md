# Panduan Build CallAirDrop Plugin

## Prerequisites

Sebelum build, pastikan Anda sudah memiliki:

1. **.NET Framework 4.8** atau lebih tinggi
2. **Visual Studio 2019/2022** atau **.NET SDK**
3. **Assembly-CSharp.dll** dari Unturned (untuk referensi)

## Cara Build Manual

### Metode 1: Visual Studio (Recommended)

1. **Buka Project**
   ```
   Buka CallAirDrop.csproj di Visual Studio
   ```

2. **Restore NuGet Packages**
   - Visual Studio akan otomatis restore packages saat pertama kali membuka project
   - Atau klik kanan project → "Restore NuGet Packages"

3. **Build**
   - Tekan `Ctrl+Shift+B` atau
   - Menu: Build → Build Solution
   - Atau klik kanan project → Build

4. **Hasil Build**
   - DLL akan ada di: `bin/Debug/net48/CallAirDrop.dll` (Debug mode)
   - Atau: `bin/Release/net48/CallAirDrop.dll` (Release mode)

### Metode 2: Command Line (dotnet CLI)

```bash
# Navigate ke folder project
cd CallAirDrop

# Restore packages
dotnet restore

# Build Debug
dotnet build --configuration Debug

# Build Release
dotnet build --configuration Release
```

### Metode 3: MSBuild (Command Line)

```bash
# Build Debug
msbuild CallAirDrop.csproj /p:Configuration=Debug /t:Build

# Build Release
msbuild CallAirDrop.csproj /p:Configuration=Release /t:Build

# Build dengan parallel
msbuild CallAirDrop.csproj /p:Configuration=Release /t:Build /m
```

### Metode 4: PowerShell Script

Jalankan script `build.ps1`:

```powershell
.\build.ps1
```

## Build dengan GitHub Actions

### Setup

1. **Push code ke GitHub repository**

2. **Tambahkan Assembly-CSharp.dll** (opsional untuk CI/CD)
   - Upload sebagai GitHub Secret atau artifact
   - Atau skip step ini jika tidak diperlukan untuk build di CI

3. **Workflow akan otomatis jalan** ketika:
   - Push ke branch `main`, `master`, atau `develop`
   - Pull request dibuat
   - Manual trigger via `workflow_dispatch`

### Download Artifacts dari GitHub Actions

1. Go to **Actions** tab di GitHub repository
2. Pilih workflow run yang berhasil
3. Scroll ke bawah ke bagian **Artifacts**
4. Download `CallAirDrop-Plugin`

## Troubleshooting Build

### Error: Assembly-CSharp.dll tidak ditemukan

**Solusi:**
```bash
# Copy file dari Unturned installation
# Dari: Unturned_Data/Managed/Assembly-CSharp.dll
# Ke:   CallAirDrop/temporal/Assembly-CSharp.dll

# Buat folder temporal jika belum ada
mkdir CallAirDrop\temporal
copy "C:\Path\To\Unturned\Unturned_Data\Managed\Assembly-CSharp.dll" "CallAirDrop\temporal\"
```

### Error: NuGet packages tidak ter-restore

**Solusi:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore lagi
dotnet restore
```

### Error: Target framework tidak ditemukan

**Solusi:**
- Install .NET Framework 4.8 Developer Pack
- Download: https://dotnet.microsoft.com/download/dotnet-framework/net48

### Error: MSBuild tidak ditemukan

**Solusi:**
- Install Visual Studio Build Tools
- Atau gunakan Visual Studio yang sudah include MSBuild
- Atau install .NET SDK yang include MSBuild

## Build Scripts

### Windows (build.bat)

```batch
@echo off
echo Building CallAirDrop Plugin...

if not exist "temporal\Assembly-CSharp.dll" (
    echo Warning: Assembly-CSharp.dll not found in temporal folder!
    echo Please copy it from Unturned_Data/Managed/
    pause
)

dotnet restore
dotnet build --configuration Release

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build successful!
    echo DLL location: bin\Release\net48\CallAirDrop.dll
) else (
    echo.
    echo Build failed!
)

pause
```

### PowerShell (build.ps1)

```powershell
Write-Host "Building CallAirDrop Plugin..." -ForegroundColor Cyan

if (-not (Test-Path "temporal\Assembly-CSharp.dll")) {
    Write-Host "Warning: Assembly-CSharp.dll not found in temporal folder!" -ForegroundColor Yellow
    Write-Host "Please copy it from Unturned_Data/Managed/" -ForegroundColor Yellow
}

Write-Host "Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to restore packages!" -ForegroundColor Red
    exit 1
}

Write-Host "Building plugin (Release)..." -ForegroundColor Cyan
dotnet build --configuration Release

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nBuild successful!" -ForegroundColor Green
    Write-Host "DLL location: bin\Release\net48\CallAirDrop.dll" -ForegroundColor Green
} else {
    Write-Host "`nBuild failed!" -ForegroundColor Red
    exit 1
}
```

## Build untuk Release

### Persiapan Release

1. **Update Version**
   ```xml
   <!-- Di CallAirDrop.csproj -->
   <Version>1.0.0</Version>
   ```

2. **Build Release**
   ```bash
   dotnet build --configuration Release
   ```

3. **Test DLL**
   - Copy ke server test
   - Test semua fitur
   - Pastikan tidak ada error

4. **Package Release**
   ```
   CallAirDrop/
   ├── CallAirDrop.dll
   ├── CallAirDropItems.xml.example
   ├── README.md
   └── SETUP.md
   ```

### GitHub Release

1. **Create Tag**
   ```bash
   git tag -a v1.0.0 -m "Release version 1.0.0"
   git push origin v1.0.0
   ```

2. **Create Release di GitHub**
   - Go to Releases → New release
   - Pilih tag yang baru dibuat
   - Upload DLL dan file pendukung
   - Atau biarkan GitHub Actions otomatis build dan upload

## Tips Build

1. **Selalu build Release untuk production**
   - Debug build lebih besar dan lebih lambat
   - Release build dioptimasi untuk production

2. **Test setelah build**
   - Jangan langsung deploy ke production
   - Test di server development dulu

3. **Versioning**
   - Update version di .csproj setiap release
   - Gunakan semantic versioning (MAJOR.MINOR.PATCH)

4. **Backup**
   - Backup DLL sebelum update
   - Simpan versi lama untuk rollback jika perlu

## Next Steps

Setelah build berhasil:
1. Copy DLL ke folder `Plugins/` di server
2. Setup konfigurasi `CallAirDropItems.xml`
3. Test plugin di server
4. Monitor logs untuk error

Good luck! 🚀

