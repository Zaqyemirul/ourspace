using UnityEngine;

public class DraggableFurniture : MonoBehaviour
{
    [Header("Identitas")]
    public bool isLocked = true;
    public string idFirebase = "";
    public string tipeBarang = "";
    public string tempatSeharusnya = "";

    [Header("Grid (MVP: 1.0)")]
    public float gridSize = 1.0f;
    public float offsetX = 0.5f;
    public float offsetY = 0.5f;
    public int currentRotIndex = 0;

    [Header("Batas Area Geser")]
    public float batasYBawah = -2f;  // Batas bawah (lantai)
    public float batasYAtas = 0f;    // Batas atas (tembok)

    private SpriteRenderer sr;
    private Color warnaAsli;
    private NetworkFurnitureManager manager;
    private Vector3 posisiAman;
    private bool sedangDigeser = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) warnaAsli = sr.color;
        manager = FindFirstObjectByType<NetworkFurnitureManager>();
        posisiAman = transform.position;

        // Pastikan posisi awal juga dalam batas
        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, batasYBawah, batasYAtas);
        transform.position = pos;
    }

    void OnMouseDown()
    {
        Debug.Log("Klik terdeteksi di: " + gameObject.name);
        if (isLocked)
        {
            Debug.Log("Barang Terkunci. Memunculkan Menu...");
            manager?.MunculkanMenuFurnitur(gameObject, idFirebase);
        }
        else
        {
            Debug.Log("Barang Terbuka. Mulai Menggeser...");
            MulaiDigeser();
        }
    }

    void Update()
    {
        if (!sedangDigeser) return;
        if (Camera.main == null) return;

        if (Input.touchCount == 0)
        {
            Vector3 mp = Input.mousePosition;
            if (mp.x < 0 || mp.y < 0 || mp.x > Screen.width || mp.y > Screen.height) return;
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(mp);
            GeserKePosisi(worldPos);
            if (Input.GetMouseButtonUp(0))
                SelesaiDigeser();
        }
        else
        {
            Touch touch = Input.GetTouch(0);
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(touch.position);
            if (touch.phase == TouchPhase.Moved)
                GeserKePosisi(worldPos);
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                SelesaiDigeser();
        }
    }

    void GeserKePosisi(Vector2 worldPos)
    {
        float snapX = Mathf.Round((worldPos.x - offsetX) / gridSize) * gridSize + offsetX;
        float snapY = Mathf.Round((worldPos.y - offsetY) / gridSize) * gridSize + offsetY;

        // Batasi Y dalam area lantai saja - tidak bisa naik ke tembok!
        snapY = Mathf.Clamp(snapY, batasYBawah, batasYAtas);

        transform.position = new Vector3(snapX, snapY, 0);

        if (sr != null) sr.color = new Color(warnaAsli.r, warnaAsli.g, warnaAsli.b, 0.7f);
    }

    void SelesaiDigeser()
    {
        sedangDigeser = false;
        isLocked = true;

        // Ortu bebas taruh di mana saja tanpa validasi zona
        if (PlayerPrefs.GetString("Role", "Anak") == "Ortu")
        {
            posisiAman = transform.position;
            manager?.UpdatePosisiFirebase(idFirebase, transform.position);
            manager?.PlaySnapSound();
            if (sr != null) sr.color = warnaAsli;
            return;
        }

        // Anak harus taruh di zona yang benar
        bool diZonaBenar = CekZona();
        bool posisiKosong = CekPosisiKosong();

        if (diZonaBenar && posisiKosong)
        {
            posisiAman = transform.position;
            manager?.UpdatePosisiFirebase(idFirebase, transform.position);
            manager?.PlaySnapSound();
            if (sr != null) sr.color = warnaAsli;
            if (PlayerPrefs.GetString("Role", "Anak") == "Anak")
                FindFirstObjectByType<MissionManager>()?.CekDanSelesaikanMisi(tipeBarang, tempatSeharusnya);
        }
        else
        {
            transform.position = posisiAman;
            if (sr != null) sr.color = warnaAsli;

            // Notifikasi salah tempat
            if (!diZonaBenar)
                NotifikasiManager.Tampilkan("Barang tidak sesuai tempatnya!\nTaruh di ruangan yang benar.");
            else if (!posisiKosong)
                NotifikasiManager.Tampilkan("Posisi sudah ditempati!\nCoba tempat lain.");
        }
    }

    bool CekPosisiKosong()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.5f);
        foreach (var hit in hits)
        {
            if (hit.gameObject != this.gameObject &&
                hit.GetComponent<DraggableFurniture>() != null)
            {
                Debug.Log("Posisi sudah ditempati: " + hit.gameObject.name);
                return false;
            }
        }
        return true;
    }

    bool CekZona()
    {
        if (string.IsNullOrEmpty(tempatSeharusnya)) return true;
        Collider2D[] hits = Physics2D.OverlapPointAll(transform.position);
        foreach (var hit in hits)
        {
            if (hit.CompareTag(tempatSeharusnya))
                return true;
        }
        return false;
    }

    public void MulaiDigeser()
    {
        isLocked = false;
        sedangDigeser = true;
        posisiAman = transform.position;
    }
}