using UnityEngine;

public class SeedSelectorUI : MonoBehaviour
{
    public GameObject popUpPanel;
    private FarmingTile tileYangLagiDiKlik;

    void Start()
    {
        // Pastikan pop-up tertutup saat game mulai
        popUpPanel.SetActive(false);
    }

    // Dipanggil oleh FarmingTile saat tanah dicangkul diklik
    public void TampilkanPopUp(FarmingTile tile)
    {
        tileYangLagiDiKlik = tile;
        popUpPanel.SetActive(true);
    }

    // Dipanggil oleh tombol "Gandum"
    public void PilihGandum()
    {
        if (tileYangLagiDiKlik != null)
        {
            // Tanam("Jenis", Durasi, Harga)
            tileYangLagiDiKlik.Tanam("Gandum", 10, 1000);
        }
        TutupPopUp();
    }

    // Dipanggil oleh tombol "Lobak"
    public void PilihLobak()
    {
        if (tileYangLagiDiKlik != null)
        {
            // Tanam("Jenis", Durasi, Harga)
            tileYangLagiDiKlik.Tanam("Lobak", 15, 5000);
        }
        TutupPopUp();
    }

    public void TutupPopUp()
    {
        popUpPanel.SetActive(false);
        tileYangLagiDiKlik = null;
    }
}