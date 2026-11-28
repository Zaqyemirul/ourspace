using UnityEngine;
using Firebase.Database;
using System;
using System.Collections;

public class SocialManager : MonoBehaviour
{
    [Header("ID Pemain")]
    public string myID = "Player_Cowo";
    public string partnerID = "Player_Cewe";

    [Header("Titik Muncul 4 Ruangan (Spawn Points)")]
    public Transform titikTamu;
    public Transform titikKamar;
    public Transform titikDapur;
    public Transform titikKebun;

    [Header("Avatar SAYA (Lokal)")]
    public GameObject avatarSaya;
    public SpriteRenderer visualSaya;

    [Header("Avatar PASANGAN (Dummy)")]
    public GameObject avatarPartner;
    public SpriteRenderer visualPartner;

    [Header("UI & Aset Emote")]
    public GameObject panelEmote;
    public SpriteRenderer bubbleSaya;
    public SpriteRenderer bubblePartner;
    public Sprite spriteHeart, spriteSmile, spriteSad;

    [Header("Aset Gambar COWO (4 Arah)")]
    public Sprite cowoDepan;
    public Sprite cowoBelakang;
    public Sprite cowoKanan;
    public Sprite cowoKiri;

    [Header("Aset Gambar CEWE (4 Arah)")]
    public Sprite ceweDepan;
    public Sprite ceweBelakang;
    public Sprite ceweKanan;
    public Sprite ceweKiri;

    private DatabaseReference dbRef;
    private long lastPartnerEmoteTime = 0;
    private string myCurrentFacing = "depan";

