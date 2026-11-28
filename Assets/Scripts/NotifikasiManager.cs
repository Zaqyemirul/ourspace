using UnityEngine;
using TMPro;
using System.Collections;

public class NotifikasiManager : MonoBehaviour
{
    [Header("UI Notifikasi")]
    public GameObject panelNotifikasi;
    public TMP_Text txtNotifikasi;

    private static NotifikasiManager instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (panelNotifikasi != null)
            panelNotifikasi.SetActive(false);
    }

    // Fungsi static biar bisa dipanggil dari mana saja
    public static void Tampilkan(string pesan)
    {
        if (instance != null)
            instance.TampilkanNotifikasi(pesan);
    }

    void TampilkanNotifikasi(string pesan)
    {
        if (panelNotifikasi == null || txtNotifikasi == null) return;

        txtNotifikasi.text = pesan;
        panelNotifikasi.SetActive(true);
    }

    // Dipanggil tombol OK
    public void TutupNotifikasi()
    {
        if (panelNotifikasi != null)
            panelNotifikasi.SetActive(false);
    }
}