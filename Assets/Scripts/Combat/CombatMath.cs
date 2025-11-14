// Assets/Scripts/Combat/CombatMath.cs
using UnityEngine;

public static class CombatMath
{
    /// <summary>สุ่มดาเมจจาก Max โดย min = Max-3 (ไม่น้อยกว่า 1)</summary>
    public static int RollDamage(int max, int minus = 3)
    {
        max = Mathf.Max(1, max);
        int min = Mathf.Max(1, max - Mathf.Abs(minus));
        return Random.Range(min, max + 1); // inclusive max
    }
}
