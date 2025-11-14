using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDef", menuName = "Game/Weapons/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [Header("Identity")]
    public string itemId;                   // ต้องตรงกับไอเท็มใน EquipmentManager.WeaponId
    public WeaponType weaponType;
    public AmmoType ammoType;

    [Header("Visuals")]
    public Sprite gunSprite;
    public Vector2 muzzleLocalOffset = new(0.6f, 0.05f); // จุดปากกระบอก (หน่วย local)

    [Header("Ballistics (base)")]
    public GameObject bulletPrefab;
    public float fireRatePerSec = 6f;      // นัด/วินาที
    public float reloadSeconds = 1.6f;
    public int magazineSize = 15;
    public int maxDamage = 12;             // ใช้สุ่ม [max-3 .. max]
    public float bulletSpeed = 18f;
    public float bulletLife = 2.5f;
    public int pierceCount = 0;            // ทะลุศัตรูได้กี่ตัว

    [Header("Meta")]
    public float weight = 1f;
    public float length = 1f;
}
