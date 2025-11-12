# Checklist: Yang Harus Disiapkan untuk Plugin CallAirDrop

## ✅ File yang Sudah Dibuat

### Core Plugin Files
- [x] `CallAirDrop.csproj` - Project file untuk build
- [x] `CallAirDropPlugin.cs` - Plugin utama dengan event handler
- [x] `CallAirDropConfiguration.cs` - Konfigurasi RocketMod

### Models
- [x] `Models/CallAirDropItem.cs` - Model untuk item yang bisa memanggil airdrop
- [x] `Models/CallAirDropConfiguration.cs` - Model untuk konfigurasi XML

### Components
- [x] `Components/ThrownItemComponent.cs` - Component untuk melacak item yang dilempar

### Documentation
- [x] `README.md` - Dokumentasi lengkap plugin
- [x] `SETUP.md` - Panduan setup dan troubleshooting
- [x] `CHECKLIST.md` - File ini

### Config Example
- [x] `CallAirDropItems.xml.example` - Contoh file konfigurasi

---

## ⚠️ Yang Harus Anda Siapkan

### 1. **Assembly-CSharp.dll** (WAJIB)
- **Lokasi:** `Unturned_Data/Managed/Assembly-CSharp.dll`
- **Tujuan:** Copy ke `CallAirDrop/temporal/Assembly-CSharp.dll`
- **Cara:**
  1. Buka folder instalasi Unturned
  2. Masuk ke `Unturned_Data/Managed/`
  3. Copy file `Assembly-CSharp.dll`
  4. Paste ke folder `CallAirDrop/temporal/` (buat folder jika belum ada)

### 2. **Visual Studio atau .NET SDK** (WAJIB)
- **Pilihan 1:** Visual Studio 2019/2022 Community (Recommended)
  - Download: https://visualstudio.microsoft.com/
  - Install workload: ".NET desktop development"
  
- **Pilihan 2:** .NET SDK + Editor
  - Download .NET Framework 4.8 Developer Pack
  - Gunakan editor seperti VS Code atau Rider

### 3. **RocketMod 3.x** (WAJIB untuk testing)
- Plugin ini dibuat untuk RocketMod 3.x
- Pastikan server Anda sudah terinstall RocketMod
- Download dari: https://rocketmod.net/

### 4. **NuGet Packages** (Otomatis saat build)
- `Lib.Harmony` Version 2.2.2
- `RestoreMonarchy.RocketRedist` Version 3.*

---

## 📋 Langkah-Langkah Setup

### Step 1: Siapkan Dependencies
```bash
# 1. Copy Assembly-CSharp.dll
# Dari: Unturned_Data/Managed/Assembly-CSharp.dll
# Ke:   CallAirDrop/temporal/Assembly-CSharp.dll

# 2. Pastikan .NET Framework 4.8 terinstall
# 3. Pastikan Visual Studio atau .NET SDK terinstall
```

### Step 2: Build Plugin
```bash
# Via Visual Studio:
# 1. Buka CallAirDrop.csproj
# 2. Restore NuGet Packages (otomatis)
# 3. Build Solution (Ctrl+Shift+B)

# Via Command Line:
dotnet restore
dotnet build
```

### Step 3: Install ke Server
```bash
# 1. Copy CallAirDrop.dll ke folder Plugins/
# 2. Copy CallAirDropItems.xml.example ke folder plugin
# 3. Rename menjadi CallAirDropItems.xml
# 4. Edit CallAirDropItems.xml sesuai kebutuhan
```

### Step 4: Test
```bash
# 1. Start server
# 2. Join server
# 3. Spawn item: /item 263
# 4. Lempar item
# 5. Tunggu airdrop muncul
```

---

## 🔍 Informasi Penting

### Item ID yang Umum Digunakan untuk Test
- **263** - Green Smoke (Throwable, ada di semua map)
- **264** - Red Smoke (Throwable)
- **265** - Blue Smoke (Throwable)

### Airdrop ID yang Umum
- **541** - Default airdrop untuk map Washington
- **542** - Airdrop alternatif (tergantung map)

### Cara Mengetahui Item ID
1. Gunakan plugin ItemList atau ItemSpawner
2. Cek database Unturned
3. Test dengan command `/item [id]`

### Cara Mengetahui Airdrop ID
1. Cek file konfigurasi map
2. Gunakan plugin AirdropManager3 sebagai referensi
3. Test dengan ID yang umum (541, 542)

---

## 🐛 Troubleshooting

### Error: Assembly-CSharp.dll tidak ditemukan
- **Solusi:** Copy file dari Unturned_Data/Managed/ ke temporal/

### Error: NuGet packages tidak ter-restore
- **Solusi:** 
  ```bash
  dotnet restore
  ```
  Atau di Visual Studio: Right-click project → Restore NuGet Packages

### Error: Build gagal
- **Solusi:** 
  1. Pastikan .NET Framework 4.8 terinstall
  2. Pastikan Assembly-CSharp.dll ada di temporal/
  3. Cek error message di Output window

### Plugin tidak load di server
- **Solusi:**
  1. Pastikan RocketMod 3.x terinstall
  2. Pastikan .NET Framework 4.8 terinstall di server
  3. Cek console untuk error message

### Item tidak terdeteksi
- **Solusi:**
  1. Pastikan ItemId di config benar
  2. Pastikan item adalah throwable item
  3. Cek console log untuk debug message

---

## 📝 Notes

- Plugin ini menggunakan event `UseableThrowable.onThrowableSpawned` untuk mendeteksi item yang dilempar
- Item harus berhenti bergerak selama 2 detik sebelum airdrop dipanggil
- Airdrop akan muncul tepat di posisi dimana item tersebut mendarat
- Broadcast message akan otomatis dikirim ke semua pemain (jika diaktifkan)

---

## ✅ Checklist Final

Sebelum mulai build, pastikan:
- [ ] Assembly-CSharp.dll sudah di-copy ke temporal/
- [ ] Visual Studio atau .NET SDK sudah terinstall
- [ ] .NET Framework 4.8 sudah terinstall
- [ ] RocketMod 3.x sudah terinstall di server (untuk testing)
- [ ] File CallAirDropItems.xml sudah dikonfigurasi
- [ ] Sudah tahu Item ID yang akan digunakan
- [ ] Sudah tahu Airdrop ID untuk map yang digunakan

Setelah semua checklist terpenuhi, Anda bisa mulai build dan test plugin! 🚀

