using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase.Database;
using System;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    [Header("UI Tas")]
    public GameObject panelTas;
    public Transform contentTas;
    public GameObject templateItemTas; // Template kartu item di tas

    [Header("Referensi")]
    public NetworkFurnitureManager furnitureManager;

    private DatabaseReference dbRef;
    private bool tasAktif = false;

    void Start()
    {
        dbRef = FirebaseHelper.GetFamilyRef();
        if (panelTas != null) panelTas.SetActive(false);
    }

    // =====================
    // BUKA / TUTUP TAS
    // =====================

    public void ToggleTas()
    {
        tasAktif = !tasAktif;
        if (panelTas != null) panelTas.SetActive(tasAktif);
        if (tasAktif) MuatIsiTas();
    }

    public void TutupTas()
    {
        tasAktif = false;
        if (panelTas != null) panelTas.SetActive(false);
    }

    // =====================
    // MASUKKAN BARANG KE TAS
    // =====================

    public void MasukkanKeTas(string idFirebase, string tipeBarang)
    {
        // 1. Hapus dari Furniture di Firebase
        dbRef.Child("Furniture").Child(idFirebase).RemoveValueAsync();

        // 2. Tambah stok di Inventory Firebase
        dbRef.Child("Inventory").Child(tipeBarang).Child("stok").GetValueAsync().ContinueWith(task =>
        {
            int stokLama = 0;
            if (task.IsCompleted && task.Result.Exists)
                stokLama = Convert.ToInt32(task.Result.Value);

            dbRef.Child("Inventory").Child(tipeBarang).Child("stok").SetValueAsync(stokLama + 1);
            Debug.Log("Barang masuk tas: " + tipeBarang + " | Stok: " + (stokLama + 1));
        });
    }

    // =====================
    // MUAT ISI TAS
    // =====================

    void MuatIsiTas()
    {
        // Bersihkan isi tas dulu
        foreach (Transform child in contentTas)
        {
            if (templateItemTas != null && child.gameObject != templateItemTas)
                Destroy(child.gameObject);
        }

        // Ambil data inventory dari Firebase
        dbRef.Child("Inventory").GetValueAsync().ContinueWith(task =>
        {
            if (!task.IsCompleted || !task.Result.Exists) return;

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                foreach (DataSnapshot item in task.Result.Children)
                {
                    string idBarang = item.Key;
                    int stok = 0;

                    if (item.HasChild("stok"))
                        stok = Convert.ToInt32(item.Child("stok").Value);

                    if (stok > 0)
                        BuatKartuItem(idBarang, stok);
                }
            });
        });
    }

    void BuatKartuItem(string idBarang, int stok)
    {
        if (templateItemTas == null || contentTas == null) return;

        // Cari data barang dari katalog NetworkFurnitureManager
        NetworkFurnitureManager.DataBarang data = furnitureManager?.katalogBarang.Find(b => b.idBarang == idBarang);
        if (data == null) return;

        // Buat kartu item
        GameObject kartu = Instantiate(templateItemTas, contentTas);
        kartu.SetActive(true);

        // Set gambar
        Image imgBarang = kartu.transform.Find("Img_Barang")?.GetComponent<Image>();
        if (imgBarang != null && data.gambar != null)
            imgBarang.sprite = data.gambar;

        // Set nama
        TMP_Text txtNama = kartu.transform.Find("Txt_Nama")?.GetComponent<TMP_Text>();
        if (txtNama != null)
            txtNama.text = data.namaBarang + "\nx" + stok;

        // Set tombol Pajang
        Button btnPajang = kartu.transform.Find("Btn_Pajang")?.GetComponent<Button>();
        if (btnPajang != null)
        {
            string idAman = idBarang;
            int stokAman = stok;
            btnPajang.onClick.AddListener(() => PajangBarang(data, stokAman));
        }
    }

    // =====================
    // PAJANG BARANG KE RUANGAN
    // =====================

    void PajangBarang(NetworkFurnitureManager.DataBarang data, int stokLama)
    {
        if (stokLama <= 0) return;

        // Kurangi stok di Inventory
        dbRef.Child("Inventory").Child(data.idBarang).Child("stok").SetValueAsync(stokLama - 1);

        // Spawn barang di posisi kamera sekarang
        Vector3 posKamera = Camera.main.transform.position;
        string key = data.idBarang + "_" + DateTimeOffset.Now.ToUnixTimeSeconds();

        Dictionary<string, object> dataFirebase = new Dictionary<string, object>
        {
            { "type", data.idBarang },
            { "posX", (double)posKamera.x },
            { "posY", (double)posKamera.y },
            { "rotIndex", 0 },
            { "areaType", data.ruanganTujuan }
        };

        dbRef.Child("Furniture").Child(key).SetValueAsync(dataFirebase);

        Debug.Log("Barang dipajang: " + data.namaBarang + " di " + data.ruanganTujuan);
        TutupTas();
        string ruanganKamera = GetRuanganDariPosisiX(posKamera.x);
        FindFirstObjectByType<MissionManager>()?.CekDanSelesaikanMisi(data.idBarang, ruanganKamera);

        string GetRuanganDariPosisiX(float posX)
        {
            if (posX < 15f) return "Ruang_Tamu";
            else if (posX < 40f) return "Ruang_Kamar";
            else return "Ruang_Dapur";
        }
    }
}