using System;

// Tambahkan (Serializable) biar Unity dan Firebase bisa ngebaca cetakan ini
[Serializable]
public class FarmData
{
    public string status;       // Kondisi tanah: "kosong", "dicangkul", "ditanam", "panen"
    public string plantType;    // Jenis tanaman: "padi", "jagung", "none" (kalau kosong)
    public long plantedAt;      // Catatan waktu (jam/menit) kapan benih ditanam
    public int growthDuration;  // Butuh berapa detik biar bisa dipanen?

    // Wajib ada: Konstruktor kosong buat syarat Firebase Realtime Database
    public FarmData()
    {
    }

    // Konstruktor utama buat kita ngisi data pas nyangkul/nanem di Unity
    public FarmData(string status, string plantType, long plantedAt, int growthDuration)
    {
        this.status = status;
        this.plantType = plantType;
        this.plantedAt = plantedAt;
        this.growthDuration = growthDuration;
    }
}