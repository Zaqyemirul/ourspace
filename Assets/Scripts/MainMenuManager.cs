using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Dipanggil saat tombol "Masuk Sebagai Orang Tua" diklik
    public void LoginOrtu()
    {
        PlayerPrefs.SetString("Role", "Ortu");
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameScene");
    }

    // Dipanggil saat tombol "Masuk Sebagai Anak" diklik
    public void LoginAnak()
    {
        PlayerPrefs.SetString("Role", "Anak");
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameScene");
    }

    public void KeMainMenu()
    {
        PlayerPrefs.DeleteKey("FamilyID");
        PlayerPrefs.DeleteKey("Role");
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }
}