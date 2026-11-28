using UnityEngine;
using TMPro;
using System;

public class KonfirmasiManager : MonoBehaviour
{
    [Header("UI Konfirmasi")]
    public GameObject panelKonfirmasi;
    public TMP_Text txtKonfirmasi;

    private static KonfirmasiManager instance;
    private Action aksiYa; // Fungsi yang dipanggil saat klik Ya

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (panelKonfirmasi != null)
            panelKonfirmasi.SetActive(false);
    }

    // Fungsi static biar bisa dipanggil dari mana saja
    public static void Tampilkan(string pesan, Action onYa)
    {
        if (instance != null)
            instance.TampilkanKonfirmasi(pesan, onYa);
    }

    void TampilkanKonfirmasi(string pesan, Action onYa)
    {
        if (panelKonfirmasi == null || txtKonfirmasi == null) return;

        txtKonfirmasi.text = pesan;
        aksiYa = onYa;
        panelKonfirmasi.SetActive(true);
    }

    // Dipanggil tombol Ya
    public void KlikYa()
    {
        aksiYa?.Invoke();
        if (panelKonfirmasi != null)
            panelKonfirmasi.SetActive(false);
    }

    // Dipanggil tombol Tidak
    public void KlikTidak()
    {
        if (panelKonfirmasi != null)
            panelKonfirmasi.SetActive(false);
        aksiYa = null;
    }
}