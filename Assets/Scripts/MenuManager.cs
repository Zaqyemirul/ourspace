using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Referensi UI Game")]
    // Tarik Game Object 'Panel_Navigasi' ke slot ini di Inspector (hanya di SampleScene)
    public GameObject panelNavigasi;

    void Start()
    {
        // Cek dulu apakah kita lagi di SampleScene (bukan di Login)
        // Kalau panelNavigasi ada isinya, kita sembunyiin pas awal
        if (panelNavigasi != null)
        {
            panelNavigasi.SetActive(false);
        }
    }

    // --- FUNGSI LOGIN (Buat di Scene Login) ---

    public void LoginCowo()
    {
        PlayerPrefs.SetString("MyRole", "Player_Cowo");
        SceneManager.LoadScene("SampleScene");
    }

    public void LoginCewe()
    {
        PlayerPrefs.SetString("MyRole", "Player_Cewe");
        SceneManager.LoadScene("SampleScene");
    }

    // --- FUNGSI NAVIGASI (Buat di SampleScene) ---

    public void ToggleNavigasi()
    {
        if (panelNavigasi != null)
        {
            // Balikkan status aktif: kalau lagi nyala jadi mati, kalau mati jadi nyala
            bool statusSekarang = panelNavigasi.activeSelf;
            panelNavigasi.SetActive(!statusSekarang);
        }
    }

    public void KeMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}