using UnityEngine;
using Firebase.Database;
using System;
using System.Collections;
using System.Collections.Generic;

public class FarmingTile : MonoBehaviour
{
    [Header("Config")]
    public string plotID;

    [Header("Visual Tanah (Lantai)")]
    public SpriteRenderer renderTanah;
    public Sprite gambarTanahKosong;
    public Sprite gambarTanahDicangkul;

    [Header("Visual Tanaman (Child)")]
    public SpriteRenderer renderTanaman;
    public List<Sprite> faseTumbuhGandum; // List buat fase tumbuh gandum
    public Sprite gambarSiapPanenGandum;
    public Sprite gambarHasilPanenGandum;

    [Header("Visual Lobak")]
    public List<Sprite> faseTumbuhLobak; // List buat fase tumbuh lobak
    public Sprite gambarSiapPanenLobak;
    public Sprite gambarHasilPanenLobak;

    private DatabaseReference dbRef;
    private FarmData currentData;

    // --- VARIABEL BARU UNTUK UI POP-UP ---
    public SeedSelectorUI seedSelectorUI; // Tarik script UI ke sini nanti

    void Start()
    {
        dbRef = FirebaseDatabase.DefaultInstance.RootReference;
        AttachListener();
    }

    private void AttachListener()
    {
        dbRef.Child("FarmPlots").Child(plotID).ValueChanged += (sender, args) => {
            if (args.DatabaseError != null) return;
            if (!args.Snapshot.Exists) { InisialisasiPlotBaru(); return; }

            string json = args.Snapshot.GetRawJsonValue();
            currentData = JsonUtility.FromJson<FarmData>(json);

            UnityMainThreadDispatcher.Instance().Enqueue(() => { UpdateVisual(); });
        };
    }

    void InisialisasiPlotBaru()
    {
        currentData = new FarmData("kosong", "none", 0, 0);
        UpdateDataKeServer();
    }

    private void OnMouseDown()
    {
        if (currentData == null) return;

        switch (currentData.status)
        {
            case "kosong": Cangkul(); break;
            case "dicangkul":
                // BUKA UI POP-UP, BUKAN LANGSUNG TANAM
                if (seedSelectorUI != null)
                {
                    seedSelectorUI.TampilkanPopUp(this);
                }
                break;
            case "siap_panen":
                // Cek tanaman apa yang dipanen biar untungnya beda
                if (currentData.plantType == "Gandum") Panen(1500);
                else if (currentData.plantType == "Lobak") Panen(7500);
                break;
        }
    }

    void Cangkul() { currentData.status = "dicangkul"; UpdateDataKeServer(); }

