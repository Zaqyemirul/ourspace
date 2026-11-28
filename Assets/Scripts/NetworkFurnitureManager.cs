using UnityEngine;
using TMPro;
using Firebase.Database;
using System;
using System.Collections.Generic;

public class NetworkFurnitureManager : MonoBehaviour
{
    [Header("Katalog Furnitur")]
    public List<DataBarang> katalogBarang = new List<DataBarang>();

    [Header("Prefab Furnitur")]
    public GameObject prefabFurnitur;

    [Header("UI")]
    public GameObject panelMenuFurnitur;
    public TMP_Text txtSaldo;
    // VARIABEL BARU: Offset untuk mengatur seberapa tinggi panel muncul di atas kasur
    public float offsetAtas = 150f; 

    [System.Serializable]
    public class DataBarang
    {
        public string idBarang;
        public string namaBarang;
        public int harga;
        public string ruanganTujuan;
        public Sprite gambar;
        public Sprite[] gambarArah;
    }

    private DatabaseReference dbRef;
    private Dictionary<string, GameObject> spawnedItems = new Dictionary<string, GameObject>();
    private GameObject barangTerpilih;
    private string idBarangTerpilih;
    private int saldoSekarang = 0;
    private AudioSource audioSource;
    private Canvas rootCanvas; // Untuk cache Canvas utama

    void Start()
    {
        dbRef = FirebaseHelper.GetFamilyRef();
        audioSource = gameObject.AddComponent<AudioSource>();

        if (panelMenuFurnitur != null)
        {
            panelMenuFurnitur.SetActive(false);
            // Cache Canvas utama agar tidak perlu dicari berulang kali
            rootCanvas = panelMenuFurnitur.GetComponentInParent<Canvas>();
        }

        DengarkanFurnitur();
        DengarkanSaldo();
    }

    // =====================
    // DENGARKAN FIREBASE
    // =====================

