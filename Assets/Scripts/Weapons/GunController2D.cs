using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(SpriteRenderer))]
public class GunController2D : MonoBehaviour
{
    [Header("References")]
    public EquipmentManager equip;         // จะถูก autowire ถ้าไม่ตั้ง
    public InventoryLide inventory;        // จะถูก autowire ถ้าไม่ตั้ง
    public PlayerAmmoInventory ammoBag;    // จะถูก autowire ถ้าไม่ตั้ง
    public Camera worldCam;                // จะถูก autowire ถ้าไม่ตั้ง (Camera.main)

    [Header("UI")]
    public TMP_Text noAmmoText;
    public float noAmmoFlash = 0.6f;

    [Header("Transforms")]
    public Transform muzzle;               // จุดปากกระบอก
    public Transform pivot;                // โคนปืน (ใช้หมุนเล็ง)

    // ---- Runtime ----
    private SpriteRenderer sr;
    private WeaponModule runtimeBaseFromModule;   // อ้าง WeaponModule จาก ItemDatabase
    private bool reloading;
    private int mag;
    private float shotCooldown;
    private float noAmmoTimer;
    private FireMode fireMode = FireMode.SemiAuto;

    // === Properties สำหรับ UI/ระบบภายนอก ===
    public int CurrentMag => mag;
    public int MaxMag { get { var st = BuildStats(); return st.magazine; } }
    public WeaponModule GetWeaponModule() => runtimeBaseFromModule;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (!pivot) pivot = transform;
        ResolveRefs(); // autowire รอบแรก
    }

    void OnEnable()
    {
        ResolveRefs(); // เผื่อเพิ่งสปอว์นใต้ Player
        if (equip) equip.OnEquipmentChanged += HandleEquipChanged;
        HandleEquipChanged();
    }

    void OnDisable()
    {
        if (equip) equip.OnEquipmentChanged -= HandleEquipChanged;
    }

    // ================== AUTOWIRE ==================
    void ResolveRefs()
    {
        // กล้อง
        if (!worldCam) worldCam = Camera.main;

        // หาต้นทาง Player ก่อน (ปลอดภัยสุด)
        Transform player = null;

        // 1) ถ้าปืนอยู่ใต้ Player (ปกติ) ใช้ Parent chain หา
        var pc = GetComponentInParent<PlayerController2D>();
        if (pc) player = pc.transform;

        // 2) ไม่เจอ ลองหา Tag "Player"
        if (!player)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go) player = go.transform;
        }

        // Equipment / Inventory / Ammo
        if (!equip)
            equip = player ? player.GetComponent<EquipmentManager>() : FindOne<EquipmentManager>(true);

        if (!inventory)
            inventory = player ? player.GetComponent<InventoryLide>() : FindOne<InventoryLide>(true);

        if (!ammoBag)
        {
            // ใต้ player ก่อน
            if (player) ammoBag = player.GetComponentInChildren<PlayerAmmoInventory>(true);
            // บน player เอง
            if (!ammoBag && player) ammoBag = player.GetComponent<PlayerAmmoInventory>();
            // หาแบบทั้งซีน
            if (!ammoBag) ammoBag = FindOne<PlayerAmmoInventory>(true);
        }
    }

    static T FindOne<T>(bool includeInactive = false) where T : Object
    {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
        return includeInactive
            ? Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            : Object.FindFirstObjectByType<T>(FindObjectsInactive.Exclude);
#else
        return Object.FindObjectOfType<T>(includeInactive);
#endif
    }
    // =================================================

    // เรียกเมื่อเปลี่ยนอาวุธ (จาก EquipmentManager)
    void HandleEquipChanged()
    {
        // รีเซ็ตรันไทม์เล็กน้อย
        reloading = false;
        shotCooldown = 0f;
        noAmmoTimer = 0f;
        // mag จะตั้งใหม่อีกครั้งเมื่อ InitializeFromWeaponModule เรียกจาก Spawner
    }

    /// <summary>
    /// เรียกจาก GunAttachSpawner_FromItemDB ทันทีหลังสปอว์นปืนจาก ItemDatabase
    /// </summary>
    public void InitializeFromWeaponModule(WeaponModule wmod)
    {
        runtimeBaseFromModule = wmod;
        if (sr && wmod && wmod.equipSprite) sr.sprite = wmod.equipSprite;
        fireMode = wmod ? wmod.fireMode : FireMode.SemiAuto;

        EnsureMuzzle(wmod ? wmod.muzzleLocalOffset : new Vector2(0.6f, 0.05f));

        var st = BuildStats();
        mag = Mathf.Clamp(mag, 0, st.magazine);
        if (mag == 0) mag = st.magazine;
    }

    void EnsureMuzzle(Vector2 offset)
    {
        if (!pivot) pivot = transform;
        if (!muzzle)
        {
            var go = new GameObject("Muzzle");
            muzzle = go.transform;
            muzzle.SetParent(pivot, false);
        }
        // ใช้ค่า X บวกเสมอ ให้การหมุนเป็นตัวกำหนดซ้าย/ขวา
        muzzle.localPosition = new Vector3(Mathf.Abs(offset.x), offset.y, 0f);
    }

    void Update()
    {
        // เผื่อกรณีลำดับสปอว์น/เซ็ตอ้างอิงยังไม่ครบในเฟรมแรก ๆ
        if (!ammoBag || !equip || !worldCam) ResolveRefs();

        if (runtimeBaseFromModule == null) return;

        AimAtMouse();

        if (noAmmoText)
        {
            noAmmoTimer -= Time.deltaTime;
            noAmmoText.gameObject.SetActive(noAmmoTimer > 0f);
        }

        if (shotCooldown > 0f) shotCooldown -= Time.deltaTime;

        bool click = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool clickOnce = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool reloadPress = Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;

        if (reloadPress) TryReload();

        switch (fireMode)
        {
            case FireMode.FullAuto:
                if (click) TryFireContinuous();
                break;
            case FireMode.SemiAuto:
                if (clickOnce) TryFireContinuous();
                break;
            case FireMode.SingleFire:
                if (clickOnce) TrySingleFire();
                break;
        }
    }

    void AimAtMouse()
    {
        if (!worldCam) worldCam = Camera.main;
        Vector2 mp = Mouse.current != null ? Mouse.current.position.ReadValue() : (Vector2)Input.mousePosition;
        Vector2 wp = worldCam ? (Vector2)worldCam.ScreenToWorldPoint(mp)
                              : (Vector2)Camera.main.ScreenToWorldPoint(mp);
        Vector2 dir = (wp - (Vector2)pivot.position);
        if (dir.sqrMagnitude < 0.0001f) return;

        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        pivot.rotation = Quaternion.Euler(0, 0, ang);

        // ให้ sprite ปืนหงายถูกด้าน
        if (sr) sr.flipY = (ang > 90f || ang < -90f);
    }

    // -------- คำนวณค่าสถิติจาก WeaponModule + โมดูลเสริมใน Inventory --------
    struct CalcStats
    {
        public int magazine;
        public float fireInterval;
        public float reloadTime;
        public int maxDamage;
        public int pierce;
        public float bulletSpeed;
        public float bulletLife;
        public AmmoType ammoType;
        public GameObject bulletPrefab;
    }

    CalcStats BuildStats()
    {
        var baseMod = runtimeBaseFromModule;

        CalcStats s = new CalcStats
        {
            magazine = baseMod.magazineSize,
            fireInterval = Mathf.Max(0.01f, 1f / Mathf.Max(0.01f, baseMod.fireRatePerSec)),
            reloadTime = baseMod.reloadSeconds,
            maxDamage = baseMod.maxDamage,
            pierce = baseMod.pierceCount,
            bulletSpeed = baseMod.bulletSpeed,
            bulletLife = baseMod.bulletLife,
            ammoType = baseMod.ammoType,
            bulletPrefab = baseMod.bulletPrefab
        };

        // ผสานโมดูลเสริมจาก InventoryLide หากมี (ชื่อคลาสตัวอย่างตามที่เคยใช้)
        if (inventory != null && equip != null && !string.IsNullOrEmpty(equip.WeaponId))
        {
            string id = equip.WeaponId;

            if (inventory.TryGetModule<WeaponFireRateModule>(id, out var fr))
                s.fireInterval = Mathf.Max(0.01f, s.fireInterval / Mathf.Max(0.01f, fr.fireRateMul) - fr.fireRateAdd);

            if (inventory.TryGetModule<WeaponReloadModule>(id, out var rl))
                s.reloadTime = Mathf.Max(0.05f, s.reloadTime * Mathf.Max(0.01f, rl.reloadMul) - rl.reloadAdd);

            if (inventory.TryGetModule<WeaponAmmoModule>(id, out var am))
                s.magazine = Mathf.Max(1, Mathf.CeilToInt(s.magazine * Mathf.Max(0.01f, am.magazineMul)) + am.magazineAdd);

            if (inventory.TryGetModule<WeaponDamageBonusModule>(id, out var dm))
                s.maxDamage = Mathf.Max(1, s.maxDamage + dm.maxDamageAdd);
        }

        return s;
    }

    // ----------------- ยิง / รีโหลด -----------------
    void TryFireContinuous()
    {
        if (reloading) return;
        if (shotCooldown > 0f) return;

        var st = BuildStats();
        if (mag <= 0)
        {
            // ถ้ามีกระสุนสำรองในกระเป๋า → รีโหลดให้ได้
            if (ammoBag == null) ResolveRefs();
            if (ammoBag != null && ammoBag.Get(st.ammoType) > 0)
                TryReload();
            else
                FlashNoAmmo();

            shotCooldown = st.fireInterval;
            return;
        }

        FireOnce(st);
        mag = Mathf.Max(0, mag - 1);
        shotCooldown = st.fireInterval;
    }

    void TrySingleFire()
    {
        if (reloading) return;
        if (shotCooldown > 0f) return;

        var st = BuildStats();
        if (mag <= 0)
        {
            FlashNoAmmo();
            shotCooldown = st.fireInterval;
            return;
        }

        FireOnce(st);
        mag = Mathf.Max(0, mag - 1);

        // บังคับดีเลย์ยาวเพื่อ "ยิงได้ครั้งเดียวต่อกด/จนกว่าจะรีโหลด"
        shotCooldown = 9999f;
    }

    void FireOnce(CalcStats st)
    {
        if (!st.bulletPrefab) { Debug.LogWarning("[Gun] No bullet prefab."); return; }

        Vector2 dir = pivot.right;
        Vector3 spawnPos = muzzle ? muzzle.position : (pivot.position + (Vector3)(dir * 0.5f));

        var go = Instantiate(st.bulletPrefab, spawnPos, Quaternion.identity);

        // ใส่ความเร็ว
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = dir * st.bulletSpeed;
#else
            rb.velocity = dir * st.bulletSpeed;
#endif
        }

        // อาจมีสคริปต์ Bullet ของคุณเอง: ตั้งดาเมจ/ทะลุ ฯลฯ
        var bullet = go.GetComponent<Bullet>();
        if (bullet) bullet.Fire(dir, st.bulletSpeed, st.bulletLife, st.maxDamage, st.pierce);

        Destroy(go, st.bulletLife);
    }

    void TryReload()
    {
        if (reloading) return;

        // กันกรณียังไม่ได้ autowire สำเร็จ
        if (!ammoBag) ResolveRefs();

        var st = BuildStats();

        if (!ammoBag) { FlashNoAmmo(); return; }  // ยังหาไม่เจอจริง ๆ

        int need = st.magazine - mag;
        if (need <= 0) return;

        int got = ammoBag.Consume(st.ammoType, need);
        if (got <= 0) { FlashNoAmmo(); return; }

        StartCoroutine(CoReload(st.reloadTime, got));
    }

    IEnumerator CoReload(float sec, int toAdd)
    {
        reloading = true;
        yield return new WaitForSeconds(sec);
        mag = Mathf.Min(mag + toAdd, BuildStats().magazine);
        reloading = false;
    }

    void FlashNoAmmo()
    {
        if (!noAmmoText) return;
        noAmmoTimer = noAmmoFlash;
        noAmmoText.text = "No Ammo";
        noAmmoText.gameObject.SetActive(true);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (pivot)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pivot.position, pivot.position + pivot.right * 1.5f);
        }
        if (muzzle)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(muzzle.position, 0.05f);
        }
    }
#endif
}
