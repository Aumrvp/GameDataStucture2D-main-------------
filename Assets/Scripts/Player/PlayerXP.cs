using UnityEngine;
using System;

[RequireComponent(typeof(PlayerLevelProvider))]
public class PlayerXP : MonoBehaviour
{
    [Header("XP State")]
    public int currentXP = 0;

    [Header("Level Curve")]
    [Min(1)] public int baseXPToNext = 100;   // EXP เลเวล 1 -> 2
    [Range(1f, 3f)] public float growth = 1.25f; // ตัวคูณความยากต่อเลเวล

    [Header("Upgrade Points")]
    public int upgradePoints = 0; // แต้มที่เอาไปกดอัปเกรดเอง

    public event Action<int,int> OnXPChanged;        // (currentXP, xpToNext)
    public event Action<int> OnLevelUp;             // level ใหม่
    public event Action<int> OnUpgradePointsChanged; // แต้มเหลือเท่าไหร่

    PlayerLevelProvider levelProvider;
    int xpToNext;

    void Awake()
    {
        levelProvider = GetComponent<PlayerLevelProvider>();
        RecalcThreshold();
        OnXPChanged?.Invoke(currentXP, xpToNext);
        OnUpgradePointsChanged?.Invoke(upgradePoints);
    }

    void RecalcThreshold()
    {
        int lv = Mathf.Max(1, levelProvider.currentLevel);
        xpToNext = Mathf.CeilToInt(baseXPToNext * Mathf.Pow(growth, lv - 1));
    }

    public void GainXP(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;

        while (currentXP >= xpToNext)
        {
            currentXP -= xpToNext;

            // เลเวลอัป
            levelProvider.SetLevel(levelProvider.currentLevel + 1);
            OnLevelUp?.Invoke(levelProvider.currentLevel);

            // ได้ 1 แต้มอัปเกรดต่อ 1 เลเวล
            upgradePoints++;
            OnUpgradePointsChanged?.Invoke(upgradePoints);

            RecalcThreshold();
        }

        OnXPChanged?.Invoke(currentXP, xpToNext);
    }

    public bool HasUpgradePoint() => upgradePoints > 0;

    public bool TrySpendUpgradePoint()
    {
        if (upgradePoints <= 0) return false;
        upgradePoints--;
        OnUpgradePointsChanged?.Invoke(upgradePoints);
        return true;
    }
}