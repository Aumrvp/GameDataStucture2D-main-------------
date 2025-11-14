using UnityEngine;
using TMPro;
using System.Collections;

public class AmmoUIText : MonoBehaviour
{
    [Header("References")]
    public TMP_Text ammoText;
    public EquipmentManager equip;
    public GunAttachSpawner_FromItemDB spawner;
    public PlayerAmmoInventory ammoBag;

    private GunController2D currentGun;
    private WeaponModule currentWmod;
    private string currentWeaponId = "";
    private AmmoType? currentAmmoType;
    private Coroutine retryCo;

    void Awake()
    {
        if (!ammoText) ammoText = GetComponent<TMP_Text>();
        if (!equip) equip = FindOne<EquipmentManager>();
        if (!spawner) spawner = FindOne<GunAttachSpawner_FromItemDB>();
        if (!ammoBag) ammoBag = FindOne<PlayerAmmoInventory>();
    }

    void OnEnable()
    {
        if (equip != null) equip.OnEquipmentChanged += OnEquipChanged;
        if (spawner != null) { spawner.OnGunSpawned += OnGunSpawned; spawner.OnGunDespawned += OnGunDespawned; }
        // เริ่มจากรีเฟรช 1 ครั้ง
        HardRefresh();
    }

    void OnDisable()
    {
        if (equip != null) equip.OnEquipmentChanged -= OnEquipChanged;
        if (spawner != null) { spawner.OnGunSpawned -= OnGunSpawned; spawner.OnGunDespawned -= OnGunDespawned; }
        if (retryCo != null) StopCoroutine(retryCo);
    }

    void Update()
    {
        // อัปเดตตัวเลขทุกเฟรมแบบเบา ๆ
        if (!ammoText) return;

        if (currentGun == null)
        {
            ammoText.text = "- / -";
            return;
        }

        int curMag = currentGun.CurrentMag;
        int maxMag = currentGun.MaxMag;

        int reserve = 0;
        if (ammoBag != null && currentAmmoType.HasValue)
            reserve = ammoBag.Get(currentAmmoType.Value);

        ammoText.text = $"{curMag} / {maxMag} | Ammo: {reserve}";
    }

    // ===== events =====
    void OnEquipChanged()
    {
        // เมื่อเปลี่ยนไอดี ให้ไล่หา gun ใหม่ (เผื่อยังไม่สปอว์น จะมี retry)
        HardRefresh();
    }

    void OnGunSpawned(GameObject go, WeaponModule wmod)
    {
        BindGun(go, wmod);
    }

    void OnGunDespawned()
    {
        currentGun = null;
        currentWmod = null;
        currentAmmoType = null;
        currentWeaponId = "";
    }

    // ===== logic =====
    void HardRefresh()
    {
        currentWeaponId = equip ? equip.WeaponId : "";
        currentGun = null; currentWmod = null; currentAmmoType = null;

        // ลอง binding ทันทีจาก spawner
        if (spawner != null && spawner.GetCurrentGunGO() != null)
        {
            var go = spawner.GetCurrentGunGO();
            var wmod = go.GetComponentInChildren<GunController2D>()?.GetWeaponModule();
            BindGun(go, wmod);
            if (currentGun) return;
        }

        // ถ้ายังไม่เจอ ให้ retry หา gun สักพัก (กัน timing)
        if (retryCo != null) StopCoroutine(retryCo);
        retryCo = StartCoroutine(CoRetryBind(1f)); // ลอง 1 วิ (20 เฟรม)
    }

    IEnumerator CoRetryBind(float maxSeconds)
    {
        float t = 0f;
        int frameBudget = 20;
        while (t < maxSeconds && frameBudget-- > 0 && currentGun == null)
        {
            TryFindFromSpawnerNow();
            if (currentGun) yield break;

            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    void TryFindFromSpawnerNow()
    {
        if (spawner == null) return;
        var go = spawner.GetCurrentGunGO();
        if (!go) return;

        var gc = go.GetComponentInChildren<GunController2D>();
        if (!gc) return;

        BindGun(go, gc.GetWeaponModule());
    }

    void BindGun(GameObject gunGO, WeaponModule wmod)
    {
        if (!gunGO) return;

        var gc = gunGO.GetComponentInChildren<GunController2D>();
        if (!gc) return;

        currentGun = gc;
        currentWmod = wmod;

        // กำหนดชนิดกระสุน
        if (wmod != null) currentAmmoType = wmod.ammoType;
        else
        {
            // ถ้าไม่มี wmod ให้ลองดึงจาก gun อีกที
            var wm = gc.GetWeaponModule();
            if (wm != null) currentAmmoType = wm.ammoType;
        }
    }

    // ---------- helper ----------
    static T FindOne<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
        return Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            ?? Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
#else
        return Object.FindObjectOfType<T>(true);
#endif
    }
}
