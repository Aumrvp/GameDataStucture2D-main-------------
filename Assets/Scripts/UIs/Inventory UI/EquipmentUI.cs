// Assets/Scripts/UIs/Inventory UI/EquipmentUI.cs
using UnityEngine;

public class EquipmentUI : MonoBehaviour
{
    [Header("Refs")]
    public EquipmentManager equip;   // ลาก EquipmentManager
    public InventoryLide inventory;  // ถ้าเว้นว่าง จะ auto-wire
    public ItemDatabase database;    // ใช้เอา Icon/Name

    [Header("Equip Slots (ItemSlotUI)")]
    public ItemSlotUI slotWeapon;
    public ItemSlotUI slotHead;
    public ItemSlotUI slotBody;
    public ItemSlotUI slotBoots;
    public ItemSlotUI[] slotAccessories; // เท่ากับจำนวนช่อง Accessory

    bool warnedMissingInventory = false;

    void Awake() => AutoWireRefs();
    void OnEnable() { AutoWireRefs(); if (equip) equip.OnEquipmentChanged += Refresh; Refresh(); }
    void OnDisable() { if (equip) equip.OnEquipmentChanged -= Refresh; }

    void AutoWireRefs()
    {
        // หา inventory ให้อัตโนมัติถ้ายังว่าง
        if (inventory == null)
        {
            if (equip != null && equip.inventory != null)
                inventory = equip.inventory;
            else
                inventory = FindOne<InventoryLide>(includeInactive: true);
        }

        // หา database ให้อัตโนมัติถ้ายังว่าง
        if (database == null)
            database = FindOne<ItemDatabase>(includeInactive: true);
    }

    // -------- helper: compatible ทั้ง Unity ใหม่/เก่า ----------
    static T FindOne<T>(bool includeInactive = false) where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return includeInactive
            ? Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            : Object.FindFirstObjectByType<T>(FindObjectsInactive.Exclude);
#elif UNITY_2022_2_OR_NEWER
        // FindFirstObjectByType มีตั้งแต่ 2022.2
        return includeInactive
            ? Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            : Object.FindFirstObjectByType<T>(FindObjectsInactive.Exclude);
#else
        // fallback สำหรับ Unity เก่ากว่า
        return Object.FindObjectOfType<T>(includeInactive);
#endif
    }
    // -----------------------------------------------------------

    public void Refresh()
    {
        if (!equip || !database) return;

        SetEquipSlot(slotWeapon, equip.WeaponId, () => equip.Unequip(EquipSlotKind.Weapon));
        SetEquipSlot(slotHead, equip.HeadId, () => equip.Unequip(EquipSlotKind.Head));
        SetEquipSlot(slotBody, equip.BodyId, () => equip.Unequip(EquipSlotKind.Body));
        SetEquipSlot(slotBoots, equip.BootsId, () => equip.Unequip(EquipSlotKind.Boots));

        if (slotAccessories != null)
        {
            for (int i = 0; i < slotAccessories.Length; i++)
            {
                string id = (i < equip.Accessories.Count) ? equip.Accessories[i] : null;
                int idx = i;
                SetEquipSlot(slotAccessories[i], id, () => equip.Unequip(EquipSlotKind.Accessory, idx));
            }
        }
    }

    void SetEquipSlot(ItemSlotUI slot, string itemId, System.Action onUnequip)
    {
        if (!slot) return;

        if (string.IsNullOrEmpty(itemId))
        {
            slot.Set(null, "", 0);
            slot.SetExtra("");
            slot.ClearAction();
            slot.OnPrimaryClick = null;
            slot.OnRightClick = null;
            slot.OnGetTooltip = null;
            return;
        }

        var icon = database.GetIcon(itemId);
        var name = database.GetName(itemId) ?? itemId;

        slot.Set(icon, name, 1);
        slot.SetExtra("");

        // ปุ่มแดง UNEQUIP (แสดงตอน hover)
        var red = new Color(0.90f, 0.45f, 0.45f, 1f);
        slot.SetAction("UNEQUIP", red, () => onUnequip?.Invoke());

        // Tooltip: เอาค่า desc จากโมดูลใน inventory
        slot.OnGetTooltip = () =>
        {
            string desc = BuildDesc(itemId);
            return (icon, name, desc);
        };
    }

    string BuildDesc(string itemId)
    {
        if (inventory == null)
        {
            if (!warnedMissingInventory)
            {
                Debug.LogWarning("[EquipmentUI] Inventory reference is null. Tooltip desc will be empty.");
                warnedMissingInventory = true;
            }
            return "";
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        if (inventory.TryGetModule<EquipModule>(itemId, out var eq))
            sb.AppendLine($"Slot: {eq.slotKind}");

        if (inventory.TryGetModule<DamageModule>(itemId, out var dm))
            sb.AppendLine($"Damage: {dm.damage}");

        if (inventory.TryGetModule<DefenseModule>(itemId, out var df))
            sb.AppendLine($"Defense: {df.defense}");

        if (inventory.TryGetModule<HealModule>(itemId, out var hl))
            sb.AppendLine($"Heal: +{hl.healAmount}");

        return sb.ToString().TrimEnd();
    }

    // ปุ่มผ่าน Inspector (ถ้าต้องการ)
    public void Btn_Unequip_Weapon() => equip?.Unequip(EquipSlotKind.Weapon);
    public void Btn_Unequip_Head() => equip?.Unequip(EquipSlotKind.Head);
    public void Btn_Unequip_Body() => equip?.Unequip(EquipSlotKind.Body);
    public void Btn_Unequip_Boots() => equip?.Unequip(EquipSlotKind.Boots);
    public void Btn_Unequip_Accessory(int index) => equip?.Unequip(EquipSlotKind.Accessory, index);
}
