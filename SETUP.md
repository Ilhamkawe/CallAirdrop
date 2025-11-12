# Panduan Setup CallAirDrop Plugin

## Yang Harus Disiapkan

### 1. **Dependencies & Tools**

#### a. .NET Framework 4.8
- Download dari: https://dotnet.microsoft.com/download/dotnet-framework/net48
- Atau install via Visual Studio Installer

#### b. Visual Studio 2019/2022 (Recommended)
- Community Edition gratis: https://visualstudio.microsoft.com/
- Pilih workload: ".NET desktop development"

#### c. RocketMod 3.x
- Plugin ini dibuat untuk RocketMod 3.x
- Pastikan server Anda sudah terinstall RocketMod

#### d. Assembly-CSharp.dll
- File ini diperlukan untuk build plugin
- Lokasi: `Unturned_Data/Managed/Assembly-CSharp.dll`
- Copy ke folder `temporal/Assembly-CSharp.dll` di project

### 2. **Struktur Folder**

```
CallAirDrop/
├── CallAirDrop.csproj
├── CallAirDropPlugin.cs
├── CallAirDropConfiguration.cs
├── Models/
│   ├── CallAirDropItem.cs
│   └── CallAirDropConfiguration.cs
├── Components/
│   └── ThrownItemComponent.cs
├── temporal/
│   └── Assembly-CSharp.dll (copy dari Unturned)
├── README.md
└── SETUP.md
```

### 3. **Build Plugin**

#### Via Visual Studio:
1. Buka `CallAirDrop.csproj` di Visual Studio
2. Klik kanan project → Restore NuGet Packages
3. Build → Build Solution (Ctrl+Shift+B)
4. DLL akan ada di `bin/Debug/net48/CallAirDrop.dll`

#### Via Command Line:
```bash
dotnet restore
dotnet build
```

### 4. **Installasi ke Server**

1. Copy `CallAirDrop.dll` ke folder `Plugins/` di server
2. Copy `CallAirDropItems.xml.example` ke folder plugin dan rename menjadi `CallAirDropItems.xml`
3. Edit `CallAirDropItems.xml` sesuai kebutuhan
4. Restart server atau reload: `/rocket reload callairdrop`

### 5. **Konfigurasi Item**

Edit file `CallAirDropItems.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<CallAirDropConfiguration xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <Items>
    <!-- Item ID 263 = Green Smoke -->
    <Item ItemId="263" ItemName="Green Smoke" AirdropId="541" AirdropSpeed="128" Enabled="true" />
    
    <!-- Tambahkan item lain sesuai kebutuhan -->
  </Items>
  <DefaultAirdropSpeed>128</DefaultAirdropSpeed>
  <MessageColor>yellow</MessageColor>
  <BroadcastEnabled>true</BroadcastEnabled>
  <BroadcastMessage>[[b]]{player}[[/b]] memanggil airdrop dengan {item}!</BroadcastMessage>
</CallAirDropConfiguration>
```

### 6. **Cara Mengetahui Item ID**

#### Metode 1: Plugin ItemList
- Install plugin ItemList atau ItemSpawner
- Gunakan command untuk melihat daftar item dan ID-nya

#### Metode 2: Database Unturned
- Cek file database Unturned
- Atau gunakan tool seperti Unturned Item Database

#### Metode 3: Test di Game
- Gunakan command `/item [id]` untuk spawn item
- Test apakah item tersebut bisa dilempar (throwable)

### 7. **Cara Mengetahui Airdrop ID**

#### Metode 1: Dari AirdropManager3
- Jika server sudah pakai AirdropManager3
- Cek file `Airdrops.{Map}.xml` untuk melihat ID airdrop

#### Metode 2: Default Airdrop
- Untuk map Washington: biasanya ID 541
- Untuk map lain: cek di konfigurasi map atau gunakan ID default

#### Metode 3: Test
- Coba dengan ID yang umum digunakan (541, 542, dll)
- Lihat di console apakah ada error

### 8. **Testing**

1. **Test di Server Lokal:**
   - Start server Unturned
   - Join server
   - Spawn item yang dikonfigurasi: `/item 263`
   - Lempar item tersebut
   - Tunggu 2 detik setelah item berhenti bergerak
   - Airdrop seharusnya muncul

2. **Cek Console Log:**
   - Lihat apakah ada error di console
   - Plugin akan log ketika item dilempar
   - Plugin akan log ketika airdrop dipanggil

### 9. **Troubleshooting**

#### Plugin tidak load:
- Pastikan RocketMod sudah terinstall
- Pastikan .NET Framework 4.8 terinstall
- Cek console untuk error message

#### Item tidak terdeteksi:
- Pastikan ItemId di config sesuai dengan ID item yang sebenarnya
- Pastikan item tersebut adalah throwable item
- Cek console log untuk debug message

#### Airdrop tidak muncul:
- Pastikan AirdropId valid untuk map yang sedang dimainkan
- Cek console untuk error message
- Pastikan LevelManager.airdrop() tidak error

#### Broadcast tidak muncul:
- Pastikan `BroadcastEnabled="true"`
- Cek format message tidak ada error
- Pastikan placeholder {player} dan {item} digunakan dengan benar

### 10. **Tips**

1. **Mulai dengan Item yang Sudah Diketahui:**
   - Gunakan Green Smoke (263) sebagai test pertama
   - Item ini pasti ada di semua map

2. **Test Satu Item Dulu:**
   - Jangan konfigurasi banyak item sekaligus
   - Test satu item sampai berhasil, baru tambah yang lain

3. **Gunakan Debug Mode:**
   - Plugin akan log setiap item yang dilempar
   - Gunakan ini untuk troubleshooting

4. **Backup Config:**
   - Selalu backup `CallAirDropItems.xml` sebelum edit
   - Jika error, bisa restore dengan mudah

## Next Steps

Setelah plugin berhasil di-build dan di-test:
1. Customize broadcast message sesuai kebutuhan
2. Tambahkan lebih banyak item ke konfigurasi
3. Sesuaikan airdrop speed untuk setiap item
4. Test di production server

Good luck! 🚀

