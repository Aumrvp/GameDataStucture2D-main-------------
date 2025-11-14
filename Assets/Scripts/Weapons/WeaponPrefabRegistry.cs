using UnityEngine;

[CreateAssetMenu(fileName = "WeaponPrefabRegistry", menuName = "Game/Weapons/Weapon Prefab Registry")]
public class WeaponPrefabRegistry : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string itemId;      // ต้องตรงกับ EquipmentManager.WeaponId
        public GameObject prefab;  // Prefab ปืน (มี GunController2D อยู่ภายใน)
    }

    public Entry[] entries;

    public GameObject GetPrefab(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        for (int i = 0; i < entries.Length; i++)
        {
            if (!string.IsNullOrEmpty(entries[i].itemId) && entries[i].itemId == id)
                return entries[i].prefab;
        }
        return null;
    }
}
