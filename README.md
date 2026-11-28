# Our Space

Game mobile 2D kolaboratif untuk Android, dibuat dengan Unity 6 dan C#, dengan **sinkronisasi data real-time antarperangkat** menggunakan Firebase Realtime Database. Dua pemain, satu sebagai **Parent** dan satu sebagai **Child**, terhubung ke ruang permainan keluarga yang sama dan saling melihat perubahan secara langsung.

Proyek ini dikembangkan sebagai skripsi S1 Rekayasa Perangkat Lunak, Universitas Bina Sarana Informatika (UBSI), dengan judul:
*"Rancang Bangun Game Mobile 2D Our Space dengan Implementasi Real-Time Data Synchronization Berbasis Firebase"*.

## Tangkapan Layar

| Bergabung dengan kode keluarga | Tampilan utama (anak) | Tampilan utama (orang tua) | Tas |
| :---: | :---: | :---: | :---: |
| <img src="docs/screenshots/login_ortu.png" width="220" alt="Bergabung dengan kode keluarga"> | <img src="docs/screenshots/halaman_utama.jpeg" width="220" alt="Tampilan utama anak"> | <img src="docs/screenshots/halaman_Tamu.png" width="220" alt="Tampilan utama orang tua"> | <img src="docs/screenshots/panel_tas.png" width="220" alt="Panel tas"> |

| Menu misi | Misi aktif | Toko |
| :---: | :---: | :---: |
| <img src="docs/screenshots/menu_misi.png" width="220" alt="Menu misi"> | <img src="docs/screenshots/misi_aktif.png" width="220" alt="Menu misi"> | <img src="docs/screenshots/panel_toko.png" width="220" alt="Panel toko"> |

## Fitur Utama

- Dua peran pemain, **Parent** dan **Child**, pada dua perangkat berbeda.
- **Pairing tanpa login email** menggunakan Family ID acak 5 karakter.
- **Sinkronisasi real-time**: perubahan di satu perangkat langsung terlihat di perangkat lain.
- Penataan perabotan dengan drag-and-drop.
- Inventaris, misi aktif, dan dompet (*wallet*) yang tersimpan dan tersinkron lewat Firebase.
- [Tambahkan fitur gameplay lain yang benar-benar ada.]

## Teknologi

| Komponen | Teknologi |
| :--- | :--- |
| Game engine | Unity 6 [versi 3.16.4] |
| Bahasa | C# |
| Basis data | Firebase Realtime Database |
| Platform | Android [versi nougat 7.1] |

## Struktur Data Firebase

Data disimpan sebagai pohon JSON per keluarga:

```
Families/
└── {FamilyID}/
    ├── Furniture
    ├── Inventory
    ├── MisiAktif
    └── Wallet
```

Pohon JSON dipilih karena Firebase Realtime Database tidak berbasis relasi, sehingga struktur node digunakan sebagai pengganti ERD.

## Penanganan Konflik Data

Jika dua perangkat memindahkan objek yang sama, setiap perabotan disimpan sebagai instance dengan kunci berbasis penanda waktu, dengan format `{idBarang}_{timestamp}`. Logikanya ada pada method `PajangBarang()` di `InventoryManager.cs`.

Pada pengujian bersama responden, ketika dua pengguna menggerakkan objek yang sama, data tetap konsisten dan posisi akhir objek mengikuti pengguna yang terakhir memindahkannya.

## Hasil Pengujian

- **Usabilitas (SUS):** skor **75,83** (Grade B, kategori baik) dari **6 responden**.
- **Konflik data:** diamati secara fungsional bersama responden, seperti dijelaskan di atas.

## Keterbatasan

- Jumlah responden pengujian usabilitas masih kecil (6 orang).
- **Latensi sinkronisasi belum diukur.** Pengujian yang dilakukan bersifat fungsional, bukan pengukuran performa.
- Proyek ini tidak memakai Firebase Authentication. Pairing hanya mengandalkan Family ID, sehingga tidak ada pemisahan akses antarpengguna di sisi basis data.

## Cara Menjalankan

1. Clone repositori ini dan buka dengan **Unity 6 [versi pasti]**.
2. Buat proyek Firebase milikmu sendiri di [Firebase Console](https://console.firebase.google.com/) dan aktifkan **Realtime Database**.
3. Tambahkan aplikasi Android ke proyek Firebase, unduh `google-services.json`, lalu letakkan di `Assets/` (lihat `google-services.example.json` sebagai contoh formatnya).
4. Atur *rules* Realtime Database sesuai kebutuhanmu.
5. Build ke perangkat Android lalu jalankan di dua perangkat untuk mencoba peran Parent dan Child.

> File `google-services.json` milik pengembang tidak disertakan di repositori ini.

## Pengembang

**Zaqy Emirul Kamil**
Rekayasa Perangkat Lunak, Universitas Bina Sarana Informatika
[GitHub](https://github.com/Zaqyemirul) | [Portofolio](https://zaqyemirul.github.io/Portfolio)

Hak cipta © 2026 Zaqy Emirul Kamil. Seluruh hak dilindungi.
Kode sumber disediakan untuk dilihat dan dipelajari. Penggunaan ulang, modifikasi, atau distribusi memerlukan izin tertulis dari pengembang.
