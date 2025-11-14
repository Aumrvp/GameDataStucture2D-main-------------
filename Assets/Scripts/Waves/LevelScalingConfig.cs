// Assets/Scripts/Waves/LevelScalingConfig.cs
using UnityEngine;

[CreateAssetMenu(fileName = "LevelScaling", menuName = "Game/Waves/Level Scaling")]
public class LevelScalingConfig : ScriptableObject
{
    [Header("Increase difficulty every N levels")]
    public int stepLevels = 5;            // เพิ่มความยากทุก ๆ กี่เลเวล (เช่น 5 หรือ 10)

    [Header("Per step multipliers (applied cumulatively)")]
    [Tooltip("ตัวคูณ MaxHP ต่อหนึ่งขั้น (เช่น 1.15 = เพิ่ม 15% ทุกสเต็ป)")]
    public float hpMultiplierPerStep = 1.15f;
    [Tooltip("ตัวคูณ ATK ต่อหนึ่งขั้น")]
    public float atkMultiplierPerStep = 1.10f;
    [Tooltip("ตัวคูณจำนวนศัตรูต่อหนึ่งขั้น")]
    public float countMultiplierPerStep = 1.10f;
    [Tooltip("ตัวคูณความเร็วเคลื่อนที่ต่อหนึ่งขั้น (optional)")]
    public float speedMultiplierPerStep = 1.05f;

    public int StepsForLevel(int playerLevel)
    {
        if (stepLevels <= 0) return 0;
        return Mathf.Max(0, playerLevel / stepLevels);
    }
}
