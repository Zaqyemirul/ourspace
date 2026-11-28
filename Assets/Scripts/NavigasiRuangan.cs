using UnityEngine;

public class NavigasiRuangan : MonoBehaviour
{
    public Transform kameraUtama;

    // Titik pusat masing-masing ruangan
    public Transform titikTamu;
    public Transform titikKamar;
    public Transform titikDapur;
    public Transform titikKebun;

    public void KeTamu() { GeserKamera(titikTamu); }
    public void KeKamar() { GeserKamera(titikKamar); }
    public void KeDapur() { GeserKamera(titikDapur); }
    public void KeKebun() { GeserKamera(titikKebun); }

    private void GeserKamera(Transform target)
    {
        // Pindahin X dan Y kamera, tapi Z biarin aja (biar kamera tetep mundur ngeliat 2D)
        kameraUtama.position = new Vector3(target.position.x, target.position.y, kameraUtama.position.z);
    }
}