    void DengarkanFurnitur()
    {
        // Saat ada furnitur baru ditambah
        dbRef.Child("Furniture").ChildAdded += (sender, args) =>
        {
            if (args.DatabaseError != null || !args.Snapshot.Exists) return;
            string id = args.Snapshot.Key;
            if (spawnedItems.ContainsKey(id)) return;

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                SpawnFurnitur(id, args.Snapshot);
            });
        };

        // Saat posisi furnitur berubah
        dbRef.Child("Furniture").ChildChanged += (sender, args) =>
        {
            if (args.DatabaseError != null || !args.Snapshot.Exists) return;
            string id = args.Snapshot.Key;

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (!spawnedItems.ContainsKey(id) || spawnedItems[id] == null) return;

                float x = Convert.ToSingle(args.Snapshot.Child("posX").Value ?? 0);
                float y = Convert.ToSingle(args.Snapshot.Child("posY").Value ?? 0);
                spawnedItems[id].transform.position = new Vector3(x, y, 0);
            });
        };

        // Saat furnitur dihapus
        dbRef.Child("Furniture").ChildRemoved += (sender, args) =>
        {
            string id = args.Snapshot.Key;
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (spawnedItems.ContainsKey(id))
                {
                    if (spawnedItems[id] != null) Destroy(spawnedItems[id]);
                    spawnedItems.Remove(id);
                }
            });
        };
    }

    void DengarkanSaldo()
    {
        dbRef.Child("Wallet").Child("balance").ValueChanged += (sender, args) =>
        {
            if (args.DatabaseError != null || !args.Snapshot.Exists) return;
            saldoSekarang = Convert.ToInt32(args.Snapshot.Value);

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (txtSaldo != null)
                    txtSaldo.text = "Saldo: Rp " + saldoSekarang.ToString("N0");
            });
        };
    }

    // =====================
    // SPAWN FURNITUR
    // =====================

    void SpawnFurnitur(string id, DataSnapshot snapshot)
    {
        if (prefabFurnitur == null) return;

        string type = snapshot.Child("type").Exists ? snapshot.Child("type").Value.ToString() : "";
        float x = snapshot.Child("posX").Exists ? Convert.ToSingle(snapshot.Child("posX").Value) : 0;
        float y = snapshot.Child("posY").Exists ? Convert.ToSingle(snapshot.Child("posY").Value) : 0;
        string ruangan = snapshot.Child("areaType").Exists ? snapshot.Child("areaType").Value.ToString() : "";

        // Cari data barang di katalog
        DataBarang data = katalogBarang.Find(b => b.idBarang == type);
        if (data == null)
        {
            Debug.LogWarning("Barang tidak ada di katalog: " + type);
            return;
        }

        // Spawn object
        GameObject obj = Instantiate(prefabFurnitur, new Vector3(x, y, 0), Quaternion.identity);
        spawnedItems[id] = obj;

        // Set sprite
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null && data.gambar != null)
        {
            sr.sprite = data.gambar;
            sr.sortingOrder = 2; // Selalu di atas tilemap
        }

        // Set collider sesuai ukuran sprite
        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col != null && sr != null && sr.sprite != null)
        {
            col.size = sr.sprite.bounds.size * 0.9f;
            col.offset = sr.sprite.bounds.center;
            col.isTrigger = false; // Bisa diklik!
        }

        // Set DraggableFurniture
        DraggableFurniture drag = obj.GetComponent<DraggableFurniture>();
        if (drag != null)
        {
            drag.idFirebase = id;
            drag.tipeBarang = type;
            drag.tempatSeharusnya = ruangan;
            drag.isLocked = true;
        }
    }

    // =====================
    // MENU FURNITUR
    // =====================

    public void MunculkanMenuFurnitur(GameObject barang, string idFirebase)
    {
        if (barangTerpilih == barang && panelMenuFurnitur != null && panelMenuFurnitur.activeSelf)
        {
            TutupMenuFurnitur();
            return;
        }
        Debug.Log("MunculkanMenuFurnitur dipanggil!");

        barangTerpilih = barang;
        idBarangTerpilih = idFirebase;

        if (panelMenuFurnitur != null && rootCanvas != null)
        {
            panelMenuFurnitur.SetActive(true);

            RectTransform rect = panelMenuFurnitur.GetComponent<RectTransform>();
            RectTransform canvasRect = rootCanvas.GetComponent<RectTransform>();

            if (rect != null && canvasRect != null)
            {
                // 1. Dapatkan posisi dunia dari kasur
                Vector3 worldPos = barang.transform.position;

                // 2. Ubah posisi dunia menjadi posisi layar
                Vector2 screenPos = rootCanvas.worldCamera.WorldToScreenPoint(worldPos);

                // 3. Ubah posisi layar menjadi posisi lokal Canvas
                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPos,
                    rootCanvas.worldCamera,
                    out localPoint
                );

                // 4. Tentukan posisi target awal (di atas kasur)
                Vector2 targetPos = new Vector2(localPoint.x, localPoint.y + offsetAtas);

                // ==========================================
                // JURUS SAKTI ANTI-OUT OF BOUNDS (CLAMPING)
                // ==========================================

                // Ambil ukuran panel lu
                float panelLebar = rect.rect.width;
                float panelTinggi = rect.rect.height;

                // Kasih margin/jarak napas sedikit biar nggak mepet banget ke bezel HP
                float margin = 20f;

                // Hitung batas mentok Kiri, Kanan, Bawah, Atas
                float minX = canvasRect.rect.xMin + (panelLebar * rect.pivot.x) + margin;
                float maxX = canvasRect.rect.xMax - (panelLebar * (1f - rect.pivot.x)) - margin;
                float minY = canvasRect.rect.yMin + (panelTinggi * rect.pivot.y) + margin;
                float maxY = canvasRect.rect.yMax - (panelTinggi * (1f - rect.pivot.y)) - margin;

                // KUNCI POSISI TARGET: Kalau ngelewatin batas, paksa berhenti di batasnya!
                targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
                targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

                // 5. Terapkan posisinya yang udah aman
                rect.anchoredPosition = targetPos;
            }

            Debug.Log("Panel diaktifkan dan dikunci aman di dalam layar!");
        }
        DraggableFurniture drag = barang.GetComponent<DraggableFurniture>();
        DataBarang data = katalogBarang.Find(b => b.idBarang == drag?.tipeBarang);
        Transform btnPutar = panelMenuFurnitur.transform.Find("Btn_Putar");
        if (btnPutar != null)
        {
            bool bisaDiputar = data != null && data.gambarArah != null && data.gambarArah.Length > 0;
            btnPutar.gameObject.SetActive(bisaDiputar);
        }
        Transform btnJual = panelMenuFurnitur.transform.Find("Btn_Jual");
        if (btnJual != null)
        {
            bool adalahAnak = PlayerPrefs.GetString("Role", "Anak") == "Anak";
            btnJual.gameObject.SetActive(adalahAnak);
        }
    }

    public void TutupMenuFurnitur()
    {
        // Fungsi ini murni cuma buat nyembunyiin panel dan ngereset data
        if (panelMenuFurnitur != null)
            panelMenuFurnitur.SetActive(false);

        barangTerpilih = null;
        idBarangTerpilih = "";
    }

    public void AksiGeser()
    {
        if (barangTerpilih == null) return;

        DraggableFurniture drag = barangTerpilih.GetComponent<DraggableFurniture>();
        if (drag != null)
        {
            drag.isLocked = false; // Buka kunci barangnya
            Debug.Log("Barang di-unlock! Silakan klik lagi kasurnya untuk menggeser.");
        }

        // Setelah tombol dipencet, tutup panelnya
        TutupMenuFurnitur();
    }

    public void AksiJual()
    {
        if (string.IsNullOrEmpty(idBarangTerpilih)) return;

        // Simpan dulu sebelum TutupMenuFurnitur reset semuanya!
        string keyAman = idBarangTerpilih;
        DataBarang data = katalogBarang.Find(b => b.idBarang == barangTerpilih?.GetComponent<DraggableFurniture>()?.tipeBarang);
        int refund = data != null ? data.harga / 2 : 0;

        TutupMenuFurnitur();

        KonfirmasiManager.Tampilkan(
            "Yakin mau jual " + (data?.namaBarang ?? "barang") + "?\nDapat Rp " + refund.ToString("N0"),
            () => {
                dbRef.Child("Wallet").Child("balance").SetValueAsync(saldoSekarang + refund);
                dbRef.Child("Furniture").Child(keyAman).RemoveValueAsync();
                NotifikasiManager.Tampilkan("Terjual!\nSaldo bertambah Rp " + refund.ToString("N0"));
            }
        );
    }

    public void AksiPutar()
    {
        if (barangTerpilih == null) return;

        DraggableFurniture drag = barangTerpilih.GetComponent<DraggableFurniture>();
        if (drag == null) return;

        DataBarang data = katalogBarang.Find(b => b.idBarang == drag.tipeBarang);
        if (data == null) return;

        SpriteRenderer sr = barangTerpilih.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        // Kalau tidak ada gambar arah, skip
        if (data.gambarArah == null || data.gambarArah.Length == 0)
        {
            NotifikasiManager.Tampilkan("Barang ini tidak bisa diputar!");
            TutupMenuFurnitur();
            return;
        }

        // Putar ke sisi berikutnya
        drag.currentRotIndex = (drag.currentRotIndex + 1) % data.gambarArah.Length;
        sr.sprite = data.gambarArah[drag.currentRotIndex];

        // Update ke Firebase
        dbRef.Child("Furniture").Child(idBarangTerpilih).Child("rotIndex").SetValueAsync(drag.currentRotIndex);

        TutupMenuFurnitur();
    }

    // =====================
    // UTILITIES
    // =====================

    public void UpdatePosisiFirebase(string id, Vector3 pos)
    {
        if (string.IsNullOrEmpty(id)) return;
        dbRef.Child("Furniture").Child(id).Child("posX").SetValueAsync((double)pos.x);
        dbRef.Child("Furniture").Child(id).Child("posY").SetValueAsync((double)pos.y);
    }

    public void MatikanGrid() { }

    public void PlaySnapSound()
    {
        if (audioSource != null)
            audioSource.Play();
    }

    public void AksiMasukTas()
    {
        if (barangTerpilih == null || string.IsNullOrEmpty(idBarangTerpilih)) return;

        DraggableFurniture drag = barangTerpilih.GetComponent<DraggableFurniture>();
        if (drag == null) return;

        // Simpan dulu sebelum TutupMenuFurnitur reset semuanya!
        string idAman = idBarangTerpilih;
        string tipeAman = drag.tipeBarang;
        DataBarang data = katalogBarang.Find(b => b.idBarang == tipeAman);

        TutupMenuFurnitur();

        KonfirmasiManager.Tampilkan(
            "Masukkan " + (data?.namaBarang ?? "barang") + " ke Tas?",
            () => {
                InventoryManager inv = FindFirstObjectByType<InventoryManager>();
                inv?.MasukkanKeTas(idAman, tipeAman);
                NotifikasiManager.Tampilkan("Barang masuk Tas!");
            }
        );
    }

}