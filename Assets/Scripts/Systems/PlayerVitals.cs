// Assets/Scripts/Systems/PlayerVitals.cs
using UnityEngine;

public class PlayerVitals : MonoBehaviour
{
    public PlayerStatsAggregator stats;

    [Header("Current Values")]
    public int currentHP;
    public int currentMana;

    public System.Action OnVitalsChanged;

    void OnEnable()
    {
        if (stats) stats.OnStatsChanged += SyncMaxFromStats;
        if (stats) SyncMaxFromStats();
    }
    void OnDisable()
    {
        if (stats) stats.OnStatsChanged -= SyncMaxFromStats;
    }

    void SyncMaxFromStats()
    {
        // ถ้ายังไม่เซ็ตค่าเริ่ม ให้ฟูลที่ Max
        if (currentHP == 0) currentHP = stats.TotalMaxHP;
        if (currentMana == 0) currentMana = stats.TotalMaxMana;

        // บีบให้ไม่เกิน Max/ไม่ติดลบ
        currentHP = Mathf.Clamp(currentHP, 0, stats.TotalMaxHP);
        currentMana = Mathf.Clamp(currentMana, 0, stats.TotalMaxMana);

        OnVitalsChanged?.Invoke();
    }

    public void AddHP(int amt)
    {
        if (!stats) return;
        currentHP = Mathf.Clamp(currentHP + amt, 0, stats.TotalMaxHP);
        OnVitalsChanged?.Invoke();
    }

    public void AddMana(int amt)
    {
        if (!stats) return;
        currentMana = Mathf.Clamp(currentMana + amt, 0, stats.TotalMaxMana);
        OnVitalsChanged?.Invoke();
    }
}
