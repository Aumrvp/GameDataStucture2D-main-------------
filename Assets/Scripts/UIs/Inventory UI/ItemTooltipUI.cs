// Assets/Scripts/UIs/Inventory UI/ItemTooltipUI.cs
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemTooltipUI : MonoBehaviour
{
    // ====== Singleton (คืนให้เพื่อเข้ากับโค้ดเดิม) ======
    public static ItemTooltipUI Instance { get; private set; }

    [Header("Refs")]
    [Tooltip("ถ้าไม่ตั้ง จะพยายามหาอัตโนมัติจาก InventoryLide หรือทั้งซีน")]
    public ItemDatabase database;
    [Tooltip("ถ้าไม่ตั้ง ก็ไม่เป็นไร ใช้แค่ช่วยหา database")]
    public InventoryLide inventory;

    [Header("UI")]
    public GameObject root;        // กล่อง Tooltip ทั้งก้อน
    public Image iconImage;
    public TMP_Text nameText;
    public TMP_Text descText;

    void Awake()
    {
        // set Singleton
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        AutoWire();
        Hide();
    }

    void OnEnable() => AutoWire();

    void AutoWire()
    {
        if (!inventory)
        {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
            inventory = Object.FindFirstObjectByType<InventoryLide>(FindObjectsInactive.Include);
            if (!inventory) inventory = Object.FindAnyObjectByType<InventoryLide>(FindObjectsInactive.Include);
#else
            inventory = Object.FindObjectOfType<InventoryLide>(true);
#endif
        }
        if (!database)
        {
            if (inventory && inventory.database) database = inventory.database;
            if (!database)
            {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
                database = Object.FindFirstObjectByType<ItemDatabase>(FindObjectsInactive.Include);
                if (!database) database = Object.FindAnyObjectByType<ItemDatabase>(FindObjectsInactive.Include);
#else
                database = Object.FindObjectOfType<ItemDatabase>(true);
#endif
            }
        }
    }

    // ====== API ที่สคริปต์อื่นเรียกผ่าน .Instance ======
    public void ShowForItemId(string itemId)
    {
        AutoWire();
        if (!root) return;

        if (string.IsNullOrEmpty(itemId) || database == null)
        {
            Hide();
            return;
        }

        var def = database.GetById(itemId);
        if (!def)
        {
            Hide();
            return;
        }

        if (nameText) nameText.text = string.IsNullOrEmpty(def.DisplayName) ? def.ItemId : def.DisplayName;
        if (iconImage) iconImage.sprite = def.Icon;
        if (descText) descText.text = BuildAllModulesDesc(def);

        if (!root.activeSelf) root.SetActive(true);
    }

    public void ShowForItem(ItemDefinition def)
    {
        AutoWire();
        if (!def) { Hide(); return; }

        if (nameText) nameText.text = string.IsNullOrEmpty(def.DisplayName) ? def.ItemId : def.DisplayName;
        if (iconImage) iconImage.sprite = def.Icon;
        if (descText) descText.text = BuildAllModulesDesc(def);

        if (root && !root.activeSelf) root.SetActive(true);
    }
    // === Wrappers for existing callers (ItemSlotUI, InventoryWindowToggle) ===
    //public void Show(Sprite icon, string title, string desc)
    //{
    //    AutoWire();
    //    if (nameText) nameText.text = title ?? "";
    //    if (descText) descText.text = desc ?? "";
    //    if (iconImage) iconImage.sprite = icon;
    //    if (root && !root.activeSelf) root.SetActive(true);
    //}

    public void Hide()
    {
        if (root) root.SetActive(false);
    }

    // ====== Build description จาก "ทุกโมดูล" ======
    string BuildAllModulesDesc(ItemDefinition def)
    {
        var sb = new StringBuilder(256);

        // ถ้ามีโมดูลปืน แสดงสรุปบล็อก Weapon ด้านบน
        if (def.TryGetModule<WeaponModule>(out var w))
        {
            int minDmg = Mathf.Max(0, w.maxDamage - 3);
            sb.AppendLine("<b><color=#FFD36E>Weapon</color></b>");
            sb.AppendLine($"• <b>Type</b>:   <b>Ammo</b>: {w.ammoType}  <b>Fire</b>: {w.fireMode}");
            sb.AppendLine($"• DMG: {minDmg}-{w.maxDamage}  Mag: {w.magazineSize}  RoF: {w.fireRatePerSec:0.##}/s  Reload: {w.reloadSeconds:0.##}s");
            if (w.pierceCount > 0 || w.bulletSpeed > 0)
                sb.AppendLine($"• Pierce: {w.pierceCount}  Bullet Speed: {w.bulletSpeed:0.#}");
            sb.AppendLine();
        }

        // ไล่ทุกโมดูลจากฟิลด์ private 'modules'
        bool wroteHeader = false;
        foreach (var mod in EnumerateModules(def))
        {
            if (!wroteHeader) { sb.AppendLine("<b><color=#9CD8FF>Status</color></b>"); wroteHeader = true; }
            sb.Append("• ").AppendLine(DescribeModule(mod));
        }

        if (!wroteHeader) sb.AppendLine("<i>No modules</i>");
        return sb.ToString();
    }

    IEnumerable<ItemModule> EnumerateModules(ItemDefinition def)
    {
        if (!def) yield break;

        var fi = typeof(ItemDefinition).GetField("modules",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (fi != null && fi.GetValue(def) is IList<ItemModule> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var m = list[i];
                if (m != null) yield return m;
            }
            yield break;
        }

        // fallback (กันไว้ถ้าฟิลด์เปลี่ยน)
        if (def.TryGetModule<EquipModule>(out var eq)) yield return eq;
        if (def.TryGetModule<WeaponModule>(out var w)) yield return w;
        if (def.TryGetModule<DamageModule>(out var dm)) yield return dm;
        if (def.TryGetModule<DefenseModule>(out var df)) yield return df;
        if (def.TryGetModule<SpeedModule>(out var sp)) yield return sp;
        if (def.TryGetModule<MaxHPModule>(out var mhp)) yield return mhp;
        if (def.TryGetModule<MaxManaModule>(out var mmp)) yield return mmp;
        if (def.TryGetModule<HealModule>(out var heal)) yield return heal;
    }

    string DescribeModule(ItemModule m)
    {
        switch (m)
        {
            case EquipModule eq: return $"<b>Slot</b>: {eq.slotKind}";
            case WeaponModule w:
                return $"Weapon (DMG {w.maxDamage}, Mag {w.magazineSize}, Reload {w.reloadSeconds:0.##}s, Rate {w.fireRatePerSec:0.##}/s, Ammo {w.ammoType})";
            case DamageModule dmg: return $"ATK +{dmg.damage}";
            case DefenseModule def: return $"DEF +{def.defense}";
            case SpeedModule sp: return $"SPEED +{sp.moveSpeedAdd}";
            case MaxHPModule mhp: return $"Max HP +{mhp.maxHPAdd}";
            case MaxManaModule mmp: return $"Max Mana +{mmp.maxManaAdd}";
            case HealModule heal: return $"Heal {heal.healAmount}";
            default: return m.GetType().Name;
        }
    }
}
