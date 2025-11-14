// โมดูลอาวุธทั้งหมดเปลี่ยนให้ "สืบทอด" จาก ItemModule
// เพื่อให้เข้ากับ TryGetModule<T>(...) ที่คาดหวัง where T : ItemModule

// หมายเหตุ:
// - ถ้า ItemModule ของคุณอยู่ใน namespace อื่น ให้ใส่ using ให้ตรง หรือเปลี่ยนชื่อพิมพ์เต็ม (Namespace.ItemModule)
// - ถ้า ItemModule เป็น abstract และบังคับให้ override เมธอด/พร็อพฯ บางตัว
//   เพิ่ม stub ที่จำเป็นลงไปได้ (เช่น public override string ModuleKey => "WeaponFireRate";)

[System.Serializable]
public class WeaponFireRateModule : ItemModule
{
    public float fireRateAdd = 0f;  // ลดเวลาช่องไฟต่อกระสุนนัด (วินาที)
    public float fireRateMul = 1f;  // คูณความถี่การยิง (>1 = ยิงถี่ขึ้น)
}

[System.Serializable]
public class WeaponReloadModule : ItemModule
{
    public float reloadAdd = 0f;    // ลดเวลารีโหลด (วินาที)
    public float reloadMul = 1f;    // คูณเวลารีโหลด (<1 = เร็วขึ้น)
}

[System.Serializable]
public class WeaponAmmoModule : ItemModule
{
    public int magazineAdd = 0;  // เพิ่มจำนวนกระสุนต่อแม็ก (บวกตรง)
    public float magazineMul = 1f; // คูณความจุแม็ก (>1 = มากขึ้น)
}

[System.Serializable]
public class WeaponDamageBonusModule : ItemModule
{
    public int maxDamageAdd = 0;    // บวก MaxDamage ของปืน
}

[System.Serializable]
public class WeaponWeightModule : ItemModule
{
    public float weightAdd = 0f;
    public float weightMul = 1f;
}

[System.Serializable]
public class WeaponLengthModule : ItemModule
{
    public float lengthAdd = 0f;
    public float lengthMul = 1f;
}
