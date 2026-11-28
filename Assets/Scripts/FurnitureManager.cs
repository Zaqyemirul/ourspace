using UnityEngine;
using UnityEngine.UI;
using Firebase.Database;
using Firebase.Extensions;
using System;

// CATATAN: Script ini adalah versi lama yang sudah digantikan oleh NetworkFurnitureManager.cs
// Dibersihkan dari referensi GridPlacement yang sudah dihapus.
// Tidak perlu dipasang di object manapun — cukup ada di folder Scripts agar tidak error compile.

public class FurnitureManager : MonoBehaviour
{
    [Header("Pengaturan Pabrik (Legacy)")]
    public GameObject chairPrefab;
    public Transform spawnPoint;

    [Header("Pengaturan Dompet (Legacy)")]
    public Text txtSaldo;
    public int hargaKursi = 2000;

    private DatabaseReference dbReference;
    private int currentBalance = 0;

    void Start()
    {
        // Script ini sudah tidak aktif dipakai.
        // Semua fungsi sudah dipindah ke NetworkFurnitureManager.cs
        Debug.Log("[FurnitureManager] Script ini legacy, gunakan NetworkFurnitureManager.");
    }

    public void BeliKursiBaru()
    {
        // ✅ FIX: Ganti GridPlacement → DraggableFurniture
        Collider2D barangDiSpawn = Physics2D.OverlapCircle(spawnPoint.position, 0.1f);
        if (barangDiSpawn != null && barangDiSpawn.GetComponent<DraggableFurniture>() != null)
        {
            Debug.LogWarning("Transaksi ditolak: Area spawn masih terhalang.");
            return;
        }

        if (currentBalance >= hargaKursi)
        {
            int sisaSaldo = currentBalance - hargaKursi;
            dbReference.Child("Wallet").Child("balance").SetValueAsync(sisaSaldo);

            string uniqueID = "Kursi_" + System.DateTime.Now.Ticks;
            GameObject newChair = Instantiate(chairPrefab, spawnPoint.position, Quaternion.identity);

            // ✅ FIX: Ganti GridPlacement → DraggableFurniture
            DraggableFurniture drag = newChair.GetComponent<DraggableFurniture>();
            if (drag != null)
            {
                drag.idFirebase = uniqueID;
            }

            Debug.Log("Transaksi berhasil. ID: " + uniqueID + " | Sisa Saldo: " + sisaSaldo);
        }
        else
        {
            Debug.LogWarning("Transaksi ditolak: Saldo tidak mencukupi.");
        }
    }

    private void UpdateSaldoUI(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null) return;
        if (args.Snapshot != null && args.Snapshot.Value != null)
        {
            currentBalance = Convert.ToInt32(args.Snapshot.Value);
            if (txtSaldo != null)
                txtSaldo.text = "Saldo: Rp " + currentBalance.ToString();
        }
    }

    private void LoadSemuaFurniture()
    {
        dbReference.Child("Furniture").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || !task.IsCompleted || task.Result == null) return;

            foreach (DataSnapshot itemSnapshot in task.Result.Children)
            {
                string itemID = itemSnapshot.Key;
                if (itemSnapshot.HasChild("x") && itemSnapshot.HasChild("y"))
                {
                    float serverX = Convert.ToSingle(itemSnapshot.Child("x").Value);
                    float serverY = Convert.ToSingle(itemSnapshot.Child("y").Value);

                    Vector2 loadedPosition = new Vector2(serverX, serverY);
                    GameObject loadedChair = Instantiate(chairPrefab, loadedPosition, Quaternion.identity);

                    // ✅ FIX: Ganti GridPlacement → DraggableFurniture
                    DraggableFurniture drag = loadedChair.GetComponent<DraggableFurniture>();
                    if (drag != null) drag.idFirebase = itemID;
                }
            }
        });
    }

    private GameObject barangTerpilih;
    private string idBarangTerpilih;

    public void PilihBarang(GameObject barang, string id)
    {
        barangTerpilih = barang;
        idBarangTerpilih = id;
    }

    public void JualBarangTerpilih()
    {
        if (barangTerpilih != null && idBarangTerpilih != "")
        {
            int refund = hargaKursi / 2;
            int saldoBaru = currentBalance + refund;
            dbReference.Child("Wallet").Child("balance").SetValueAsync(saldoBaru);
            dbReference.Child("Furniture").Child(idBarangTerpilih).RemoveValueAsync();
            barangTerpilih = null;
            idBarangTerpilih = "";
        }
    }
}