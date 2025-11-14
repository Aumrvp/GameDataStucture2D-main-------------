// Assets/Scripts/UIs/StatsHUD.cs
using TMPro;
using UnityEngine;

public class StatsHUD : MonoBehaviour
{
    [Header("Refs")]
    public PlayerController2D player;   // ← ลาก PlayerController2D

    [Header("TMP Text fields")]
    public TMP_Text atkText;
    public TMP_Text defText;
    public TMP_Text spdText;
    public TMP_Text hpText;
    public TMP_Text manaText;

    void OnEnable()
    {
        if (player)
        {
            player.OnStatsChanged += Refresh;
            player.OnVitalsChanged += RefreshVitalsOnly;
        }
        Refresh();
    }
    void OnDisable()
    {
        if (player)
        {
            player.OnStatsChanged -= Refresh;
            player.OnVitalsChanged -= RefreshVitalsOnly;
        }
    }

    void LateUpdate()
    {
        // เผื่อมีการฟื้นฟูแบบต่อเนื่อง
        if (player) RefreshVitalsOnly();
    }

    public void Refresh()
    {
        if (!player) return;

        if (atkText) atkText.text = $"ATK  {player.TotalATK}";
        if (defText) defText.text = $"DEF  {player.TotalDEF}";
        if (spdText) spdText.text = $"SPEED  {player.TotalSPEED:0.##}";

        RefreshVitalsOnly();
    }

    void RefreshVitalsOnly()
    {
        if (!player) return;
        if (hpText) hpText.text = $"HP  {player.CurrentHP} / {player.TotalMaxHP}";
        if (manaText) manaText.text = $"MP  {player.CurrentMana} / {player.TotalMaxMana}";
    }
}
