using UnityEngine;

public enum FireMode
{
    SemiAuto,   // ยิงทีละนัด เมื่อกดคลิก (กดซ้ำได้)
    FullAuto,   // ยิงรัวค้างปุ่มได้
    SingleFire  // ยิงทีละนัด/ต่อการกดหนึ่งครั้ง (เหมาะกับ RPG; แนะนำ magazineSize = 1)
}

/// <summary>
/// Module ของไอเท็มประเภท "อาวุธปืน"
/// แนบไว้ใน ItemDefinition.modules (ระบบ Inventory/ItemDatabase ของคุณ)
/// </summary>
[CreateAssetMenu(menuName = "Game/Items/Modules/Weapon Module", fileName = "WeaponModule_")]
public class WeaponModule : ItemModule
{
    [Header("Prefab & Visuals")]
    [Tooltip("Prefab ปืนที่สปอว์นไปติดที่มือ (ควรมี GunController2D อยู่ภายใน)")]
    public GameObject weaponPrefab;
    public Vector2 muzzleLocalOffset = new(0.6f, 0.05f);
    public Sprite equipSprite;

    [Header("Ballistics / Base Stats")]
    public GameObject bulletPrefab;
    public float fireRatePerSec = 6f;
    public float reloadSeconds = 1.6f;
    public int magazineSize = 12;
    public int maxDamage = 10;
    public float bulletSpeed = 18f;
    public float bulletLife = 2.5f;
    public int pierceCount = 0;

    [Header("Meta")]
    public AmmoType ammoType;
    public FireMode fireMode = FireMode.SemiAuto;
    public float weight = 1f;
    public float length = 1f;
}
