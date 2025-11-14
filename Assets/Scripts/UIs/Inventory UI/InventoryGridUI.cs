using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#if TMP_PRESENT
using TMPro;
#endif

public class InventoryGridUI : MonoBehaviour
{
    [Header("Refs")]
    public InventoryLide inventory;
    public EquipmentManager equip;

    [Header("ScrollRect + Grid")]
    public ScrollRect scrollRect;
    public Transform gridParent;
    public ItemSlotUI slotPrefab;

    [Header("Display Options")]
    public bool showOnlyEquippables = true;
    public bool enableEquipButton = true;

    [Header("Filter (optional)")]
    public bool enableFilter = true;
    public Dropdown filterDropdown;
#if TMP_PRESENT
    public TMP_Dropdown filterTMPDropdown;
#endif

    Vector2 savedScroll = new(0, 1);

    void OnEnable()
    {
        if (inventory) inventory.OnInventoryChanged += Refresh;
        if (equip) equip.OnEquipmentChanged += Refresh;
        HookFilter(true);
        Refresh();
    }

    void OnDisable()
    {
        if (inventory) inventory.OnInventoryChanged -= Refresh;
        if (equip) equip.OnEquipmentChanged -= Refresh;
        HookFilter(false);
    }

    void HookFilter(bool on)
    {
        if (!enableFilter) return;
        if (filterDropdown)
        {
            if (on) filterDropdown.onValueChanged.AddListener(_ => Refresh());
            else filterDropdown.onValueChanged.RemoveAllListeners();
        }
#if TMP_PRESENT
        if (filterTMPDropdown)
        {
            if (on) filterTMPDropdown.onValueChanged.AddListener(_ => Refresh());
            else    filterTMPDropdown.onValueChanged.RemoveAllListeners();
        }
#endif
    }

    [ContextMenu("Refresh")]
    public void Refresh()
    {
        if (!inventory || !gridParent || !slotPrefab) return;

        if (scrollRect)
            savedScroll = new Vector2(scrollRect.horizontalNormalizedPosition, scrollRect.verticalNormalizedPosition);

        foreach (Transform c in gridParent) Destroy(c.gameObject);

        EquipSlotKind? filter = enableFilter ? GetFilter() : (EquipSlotKind?)null;

        foreach (var it in inventory.Items)
        {
            EquipModule equipMod = null;
            bool hasEquip = inventory.TryGetModule<EquipModule>(it.itemId, out equipMod);

            if (showOnlyEquippables && !hasEquip) continue;
            if (filter.HasValue && (!hasEquip || equipMod.slotKind != filter.Value)) continue;

            var slot = Instantiate(slotPrefab, gridParent);
            var icon = inventory.GetIcon(it.itemId);
            var nameStr = inventory.GetDisplayName(it.itemId) ?? it.itemId;
            slot.Set(icon, nameStr, it.quantity);

            if (inventory.TryGetModule<DamageModule>(it.itemId, out var dmg))
                slot.SetExtra($"DMG {dmg.damage}");
            else if (inventory.TryGetModule<DefenseModule>(it.itemId, out var def))
                slot.SetExtra($"DEF {def.defense}");
            else if (inventory.TryGetModule<HealModule>(it.itemId, out var heal))
                slot.SetExtra($"+HP {heal.healAmount}");
            else if (hasEquip)
                slot.SetExtra(equipMod.slotKind.ToString());
            else
                slot.SetExtra("");

            string capturedId = it.itemId;

            // ปุ่ม EQUIP (ปุ่มจะขึ้นตอน hover ตาม ItemSlotUI)
            if (enableEquipButton && hasEquip && equip)
            {
                var green = new Color(0.63f, 0.86f, 0.50f, 1f);
                slot.SetAction("EQUIP", green, () =>
                {
                    if (equip.Equip(capturedId)) Refresh();
                });
            }

            // ===== Tooltip binding (วิธี B) =====
            // ส่ง "ของจริง" ให้ ItemSlotUI เรียก ItemTooltipUI.ShowForItem/ShowForItemId
            slot.OnGetItemId = () => capturedId;
            slot.OnGetItemDef = () => inventory.database ? inventory.database.GetById(capturedId) : null;

            // (เอาแบบเก่าออก: ไม่ต้องใช้ OnGetTooltip อีกแล้ว)
            // slot.OnGetTooltip = ...  // removed
        }

        if (scrollRect)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gridParent);
            scrollRect.horizontalNormalizedPosition = savedScroll.x;
            scrollRect.verticalNormalizedPosition = savedScroll.y;
        }
    }

    EquipSlotKind? GetFilter()
    {
        int val = -1;
#if TMP_PRESENT
        if (filterTMPDropdown) val = filterTMPDropdown.value;
        else
#endif
        if (filterDropdown) val = filterDropdown.value;
        else return null;

        return val switch
        {
            1 => EquipSlotKind.Weapon,
            2 => EquipSlotKind.Head,
            3 => EquipSlotKind.Body,
            4 => EquipSlotKind.Boots,
            5 => EquipSlotKind.Accessory,
            _ => (EquipSlotKind?)null, // All
        };
    }
}
