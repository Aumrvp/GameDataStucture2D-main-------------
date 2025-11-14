using UnityEngine;
using TMPro;

public class PlayerUpgradeMenu : MonoBehaviour
{
    [Header("Refs")]
    public PlayerXP xp;
    public PlayerController2D player;

    [Header("UI")]
    public GameObject root;      // Panel หลัก (UpgradeMenuPanel หรือ UpgradeWindow)
    public TMP_Text pointText;   // ข้อความ "POINTS: X"

    [Header("Upgrade Amounts")]
    public int atkPerUpgrade = 2;
    public int hpPerUpgrade = 10;
    public float speedPerUpgrade = 0.2f;

    [Header("Input")]
    public KeyCode openKey = KeyCode.U;   // ปุ่มเปิด/ปิดเมนู

    public bool IsOpen => root && root.activeSelf;

    float prevTimeScale = 1f;
    bool isPausedByMenu = false;

    void Awake()
    {
        if (!xp) xp = FindAnyObjectByType<PlayerXP>();
        if (!player) player = FindAnyObjectByType<PlayerController2D>();
        if (!root) root = gameObject;

        Close(); // ปิดเมนูก่อนเริ่มเกม
    }

    void OnEnable()
    {
        if (xp != null)
        {
            xp.OnUpgradePointsChanged += HandleUpgradePointsChanged;
            HandleUpgradePointsChanged(xp.upgradePoints);
        }
    }

    void OnDisable()
    {
        if (xp != null)
        {
            xp.OnUpgradePointsChanged -= HandleUpgradePointsChanged;
        }
    }

    void Update()
    {
        // ✅ กดปุ่มเมื่อไหร่ก็เปิด/ปิดเมนูได้ (ไม่สนว่ามีแต้มไหม)
        if (Input.GetKeyDown(openKey))
        {
            if (IsOpen) Close();
            else Open();
        }
    }

    void HandleUpgradePointsChanged(int pts)
    {
        UpdatePointText(pts);
        // ❌ ไม่ auto-close แล้ว ถึงแต้มหมดเมนูก็ยังเปิดดูได้
    }

    void UpdatePointText(int pts)
    {
        if (pointText)
        {
            pointText.text = $"POINTS: {pts}";
        }
    }

    public void Open()
    {
        if (!root) return;

        root.SetActive(true);

        // ✅ อัปเดตข้อความแต้ม (เปิดมาจะได้เห็นค่าปัจจุบัน)
        if (xp != null)
            UpdatePointText(xp.upgradePoints);

        // ✅ Pause เกม
        if (!isPausedByMenu)
        {
            prevTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            isPausedByMenu = true;
        }
    }

    public void Close()
    {
        if (root) root.SetActive(false);

        // ✅ Resume เกม
        if (isPausedByMenu)
        {
            Time.timeScale = prevTimeScale;
            isPausedByMenu = false;
        }
    }

    // ===== ปุ่มกดจาก UI =====

    public void OnClickUpgradeATK()
    {
        if (!xp || !player) return;
        if (!xp.TrySpendUpgradePoint()) return; // ไม่มีแต้มไม่อัป

        player.SetBaseStats(
            player.baseATK + atkPerUpgrade,
            player.baseDEF,
            player.baseSPEED,
            player.baseMaxHP,
            player.baseMaxMana,
            refillVitals: false
        );

        UpdatePointText(xp.upgradePoints);
    }

    public void OnClickUpgradeHP()
    {
        if (!xp || !player) return;
        if (!xp.TrySpendUpgradePoint()) return;

        player.SetBaseStats(
            player.baseATK,
            player.baseDEF,
            player.baseSPEED,
            player.baseMaxHP + hpPerUpgrade,
            player.baseMaxMana,
            refillVitals: true
        );

        UpdatePointText(xp.upgradePoints);
    }

    public void OnClickUpgradeSpeed()
    {
        if (!xp || !player) return;
        if (!xp.TrySpendUpgradePoint()) return;

        player.SetBaseStats(
            player.baseATK,
            player.baseDEF,
            player.baseSPEED + speedPerUpgrade,
            player.baseMaxHP,
            player.baseMaxMana,
            refillVitals: false
        );

        UpdatePointText(xp.upgradePoints);
    }

    public void OnClickClose()
    {
        Close();
    }
}
