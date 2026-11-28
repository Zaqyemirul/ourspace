using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    [Header("Titik Koordinat 3 Ruangan")]
    public Vector3 posisiTamu = new Vector3(0, 0, -10f);
    public Vector3 posisiKamar = new Vector3(30, 0, -10f);
    public Vector3 posisiDapur = new Vector3(60, 0, -10f);

    [Header("Kecepatan Terbang")]
    public float kecepatanGerak = 5f;

    [Header("Tombol Navigasi")]
    public Button btnTamu;
    public Button btnKamar;
    public Button btnDapur;

    [Header("Warna Tombol")]
    public Color warnaAktif = new Color(0.2f, 0.6f, 1f, 1f);  // biru
    public Color warnaNormal = new Color(1f, 1f, 1f, 1f);       // putih

    private Vector3 targetPosisi;
    private Button btnAktif;

    void Start()
    {
        targetPosisi = posisiTamu;
        transform.position = targetPosisi;
        SetAktif(btnTamu); // default Ruang Tamu aktif
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosisi, kecepatanGerak * Time.deltaTime);
    }

    // =====================
    // FUNGSI TOMBOL NAVIGASI
    // =====================

    public void PindahKeTamu()
    {
        targetPosisi = posisiTamu;
        SetAktif(btnTamu);
        Debug.Log("Navigasi: Geser ke Ruang Tamu.");
    }

    public void PindahKeKamar()
    {
        targetPosisi = posisiKamar;
        SetAktif(btnKamar);
        Debug.Log("Navigasi: Geser ke Kamar Tidur.");
    }

    public void PindahKeDapur()
    {
        targetPosisi = posisiDapur;
        SetAktif(btnDapur);
        Debug.Log("Navigasi: Geser ke Dapur.");
    }

    // =====================
    // HIGHLIGHT TOMBOL AKTIF
    // =====================

    void SetAktif(Button btnBaru)
    {
        // Reset warna tombol sebelumnya
        if (btnAktif != null)
            SetWarnaBtn(btnAktif, warnaNormal);

        // Set warna tombol aktif
        btnAktif = btnBaru;
        if (btnAktif != null)
            SetWarnaBtn(btnAktif, warnaAktif);
    }

    void SetWarnaBtn(Button btn, Color warna)
    {
        ColorBlock cb = btn.colors;
        cb.normalColor = warna;
        cb.selectedColor = warna;
        cb.highlightedColor = warna;
        btn.colors = cb;
    }
}