    // Fungsi ini sekarang dipanggil dari Script UI Pop-up
    public void Tanam(string jenis, int durasi, int modal)
    {
        dbRef.Child("Wallet").Child("balance").RunTransaction(mutableData => {
            if (mutableData.Value == null) return TransactionResult.Abort();
            int saldoSekarang = Convert.ToInt32(mutableData.Value);
            if (saldoSekarang >= modal)
            {
                mutableData.Value = saldoSekarang - modal;
                return TransactionResult.Success(mutableData);
            }
            return TransactionResult.Abort();
        }).ContinueWith(task => {
            if (task.IsCompleted && !task.IsFaulted)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    currentData.status = "ditanam";
                    currentData.plantType = jenis;
                    currentData.growthDuration = durasi;
                    currentData.plantedAt = DateTimeOffset.Now.ToUnixTimeSeconds();
                    UpdateDataKeServer();
                });
            }
            else
            {
                Debug.LogWarning("Saldo tidak cukup atau error transaksi.");
            }
        });
    }

    void Update()
    {
        if (currentData != null && currentData.status == "ditanam")
        {
            long sekarang = DateTimeOffset.Now.ToUnixTimeSeconds();
            long selesai = currentData.plantedAt + currentData.growthDuration;

            if (sekarang >= selesai)
            {
                currentData.status = "siap_panen";
                UpdateDataKeServer();
            }
            else
            {
                UpdateVisualGrowth(sekarang, currentData.plantedAt, selesai);
            }
        }
    }

    void UpdateVisualGrowth(long skrg, long mulai, long selesai)
    {
        if (renderTanaman == null) return;

        // Pilih list gambar yang bener berdasarkan jenis tanaman
        List<Sprite> faseAktif = currentData.plantType == "Gandum" ? faseTumbuhGandum : faseTumbuhLobak;

        if (faseAktif.Count == 0) return;

        float progress = (float)(skrg - mulai) / (selesai - mulai);
        int indexFase = Mathf.FloorToInt(progress * faseAktif.Count);
        indexFase = Mathf.Clamp(indexFase, 0, faseAktif.Count - 1);

        if (renderTanaman.sprite != faseAktif[indexFase])
            renderTanaman.sprite = faseAktif[indexFase];
    }

    void Panen(int untung)
    {
        dbRef.Child("Wallet").Child("balance").RunTransaction(mutableData => {
            if (mutableData.Value == null) return TransactionResult.Success(mutableData);
            int saldo = Convert.ToInt32(mutableData.Value);
            mutableData.Value = saldo + untung;
            return TransactionResult.Success(mutableData);
        });

        // Pilih gambar animasi berdasarkan jenis tanaman
        Sprite gambarTerbang = currentData.plantType == "Gandum" ? gambarHasilPanenGandum : gambarHasilPanenLobak;
        StartCoroutine(AnimasiPanenTerbang(gambarTerbang));

        currentData.status = "kosong";
        currentData.plantType = "none";
        UpdateDataKeServer();
    }

    IEnumerator AnimasiPanenTerbang(Sprite gambarPanen)
    {
        GameObject efek = new GameObject("EfekPanen");
        efek.transform.position = transform.position;
        SpriteRenderer sr = efek.AddComponent<SpriteRenderer>();
        sr.sprite = gambarPanen;
        sr.sortingOrder = 10;

        float durasi = 1f;
        float waktu = 0f;
        Vector3 posisiAwal = efek.transform.position;
        Vector3 posisiAkhir = posisiAwal + new Vector3(0, 1.5f, 0);

        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            efek.transform.position = Vector3.Lerp(posisiAwal, posisiAkhir, waktu / durasi);
            Color c = sr.color;
            c.a = Mathf.Lerp(1, 0, waktu / durasi);
            sr.color = c;
            yield return null;
        }
        Destroy(efek);
    }

    void UpdateVisual()
    {
        if (renderTanah == null || renderTanaman == null || currentData == null) return;

        if (currentData.status == "kosong")
        {
            renderTanah.sprite = gambarTanahKosong;
            renderTanah.color = Color.white;
            renderTanaman.sprite = null;
        }
        else if (currentData.status == "dicangkul")
        {
            renderTanah.sprite = gambarTanahDicangkul;
            renderTanah.color = Color.white;
            renderTanaman.sprite = null;
        }
        else if (currentData.status == "ditanam")
        {
            renderTanah.sprite = gambarTanahDicangkul;
            renderTanah.color = new Color(0.6f, 0.6f, 0.6f);
            // Gambar tanaman diurus oleh UpdateVisualGrowth
        }
        else if (currentData.status == "siap_panen")
        {
            renderTanah.sprite = gambarTanahDicangkul;
            renderTanah.color = new Color(0.6f, 0.6f, 0.6f);
            // Tampilkan gambar siap panen sesuai jenis tanaman
            renderTanaman.sprite = currentData.plantType == "Gandum" ? gambarSiapPanenGandum : gambarSiapPanenLobak;
        }
    }

    void UpdateDataKeServer()
    {
        string json = JsonUtility.ToJson(currentData);
        dbRef.Child("FarmPlots").Child(plotID).SetRawJsonValueAsync(json);
    }
}