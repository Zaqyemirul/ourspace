using UnityEngine;
using TMPro;

public class RoleManager : MonoBehaviour
{
    [Header("Panel Khusus Anak")]
    public GameObject btnToko;

    [Header("Panel Khusus Ortu")]
    public GameObject btnKirimMisi;
    public GameObject panelMisi;

    [Header("Panel Bersama (Ortu dan Anak)")]
    public GameObject btnTas;

    [Header("Info Role")]
    public TMP_Text txtInfoRole;

    private string roleSaya = "";

    void Start()
    {
        roleSaya = PlayerPrefs.GetString("Role", "Anak");

        if (roleSaya == "Ortu")
            SetupSebagaiOrtu();
        else
            SetupSebagaiAnak();
    }

    void SetupSebagaiOrtu()
    {
        if (btnTas != null) btnTas.SetActive(true);
        if (btnToko != null) btnToko.SetActive(false);
        if (btnKirimMisi != null) btnKirimMisi.SetActive(true);
        if (panelMisi != null) panelMisi.SetActive(true);
        if (txtInfoRole != null) txtInfoRole.text = "Mode: Orang Tua";
        Debug.Log("Login sebagai Orang Tua.");
    }

    void SetupSebagaiAnak()
    {
        if (btnTas != null) btnTas.SetActive(true);
        if (btnToko != null) btnToko.SetActive(true);
        if (btnKirimMisi != null) btnKirimMisi.SetActive(false);
        if (panelMisi != null) panelMisi.SetActive(false);
        if (txtInfoRole != null) txtInfoRole.text = "Mode: Anak";
        Debug.Log("Login sebagai Anak.");
    }

    public bool AdalahOrtu()
    {
        return roleSaya == "Ortu";
    }

    public bool AdalahAnak()
    {
        return roleSaya == "Anak";
    }
}