    void Start()
    {
        string roleTerpilih = PlayerPrefs.GetString("MyRole", "Player_Cowo");

        myID = roleTerpilih;
        partnerID = (myID == "Player_Cowo") ? "Player_Cewe" : "Player_Cowo";

        dbRef = FirebaseDatabase.DefaultInstance.RootReference;

        if (avatarPartner != null) avatarPartner.SetActive(false);
        if (avatarSaya != null) avatarSaya.SetActive(true);
        if (panelEmote != null) panelEmote.SetActive(false);
        if (bubbleSaya != null) bubbleSaya.gameObject.SetActive(false);
        if (bubblePartner != null) bubblePartner.gameObject.SetActive(false);

        UpdateSprite(visualSaya, myID, "depan");

        // Set awal muncul otomatis di Ruang Tamu
        if (avatarSaya != null && titikTamu != null)
        {
            avatarSaya.transform.position = titikTamu.position;
        }

        SetupMyPresence();
        ListenToPartner();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == avatarSaya)
            {
                TogglePanelEmote();
            }
        }
    }

    void SetupMyPresence()
    {
        DatabaseReference isConnectedRef = FirebaseDatabase.DefaultInstance.GetReference(".info/connected");
        isConnectedRef.ValueChanged += (sender, args) => {
            if (args.DatabaseError != null || !(bool)args.Snapshot.Value) return;

            dbRef.Child("Status").Child(myID).Child("state").SetValueAsync("online");
            dbRef.Child("Status").Child(myID).Child("facing").SetValueAsync("depan");
            dbRef.Child("Status").Child(myID).Child("location").SetValueAsync("Tamu"); // Default location
            dbRef.Child("Status").Child(myID).Child("state").OnDisconnect().SetValue("offline");
        };
    }

    public void TogglePanelEmote()
    {
        if (panelEmote != null) panelEmote.SetActive(!panelEmote.activeSelf);
    }

    public void PutarArah()
    {
        if (myCurrentFacing == "depan") myCurrentFacing = "kanan";
        else if (myCurrentFacing == "kanan") myCurrentFacing = "belakang";
        else if (myCurrentFacing == "belakang") myCurrentFacing = "kiri";
        else myCurrentFacing = "depan";

        dbRef.Child("Status").Child(myID).Child("facing").SetValueAsync(myCurrentFacing);
        UpdateSprite(visualSaya, myID, myCurrentFacing);

        if (panelEmote != null) panelEmote.SetActive(false);
    }

    // FUNGSI INI YANG BAKAL DIPANGGIL SAMA TOMBOL UI
    public void LaporPindahLokasi(string namaArea)
    {
        dbRef.Child("Status").Child(myID).Child("location").SetValueAsync(namaArea);

        if (avatarSaya != null)
        {
            if (namaArea == "Tamu" && titikTamu != null) avatarSaya.transform.position = titikTamu.position;
            else if (namaArea == "Kamar" && titikKamar != null) avatarSaya.transform.position = titikKamar.position;
            else if (namaArea == "Dapur" && titikDapur != null) avatarSaya.transform.position = titikDapur.position;
            else if (namaArea == "Kebun" && titikKebun != null) avatarSaya.transform.position = titikKebun.position;
        }
    }

    public void KirimEmote(string tipe)
    {
        long timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        dbRef.Child("Status").Child(myID).Child("lastEmote").SetValueAsync(tipe);
        dbRef.Child("Status").Child(myID).Child("emoteTime").SetValueAsync(timestamp);
        StartCoroutine(TampilkanEmote(bubbleSaya, tipe));

        if (panelEmote != null) panelEmote.SetActive(false);
    }

    void ListenToPartner()
    {
        dbRef.Child("Status").Child(partnerID).ValueChanged += (sender, args) => {
            if (args.DatabaseError != null || !args.Snapshot.Exists) return;

            string state = args.Snapshot.Child("state").Exists ? args.Snapshot.Child("state").Value.ToString() : "offline";
            string location = args.Snapshot.Child("location").Exists ? args.Snapshot.Child("location").Value.ToString() : "Tamu";
            string facing = args.Snapshot.Child("facing").Exists ? args.Snapshot.Child("facing").Value.ToString() : "depan";

            UpdateAvatarPartner(state, location, facing);

            if (args.Snapshot.Child("emoteTime").Exists && args.Snapshot.Child("lastEmote").Exists)
            {
                long emoteTime = (long)args.Snapshot.Child("emoteTime").Value;
                string tipeEmote = args.Snapshot.Child("lastEmote").Value.ToString();

                if (emoteTime > lastPartnerEmoteTime)
                {
                    lastPartnerEmoteTime = emoteTime;
                    StartCoroutine(TampilkanEmote(bubblePartner, tipeEmote));
                }
            }
        };
    }

    void UpdateAvatarPartner(string state, string location, string facing)
    {
        if (avatarPartner == null) return;

        if (state == "online")
        {
            UpdateSprite(visualPartner, partnerID, facing);
            avatarPartner.SetActive(true);

            // Avatar pasangan digeser 3 unit ke kanan biar ga numpuk/dempetan
            Vector3 geserSamping = new Vector3(3f, 0, 0);
            if (location == "Tamu" && titikTamu != null) avatarPartner.transform.position = titikTamu.position + geserSamping;
            else if (location == "Kamar" && titikKamar != null) avatarPartner.transform.position = titikKamar.position + geserSamping;
            else if (location == "Dapur" && titikDapur != null) avatarPartner.transform.position = titikDapur.position + geserSamping;
            else if (location == "Kebun" && titikKebun != null) avatarPartner.transform.position = titikKebun.position + geserSamping;
        }
        else
        {
            avatarPartner.SetActive(false);
        }
    }

    void UpdateSprite(SpriteRenderer renderer, string playerID, string facing)
    {
        if (renderer == null) return;
        bool isCowo = playerID.Contains("Cowo");

        if (facing == "depan") renderer.sprite = isCowo ? cowoDepan : ceweDepan;
        else if (facing == "belakang") renderer.sprite = isCowo ? cowoBelakang : ceweBelakang;
        else if (facing == "kanan") renderer.sprite = isCowo ? cowoKanan : ceweKanan;
        else if (facing == "kiri") renderer.sprite = isCowo ? cowoKiri : ceweKiri;

        if (renderer.sprite == null)
        {
            Debug.LogError($"Sprite {facing} untuk {playerID} kosong di Inspector!");
        }
    }

    IEnumerator TampilkanEmote(SpriteRenderer bubble, string tipe)
    {
        if (bubble == null) yield break;

        if (tipe == "heart") bubble.sprite = spriteHeart;
        else if (tipe == "smile") bubble.sprite = spriteSmile;
        else if (tipe == "sad") bubble.sprite = spriteSad;

        bubble.gameObject.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        bubble.gameObject.SetActive(false);
    }
}