using UnityEngine;
using System;

public class GunAttachSpawner_FromItemDB : MonoBehaviour
{
    [Header("Refs")]
    public EquipmentManager equip;
    public ItemDatabase itemDatabase;
    public Transform attachPoint;

    GameObject currentGun;
    string currentId;

    // ➕ Event: แจ้งเมื่อสปอว์น/ถอดปืน
    public event Action<GameObject, WeaponModule> OnGunSpawned;
    public event Action OnGunDespawned;

    void Reset() { attachPoint = transform; }

    void Awake()
    {
        if (!attachPoint) attachPoint = transform;
        if (!equip) equip = FindOne<EquipmentManager>();
        if (!itemDatabase) itemDatabase = FindOne<ItemDatabase>();
    }

    void OnEnable()
    {
        if (equip) equip.OnEquipmentChanged += HandleEquipChanged;
        Refresh();
    }

    void OnDisable()
    {
        if (equip) equip.OnEquipmentChanged -= HandleEquipChanged;
        Despawn();
    }

    void HandleEquipChanged() => Refresh();

    public void Refresh()
    {
        string id = equip ? equip.WeaponId : null;
        if (id == currentId && currentGun) return;

        if (currentGun) Despawn();
        if (string.IsNullOrEmpty(id)) { currentId = null; return; }

        var def = itemDatabase ? itemDatabase.GetById(id) : null;
        if (def == null) { currentId = null; return; }

        if (!def.TryGetModule<WeaponModule>(out var wmod) || !wmod.weaponPrefab)
        {
            currentId = null; return;
        }

        currentGun = Instantiate(wmod.weaponPrefab, attachPoint);
        currentGun.transform.localPosition = Vector3.zero;
        currentGun.transform.localRotation = Quaternion.identity;
        currentGun.transform.localScale = Vector3.one;

        var gunCtrl = currentGun.GetComponentInChildren<GunController2D>();
        if (gunCtrl) gunCtrl.InitializeFromWeaponModule(wmod);

        currentId = id;

        // 🔔 แจ้งผู้ฟังว่ามีปืนใหม่
        OnGunSpawned?.Invoke(currentGun, wmod);
    }

    public void Despawn()
    {
        if (currentGun) Destroy(currentGun);
        currentGun = null; currentId = null;
        OnGunDespawned?.Invoke();
    }

    public GameObject GetCurrentGunGO() => currentGun;

    static T FindOne<T>() where T : UnityEngine.Object
    {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
        return UnityEngine.Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            ?? UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
#else
        return UnityEngine.Object.FindObjectOfType<T>(true);
#endif
    }
}
