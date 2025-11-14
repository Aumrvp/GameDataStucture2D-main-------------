using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [Header("Refs")]
    public InventoryLide inventory;   // อ้างอินเวนทอรีเดิม

    [Header("Accessory capacity")]
    [Min(0)] public int accessorySlots = 3;

    [Header("Rules")]
    public bool allowDuplicateAccessories = true;

    // สถานะสวมใส่ (itemId; ว่าง = null/empty)
    [SerializeField] private string weaponId;
    [SerializeField] private string headId;
    [SerializeField] private string bodyId;
    [SerializeField] private string bootsId;
    [SerializeField] private List<string> accessories = new();

    public string WeaponId => weaponId;
    public string HeadId => headId;
    public string BodyId => bodyId;
    public string BootsId => bootsId;
    public IReadOnlyList<string> Accessories => accessories;

    public System.Action OnEquipmentChanged;

    void Awake()
    {
        while (accessories.Count < accessorySlots) accessories.Add(null);
        if (accessories.Count > accessorySlots)
            accessories.RemoveRange(accessorySlots, accessories.Count - accessorySlots);
    }

    public bool CanEquip(string itemId, out EquipSlotKind slotKind)
    {
        slotKind = EquipSlotKind.Weapon;
        if (!inventory || string.IsNullOrEmpty(itemId)) return false;
        if (!inventory.TryGetModule<EquipModule>(itemId, out var equip)) return false;
        slotKind = equip.slotKind;
        return true;
    }

    /// Equip by clicking an item in the inventory grid.
    /// - Remove 1 from inventory.
    /// - Put into appropriate slot (swap old back to inventory if needed).
    public bool Equip(string itemId)
    {
        if (!CanEquip(itemId, out var kind)) return false;

        // ต้องมีของในกระเป๋าอย่างน้อย 1
        if (inventory.CountItem(itemId) <= 0) return false;

        // หักจาก inventory 1 ชิ้น
        inventory.RemoveItem(itemId, 1);

        switch (kind)
        {
            case EquipSlotKind.Weapon:
                SwapIntoSlot(ref weaponId, itemId);
                break;
            case EquipSlotKind.Head:
                SwapIntoSlot(ref headId, itemId);
                break;
            case EquipSlotKind.Body:
                SwapIntoSlot(ref bodyId, itemId);
                break;
            case EquipSlotKind.Boots:
                SwapIntoSlot(ref bootsId, itemId);
                break;
            case EquipSlotKind.Accessory:
                // ห้ามซ้ำ (ถ้าปิด)
                if (!allowDuplicateAccessories)
                {
                    foreach (var a in accessories)
                    {
                        if (!string.IsNullOrEmpty(a) &&
                            a.Equals(itemId, System.StringComparison.OrdinalIgnoreCase))
                        {
                            // คืนของกลับ (ยกเลิก)
                            inventory.AddItem(itemId, 1);
                            OnEquipmentChanged?.Invoke();
                            return false;
                        }
                    }
                }

                // ใส่ลงช่อง accessory อันแรกที่ว่าง; ถ้าเต็ม สลับช่อง 0
                int idx = accessories.FindIndex(s => string.IsNullOrEmpty(s));
                if (idx < 0) idx = 0;
                var prev = accessories[idx];
                accessories[idx] = itemId;
                if (!string.IsNullOrEmpty(prev)) inventory.AddItem(prev, 1);
                break;
        }

        OnEquipmentChanged?.Invoke();
        return true;
    }

    /// Unequip by clicking the slot; returns to inventory.
    public bool Unequip(EquipSlotKind kind, int accessoryIndex = 0)
    {
        switch (kind)
        {
            case EquipSlotKind.Weapon: return PopSlot(ref weaponId);
            case EquipSlotKind.Head: return PopSlot(ref headId);
            case EquipSlotKind.Body: return PopSlot(ref bodyId);
            case EquipSlotKind.Boots: return PopSlot(ref bootsId);
            case EquipSlotKind.Accessory:
                if (accessoryIndex < 0 || accessoryIndex >= accessories.Count) return false;
                var id = accessories[accessoryIndex];
                if (string.IsNullOrEmpty(id)) return false;
                accessories[accessoryIndex] = null;
                inventory.AddItem(id, 1);
                OnEquipmentChanged?.Invoke();
                return true;
        }
        return false;
    }

    void SwapIntoSlot(ref string slotField, string newId)
    {
        var prev = slotField;
        slotField = newId;
        if (!string.IsNullOrEmpty(prev)) inventory.AddItem(prev, 1);
    }

    bool PopSlot(ref string slotField)
    {
        if (string.IsNullOrEmpty(slotField)) return false;
        inventory.AddItem(slotField, 1);
        slotField = null;
        OnEquipmentChanged?.Invoke();
        return true;
    }
}
