using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase.Database;
using System;
using System.Collections.Generic;

public class TokoManager : MonoBehaviour
{
    [Header("UI Toko")]
    public GameObject panelToko;
    public Transform contentToko;
    public GameObject templateItemToko;

    [Header("Referensi")]
    public NetworkFurnitureManager furnitureManager;

    private DatabaseReference dbRef;
    private int saldoSekarang = 0;
    private bool tokoAktif = false;

    void Start()
    {
        dbRef = FirebaseHelper.GetFamilyRef();
        if (panelToko != null) panelToko.SetActive(false);

        // Dengarkan saldo
        dbRef.Child("Wallet").Child("balance").ValueChanged += (sender, args) =>
        {
            if (args.DatabaseError != null || !args.Snapshot.Exists) return;
            saldoSekarang = Convert.ToInt32(args.Snapshot.Value);
        };
    }

    // =====================
    // BUKA / TUTUP TOKO
    // =====================

    public void ToggleToko()
    {
        tokoAktif = !tokoAktif;
        if (panelToko != null) panelToko.SetActive(tokoAktif);
        if (tokoAktif) MuatIsiToko();
    }

    public void TutupToko()
    {
        tokoAktif = false;
        if (panelToko != null) panelToko.SetActive(false);
    }

    // =====================
    // MUAT ISI TOKO
    // =====================

    void MuatIsiToko()
    {
        // Bersihkan isi toko dulu
        foreach (Transform child in contentToko)
        {
            if (templateItemToko != null && child.gameObject != templateItemToko)
                Destroy(child.gameObject);
        }

        // Tampilkan semua barang dari katalog
        foreach (NetworkFurnitureManager.DataBarang barang in furnitureManager.katalogBarang)
        {
            BuatKartuToko(barang);
        }
    }

    void BuatKartuToko(NetworkFurnitureManager.DataBarang barang)
    {
        if (templateItemToko == null || contentToko == null) return;

        GameObject kartu = Instantiate(templateItemToko, contentToko);
        kartu.SetActive(true);

        // Set gambar
        Image imgBarang = kartu.transform.Find("Img_Barang")?.GetComponent<Image>();
        if (imgBarang != null && barang.gambar != null)
            imgBarang.sprite = barang.gambar;

        // Set nama dan harga
        TMP_Text txtNama = kartu.transform.Find("Txt_Nama")?.GetComponent<TMP_Text>();
        if (txtNama != null)
            txtNama.text = barang.namaBarang + "\nRp " + barang.harga.ToString("N0");

        // Set tombol Beli
        Button btnBeli = kartu.transform.Find("Btn_Beli")?.GetComponent<Button>();
        if (btnBeli != null)
        {
            NetworkFurnitureManager.DataBarang barangAman = barang;
            btnBeli.onClick.AddListener(() => BeliBarang(barangAman));
        }
    }

    // =====================
    // BELI BARANG
    // =====================

    void BeliBarang(NetworkFurnitureManager.DataBarang barang)
    {
        if (saldoSekarang < barang.harga)
        {
            Debug.LogWarning("Saldo tidak cukup! Saldo: " + saldoSekarang + " Harga: " + barang.harga);
            NotifikasiManager.Tampilkan("Saldo kamu tidak cukup!\nKamu butuh Rp " + barang.harga.ToString("N0") );
            return;
        }

        // Kurangi saldo
        int saldoBaru = saldoSekarang - barang.harga;
        dbRef.Child("Wallet").Child("balance").SetValueAsync(saldoBaru);

        // Tambah ke inventory
        dbRef.Child("Inventory").Child(barang.idBarang).Child("stok").GetValueAsync().ContinueWith(task =>
        {
            int stokLama = 0;
            if (task.IsCompleted && task.Result.Exists)
                stokLama = Convert.ToInt32(task.Result.Value);

            dbRef.Child("Inventory").Child(barang.idBarang).Child("stok").SetValueAsync(stokLama + 1);
            Debug.Log("Beli berhasil: " + barang.namaBarang + " | Sisa saldo: " + saldoBaru);

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                NotifikasiManager.Tampilkan("Pembelian berhasil!\n" + barang.namaBarang + " masuk ke Tas");
            });
        
        });

        TutupToko();
    }
}