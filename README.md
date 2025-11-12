# CallAirDrop Plugin

Plugin RocketMod untuk Unturned yang memungkinkan pemain memanggil airdrop dengan melempar item custom tertentu.

## Fitur

- **Item Custom untuk Airdrop**: Konfigurasi item apa saja yang bisa digunakan untuk memanggil airdrop
- **Deteksi Otomatis**: Plugin secara otomatis mendeteksi ketika item yang dikonfigurasi dilempar
- **Posisi Akurat**: Airdrop akan turun tepat di posisi dimana item tersebut mendarat
- **Broadcast Message**: Pesan broadcast otomatis ketika airdrop dipanggil
- **Konfigurasi Fleksibel**: Setiap item bisa dikonfigurasi dengan airdrop ID dan speed yang berbeda

## Instalasi

1. Copy folder `CallAirDrop` ke folder `Plugins` di server Unturned Anda
2. Restart server atau reload plugin dengan `/rocket reload callairdrop`
3. Edit file `CallAirDropItems.xml` di folder plugin untuk mengkonfigurasi item

## Konfigurasi

### CallAirDropItems.xml

File ini berisi daftar item yang bisa digunakan untuk memanggil airdrop:

```xml
<?xml version="1.0" encoding="utf-8"?>
<CallAirDropConfiguration xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <Items>
    <Item ItemId="263" ItemName="Green Smoke" AirdropId="541" AirdropSpeed="128" Enabled="true" />
    <Item ItemId="264" ItemName="Red Smoke" AirdropId="541" AirdropSpeed="150" Enabled="true" />
    <Item ItemId="265" ItemName="Blue Smoke" AirdropId="542" AirdropSpeed="100" Enabled="true" />
  </Items>
  <DefaultAirdropSpeed>128</DefaultAirdropSpeed>
  <MessageColor>yellow</MessageColor>
  <BroadcastEnabled>true</BroadcastEnabled>
  <BroadcastMessage>[[b]]{player}[[/b]] memanggil airdrop dengan {item}!</BroadcastMessage>
  <BroadcastIconUrl>https://i.imgur.com/kRIfsOg.png</BroadcastIconUrl>
</CallAirDropConfiguration>
```

### Parameter Konfigurasi

- **ItemId**: ID item yang bisa digunakan untuk memanggil airdrop (wajib)
- **ItemName**: Nama item (opsional, untuk display)
- **AirdropId**: ID airdrop yang akan dipanggil (wajib)
- **AirdropSpeed**: Kecepatan airdrop saat turun (opsional, default dari DefaultAirdropSpeed)
- **Enabled**: Aktifkan/nonaktifkan item ini (default: true)

### Broadcast Message Placeholders

- `{player}` - Nama pemain yang melempar item
- `{item}` - Nama item yang dilempar

### Formatting

Gunakan format Unity Rich Text:
- `[[b]]text[[/b]]` untuk **bold**
- `[[i]]text[[/i]]` untuk *italic*
- `[[color=#FF0000]]text[[/color]]` untuk warna

## Cara Menggunakan

1. Pastikan item yang dikonfigurasi ada di inventory Anda
2. Lempar item tersebut (seperti melempar granat)
3. Tunggu item mendarat (sekitar 2 detik setelah item berhenti bergerak)
4. Airdrop akan otomatis turun di posisi item tersebut

## Cara Mengetahui Item ID dan Airdrop ID

### Item ID
- Gunakan plugin seperti `ItemList` atau `ItemSpawner`
- Atau cek di database Unturned
- Atau gunakan command `/itemlist` jika tersedia

### Airdrop ID
- Airdrop ID biasanya adalah ID dari SpawnAsset yang digunakan untuk airdrop
- Default airdrop biasanya menggunakan ID 541 (Washington map)
- Anda bisa cek di file konfigurasi map atau menggunakan plugin AirdropManager3 sebagai referensi

## Troubleshooting

### Airdrop tidak muncul setelah melempar item
- Pastikan item ID sudah benar di konfigurasi
- Pastikan AirdropId valid untuk map yang sedang dimainkan
- Cek console log untuk error messages

### Item tidak terdeteksi
- Pastikan item yang dilempar adalah throwable item (bisa dilempar)
- Pastikan ItemId di konfigurasi sesuai dengan ID item yang sebenarnya
- Pastikan `Enabled="true"` untuk item tersebut

### Broadcast tidak muncul
- Pastikan `BroadcastEnabled="true"` di konfigurasi
- Cek format message tidak ada error

## Development

### Requirements
- .NET Framework 4.8
- RocketMod 3.x
- Lib.Harmony 2.2.2
- Unturned Assembly-CSharp.dll

### Build
```bash
dotnet build
```

Copy DLL hasil build ke folder Plugins server.

## License

MIT License

