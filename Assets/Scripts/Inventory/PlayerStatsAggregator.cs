// Assets/Scripts/Systems/PlayerStatsAggregator.cs
using UnityEngine;

public class PlayerStatsAggregator : MonoBehaviour
{
    [Header("Refs")]
    public EquipmentManager equip;
    public InventoryLide inventory;

    [Header("Base Stats (no gear)")]
    public int baseATK = 5;
    public int baseDEF = 0;
    public float baseSPEED = 3f;
    public int baseMaxHP = 100;
    public int baseMaxMana = 50;

    [Header("Totals (read-only)")]
    public int TotalATK { get; private set; }
    public int TotalDEF { get; private set; }
    public float TotalSPEED { get; private set; }
    public int TotalMaxHP { get; private set; }
    public int TotalMaxMana { get; private set; }

    public System.Action OnStatsChanged;

    void OnEnable()
    {
        if (equip) equip.OnEquipmentChanged += Recalc;
        Recalc();
    }
    void OnDisable()
    {
        if (equip) equip.OnEquipmentChanged -= Recalc;
    }

    public void Recalc()
    {
        int atk = baseATK, def = baseDEF, hp = baseMaxHP, mp = baseMaxMana;
        float spd = baseSPEED;

        Sum(equip?.WeaponId, ref atk, ref def, ref spd, ref hp, ref mp);
        Sum(equip?.HeadId, ref atk, ref def, ref spd, ref hp, ref mp);
        Sum(equip?.BodyId, ref atk, ref def, ref spd, ref hp, ref mp);
        Sum(equip?.BootsId, ref atk, ref def, ref spd, ref hp, ref mp);
        if (equip != null)
        {
            foreach (var id in equip.Accessories)
                Sum(id, ref atk, ref def, ref spd, ref hp, ref mp);
        }

        TotalATK = atk;
        TotalDEF = def;
        TotalSPEED = spd;
        TotalMaxHP = hp;
        TotalMaxMana = mp;

        OnStatsChanged?.Invoke();
    }

    void Sum(string itemId, ref int atk, ref int def, ref float spd, ref int hp, ref int mp)
    {
        if (string.IsNullOrEmpty(itemId) || inventory == null) return;

        // ของเดิมคุณมี DamageModule/DefenseModule/HealModule อยู่แล้ว
        if (inventory.TryGetModule<DamageModule>(itemId, out var dm)) atk += dm.damage;
        if (inventory.TryGetModule<DefenseModule>(itemId, out var df)) def += df.defense;
        if (inventory.TryGetModule<HealModule>(itemId, out var hl)) hp += hl.healAmount; // ถ้าใช้เป็น MaxHP+ ให้เก็บใน MaxHPModule แทน

        // โมดูลใหม่ (ใส่ถ้ามี)
        if (inventory.TryGetModule<SpeedModule>(itemId, out var sm)) spd += sm.moveSpeedAdd;
        if (inventory.TryGetModule<MaxHPModule>(itemId, out var mhp)) hp += mhp.maxHPAdd;
        if (inventory.TryGetModule<MaxManaModule>(itemId, out var mmp)) mp += mmp.maxManaAdd;
    }
}

/* ตัวอย่างโครงโมดูลใหม่ (ถ้ายังไม่มี ให้สร้างไฟล์ตามนี้ได้)
[System.Serializable] public class SpeedModule   { public float moveSpeedAdd = 0f; }
[System.Serializable] public class MaxHPModule  { public int   maxHPAdd     = 0;  }
[System.Serializable] public class MaxManaModule{ public int   maxManaAdd   = 0;  }
*/
