using UnityEngine;
using Firebase.Database;

public static class FirebaseHelper
{
    // Ambil FamilyID dari PlayerPrefs
    public static string GetFamilyID()
    {
        return PlayerPrefs.GetString("FamilyID", "");
    }

    // Ambil reference Firebase dengan FamilyID otomatis
    public static DatabaseReference GetFamilyRef()
    {
        string familyID = GetFamilyID();
        if (string.IsNullOrEmpty(familyID))
        {
            Debug.LogError("FamilyID tidak ditemukan! Pastikan sudah login.");
            return null;
        }
        return FirebaseDatabase.DefaultInstance.RootReference
            .Child("Families")
            .Child(familyID);
    }

    // Shortcut untuk akses node tertentu
    public static DatabaseReference GetRef(string path)
    {
        DatabaseReference familyRef = GetFamilyRef();
        if (familyRef == null) return null;
        return familyRef.Child(path);
    }
}