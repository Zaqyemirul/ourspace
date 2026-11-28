using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase.Database;
using System;

public class MissionManager : MonoBehaviour
{
    [Header("UI Ortu")]
    public GameObject panelMisi;

    [Header("UI Anak")]
    public GameObject panelNotifikasiMisi;
    public TMP_Text txtNotifikasiMisi;

    [Header("UI Saldo")]
    public TMP_Text txtSaldo;

    private DatabaseReference dbRef;
    private int saldoSekarang = 0;

    void Start()
    {
        dbRef = FirebaseHelper.GetFamilyRef();

        dbRef.Child("MisiAktif").ValueChanged += HandleMisiChanged;
        dbRef.Child("Wallet").Child("balance").ValueChanged += HandleSaldoChanged;

        if (panelNotifikasiMisi != null)
            panelNotifikasiMisi.SetActive(false);
    }

    // =====================
    // FUNGSI ORTU
    // =====================

    public void KirimMisiSofa()
    {
        KirimMisi("Taruh Sofa di Ruang Tamu", "sofa_1", "Sofa", "Tamu");
    }

    public void KirimMisiKasur()
    {
        KirimMisi("Taruh Kasur di Kamar Tidur", "kasur_1", "Kasur", "Kamar");
    }

    public void KirimMisiKompor()
    {
        KirimMisi("Taruh Kompor di Dapur", "kompor_1", "Kompor", "Dapur");
    }

    void KirimMisi(string deskripsi, string idBarang, string namaBarang, string ruanganTujuan)
    {
        var misiData = new System.Collections.Generic.Dictionary<string, object>
    {
        { "deskripsi", deskripsi },
        { "idBarang", idBarang },        // untuk pencocokan: "sofa_1"
        { "namaBarang", namaBarang },    // untuk tampilan: "Sofa"
        { "ruanganTujuan", ruanganTujuan },
        { "status", "aktif" },
        { "timestamp", DateTimeOffset.Now.ToUnixTimeSeconds() }
    };
        dbRef.Child("MisiAktif").SetValueAsync(misiData);
    }

    // =====================
    // FUNGSI ANAK
    // =====================

    void HandleMisiChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null) return;
        if (!args.Snapshot.Exists) return;

        string status = args.Snapshot.Child("status").Value?.ToString();
        string deskripsi = args.Snapshot.Child("deskripsi").Value?.ToString();

        UnityMainThreadDispatcher.Instance().Enqueue(() =>
        {
            if (status == "aktif" && !string.IsNullOrEmpty(deskripsi))
            {
                if (panelNotifikasiMisi != null)
                    panelNotifikasiMisi.SetActive(true);
                if (txtNotifikasiMisi != null)
                    txtNotifikasiMisi.text = "Misi: " + deskripsi;
                Debug.Log("Misi diterima: " + deskripsi);
            }
            else
            {
                if (panelNotifikasiMisi != null)
                    panelNotifikasiMisi.SetActive(false);
            }
        });
    }

    // Cek apakah barang yang dipajang sesuai misi aktif
    public void CekDanSelesaikanMisi(string tipeBarang, string ruanganTujuan)
    {
        // Hanya anak yang bisa selesaikan misi
        if (PlayerPrefs.GetString("Role", "Anak") != "Anak") return;

        dbRef.Child("MisiAktif").GetValueAsync().ContinueWith(task =>
        {
            if (!task.IsCompleted || !task.Result.Exists) return;

            string status = task.Result.Child("status").Value?.ToString();
            string idBarangMisi = task.Result.Child("idBarang").Value?.ToString();
            string ruanganMisi = task.Result.Child("ruanganTujuan").Value?.ToString();

            // Cocokkan idBarang dan ruangan
            bool barangCocok = tipeBarang?.ToLower() == idBarangMisi?.ToLower();
            bool ruanganCocok = ruanganTujuan?.ToLower().Contains(ruanganMisi?.ToLower()) == true;

            Debug.Log("Cek misi - Barang: " + tipeBarang + " vs " + idBarangMisi + " = " + barangCocok);
            Debug.Log("Cek misi - Ruangan: " + ruanganTujuan + " vs " + ruanganMisi + " = " + ruanganCocok);

            if (status == "aktif" && barangCocok && ruanganCocok)
            {
                MisiSelesai();
            }
        });
    }

    public void MisiSelesai()
    {
        dbRef.Child("MisiAktif").Child("status").GetValueAsync().ContinueWith(task =>
        {
            if (!task.IsCompleted || !task.Result.Exists) return;

            string status = task.Result.Value.ToString();
            if (status != "aktif") return;

            int bonus = 10000;
            int saldoBaru = saldoSekarang + bonus;

            dbRef.Child("Wallet").Child("balance").SetValueAsync(saldoBaru);
            dbRef.Child("MisiAktif").Child("status").SetValueAsync("selesai");

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                Debug.Log("Misi selesai! Saldo bertambah: " + bonus);
                if (panelNotifikasiMisi != null)
                    panelNotifikasiMisi.SetActive(false);
                NotifikasiManager.Tampilkan("Misi Selesai!\nSaldo bertambah Rp 10.000");
            });
        });
    }

    // =====================
    // SALDO
    // =====================

    void HandleSaldoChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null) return;
        if (args.Snapshot == null || args.Snapshot.Value == null) return;

        saldoSekarang = Convert.ToInt32(args.Snapshot.Value);

        UnityMainThreadDispatcher.Instance().Enqueue(() =>
        {
            if (txtSaldo != null)
                txtSaldo.text = "Saldo: Rp " + saldoSekarang.ToString("N0");
        });
    }

    void OnDestroy()
    {
        if (dbRef != null)
        {
            dbRef.Child("MisiAktif").ValueChanged -= HandleMisiChanged;
            dbRef.Child("Wallet").Child("balance").ValueChanged -= HandleSaldoChanged;
        }
    }
}