using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Firebase.Database;
using System;

public class FamilyIDManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelPilihRole;
    public GameObject panelOrtu;
    public GameObject panelGenerateKode;
    public GameObject panelInputKodeOrtu;
    public GameObject panelAnak;

    [Header("UI Generate Kode")]
    public TMP_Text txtKodeFamily;

    [Header("UI Input Kode Ortu")]
    public TMP_InputField inputKodeOrtu;

    [Header("UI Input Kode Anak")]
    public TMP_InputField inputKodeAnak;

    [Header("Notifikasi")]
    public TMP_Text txtError;

    private DatabaseReference dbRef;
    private string kodeGenerated = "";

    void Start()
    {
        dbRef = FirebaseDatabase.DefaultInstance.RootReference;

        // Cek apakah sudah pernah login
        string savedID = PlayerPrefs.GetString("FamilyID", "");
        string savedRole = PlayerPrefs.GetString("Role", "");

        if (!string.IsNullOrEmpty(savedID) && !string.IsNullOrEmpty(savedRole))
        {
            SceneManager.LoadScene("GameScene");
            return;
        }

        TampilkanPanel(panelPilihRole);
    }

    // =====================
    // HELPER
    // =====================

    void TampilkanPanel(GameObject panelYangAktif)
    {
        panelPilihRole.SetActive(false);
        panelOrtu.SetActive(false);
        panelGenerateKode.SetActive(false);
        panelInputKodeOrtu.SetActive(false);
        panelAnak.SetActive(false);

        panelYangAktif.SetActive(true);
    }

    // =====================
    // NAVIGASI
    // =====================

    public void KlikOrtu()
    {
        TampilkanPanel(panelOrtu);
    }

    public void KlikAnak()
    {
        TampilkanPanel(panelAnak);
    }

    public void KlikBuatKode()
    {
        TampilkanPanel(panelGenerateKode);
        GenerateKodeBaru();
    }

    public void KlikSudahPunyaKode()
    {
        TampilkanPanel(panelInputKodeOrtu);
    }

    public void KembaliKePilihRole()
    {
        TampilkanPanel(panelPilihRole);
    }

    public void KembaliKeOrtu()
    {
        TampilkanPanel(panelOrtu);
    }

    // =====================
    // GENERATE KODE
    // =====================

    void GenerateKodeBaru()
    {
        kodeGenerated = BuatKodeUnik();
        txtKodeFamily.text = kodeGenerated;
        Debug.Log("Kode digenerate: " + kodeGenerated);
    }

    public void GantiKode()
    {
        // Generate ulang - belum masuk Firebase!
        GenerateKodeBaru();
    }

    string BuatKodeUnik()
    {
        string karakter = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        string kode = "";
        System.Random rng = new System.Random();
        for (int i = 0; i < 5; i++)
            kode += karakter[rng.Next(karakter.Length)];
        return kode;
    }

    public void GunakanKodeIni()
    {
        if (string.IsNullOrEmpty(kodeGenerated)) return;

        // BARU simpan ke Firebase saat ortu yakin
        dbRef.Child("Families").Child(kodeGenerated).Child("Wallet")
            .Child("balance").SetValueAsync(50000);

        // Simpan ke PlayerPrefs
        PlayerPrefs.SetString("FamilyID", kodeGenerated);
        PlayerPrefs.SetString("Role", "Ortu");
        PlayerPrefs.Save();

        Debug.Log("Masuk sebagai Ortu dengan kode: " + kodeGenerated);
        SceneManager.LoadScene("GameScene");
    }

    // =====================
    // ORTU SUDAH PUNYA KODE
    // =====================

    public void MasukOrtuDenganKode()
    {
        string kode = inputKodeOrtu.text.Trim().ToUpper();
        if (string.IsNullOrEmpty(kode)) return;

        // Cek apakah kode ada di Firebase
        dbRef.Child("Families").Child(kode).GetValueAsync().ContinueWith(task =>
        {
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (task.IsCompleted && task.Result.Exists)
                {
                    PlayerPrefs.SetString("FamilyID", kode);
                    PlayerPrefs.SetString("Role", "Ortu");
                    PlayerPrefs.Save();
                    SceneManager.LoadScene("GameScene");
                }
                else
                {
                    Debug.LogWarning("Kode tidak ditemukan: " + kode);
                    NotifikasiManager.Tampilkan("Kode tidak valid!\nCoba periksa kembali kode yang diberikan.");
                }
            });
        });
    }

    // =====================
    // ANAK
    // =====================

    public void MasukSebagaiAnak()
    {
        string kode = inputKodeAnak.text.Trim().ToUpper();
        if (string.IsNullOrEmpty(kode)) return;

        dbRef.Child("Families").Child(kode).GetValueAsync().ContinueWith(task =>
        {
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (task.IsCompleted && task.Result.Exists)
                {
                    PlayerPrefs.SetString("FamilyID", kode);
                    PlayerPrefs.SetString("Role", "Anak");
                    PlayerPrefs.Save();
                    SceneManager.LoadScene("GameScene");
                }
                else
                {
                    Debug.LogWarning("Kode tidak ditemukan: " + kode);
                    NotifikasiManager.Tampilkan("Kode tidak valid!\nCoba periksa kembali kode yang diberikan.");
                }
            });
        });
    }
}