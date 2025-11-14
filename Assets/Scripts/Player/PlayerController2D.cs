using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Input (New Input System)")]
    public InputActionReference moveAction;

    [Header("Refs")]
    public EquipmentManager equip;
    public InventoryLide inventory;

    [Header("Base Stats (no gear)")]
    public int baseATK = 5;
    public int baseDEF = 0;
    public float baseSPEED = 6f;
    public int baseMaxHP = 100;
    public int baseMaxMana = 50;

    [Header("Totals (read-only)")]
    public int TotalATK { get; private set; }
    public int TotalDEF { get; private set; }
    public float TotalSPEED { get; private set; }
    public int TotalMaxHP { get; private set; }
    public int TotalMaxMana { get; private set; }

    [Header("Current vitals")]
    public int CurrentHP { get; private set; }
    public int CurrentMana { get; private set; }

    [Header("Damage / Hurt")]
    public float hurtInvulnDuration = 0.35f;
    float hurtTimer = 0f;

    public System.Action OnStatsChanged;
    public System.Action OnVitalsChanged;
    public System.Action<int> OnDamaged;
    public System.Action OnDeath;

    [Header("Movement")]
    public bool applyInFixedUpdate = true;

    [Header("Auto Flip Facing (Left/Right)")]
    public bool autoFlip = true;
    public SpriteRenderer spriteToFlip;
    public Transform flipRoot;
    public bool defaultFacingRight = true;

    Rigidbody2D rb;
    Vector2 moveInput;
    Vector2 moveDir;
    bool wired;
    int scaleSignInitial = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (flipRoot)
            scaleSignInitial = Mathf.Sign(flipRoot.localScale.x) >= 0 ? 1 : -1;

        AutoWireRefs();
        RecalcTotals(true);
    }

    void OnEnable()
    {
        moveAction?.action.Enable();
        AutoWireRefs();
        if (equip) equip.OnEquipmentChanged += HandleEquipmentChanged;
    }

    void OnDisable()
    {
        moveAction?.action.Disable();
        if (equip) equip.OnEquipmentChanged -= HandleEquipmentChanged;
    }

    void AutoWireRefs()
    {
        if (wired) return;
        if (!equip) equip = FindOne<EquipmentManager>(true);
        if (!inventory) inventory = FindOne<InventoryLide>(true);
        wired = true;
    }

    static T FindOne<T>(bool includeInactive = false) where T : Object
    {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
        return includeInactive
            ? Object.FindFirstObjectByType<T>(FindObjectsInactive.Include)
            : Object.FindFirstObjectByType<T>(FindObjectsInactive.Exclude);
#else
        return Object.FindObjectOfType<T>(includeInactive);
#endif
    }

    void Update()
    {
        moveInput = moveAction ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        moveDir = moveInput.sqrMagnitude > 1f ? moveInput.normalized : moveInput;

        if (hurtTimer > 0f) hurtTimer -= Time.deltaTime;

        if (autoFlip)
        {
            float x = moveInput.x;
            if (x > 0.01f) SetFacing(true);
            else if (x < -0.01f) SetFacing(false);
        }

        if (!applyInFixedUpdate) ApplyVelocity();
    }

    void FixedUpdate()
    {
        if (applyInFixedUpdate) ApplyVelocity();
    }

    void ApplyVelocity() => rb.linearVelocity = moveDir * Mathf.Max(0f, TotalSPEED);

    void SetFacing(bool right)
    {
        if (spriteToFlip)
        {
            spriteToFlip.flipX = defaultFacingRight ? !right : right;
        }
        else if (flipRoot)
        {
            var s = flipRoot.localScale;
            int want = right ? 1 : -1;
            s.x = Mathf.Abs(s.x) * want * scaleSignInitial;
            flipRoot.localScale = s;
        }
    }

    void HandleEquipmentChanged() => RecalcTotals(false);

    public void RecalcTotals(bool initializeVitalsIfZero)
    {
        int atk = baseATK, def = baseDEF, maxHP = baseMaxHP, maxMP = baseMaxMana;
        float spd = baseSPEED;

        void Sum(string itemId)
        {
            if (string.IsNullOrEmpty(itemId) || inventory == null) return;
            if (inventory.TryGetModule<DamageModule>(itemId, out var dm)) atk += dm.damage;
            if (inventory.TryGetModule<DefenseModule>(itemId, out var df)) def += df.defense;
            if (inventory.TryGetModule<SpeedModule>(itemId, out var sm)) spd += sm.moveSpeedAdd;
            if (inventory.TryGetModule<MaxHPModule>(itemId, out var mhp)) maxHP += mhp.maxHPAdd;
            if (inventory.TryGetModule<MaxManaModule>(itemId, out var mmp)) maxMP += mmp.maxManaAdd;
            if (inventory.TryGetModule<HealModule>(itemId, out var hl)) maxHP += hl.healAmount;
        }

        if (equip)
        {
            Sum(equip.WeaponId);
            Sum(equip.HeadId);
            Sum(equip.BodyId);
            Sum(equip.BootsId);
            foreach (var id in equip.Accessories) Sum(id);
        }

        TotalATK = atk;
        TotalDEF = def;
        TotalSPEED = spd;
        TotalMaxHP = maxHP;
        TotalMaxMana = maxMP;

        if (initializeVitalsIfZero)
        {
            if (CurrentHP == 0) CurrentHP = TotalMaxHP;
            if (CurrentMana == 0) CurrentMana = TotalMaxMana;
        }
        CurrentHP = Mathf.Clamp(CurrentHP, 0, TotalMaxHP);
        CurrentMana = Mathf.Clamp(CurrentMana, 0, TotalMaxMana);

        OnStatsChanged?.Invoke();
        OnVitalsChanged?.Invoke();
    }

    public void AddHP(int amount)
    {
        int before = CurrentHP;
        CurrentHP = Mathf.Clamp(CurrentHP + amount, 0, TotalMaxHP);
        if (CurrentHP != before) OnVitalsChanged?.Invoke();
    }

    public void AddMana(int amount)
    {
        int before = CurrentMana;
        CurrentMana = Mathf.Clamp(CurrentMana + amount, 0, TotalMaxMana);
        if (CurrentMana != before) OnVitalsChanged?.Invoke();
    }

    public bool SpendMana(int cost)
    {
        if (CurrentMana < cost) return false;
        CurrentMana -= cost;
        OnVitalsChanged?.Invoke();
        return true;
    }

    /// <summary>รับดาเมจ (หัก DEF + i-frames) + แสดงเลขดาเมจ</summary>
    public void TakeDamage(int amount)
    {
        if (TotalMaxHP <= 0) return;
        if (hurtTimer > 0f) return;

        int final = Mathf.Max(0, amount - TotalDEF);
        if (final <= 0) return;

        CurrentHP = Mathf.Max(0, CurrentHP - final);
        hurtTimer = hurtInvulnDuration;

        DamageNumberSpawner.Pop(transform, final, enemyHitPlayer: true); // ✅ เด้งเลข
        OnDamaged?.Invoke(final);
        OnVitalsChanged?.Invoke();

        if (CurrentHP == 0) OnDeath?.Invoke();
    }

    public void SetBaseStats(int atk, int def, float spd, int maxHP, int maxMP, bool refillVitals = false)
    {
        baseATK = atk; baseDEF = def; baseSPEED = spd; baseMaxHP = maxHP; baseMaxMana = maxMP;
        RecalcTotals(false);
        if (refillVitals)
        {
            CurrentHP = TotalMaxHP;
            CurrentMana = TotalMaxMana;
            OnVitalsChanged?.Invoke();
        }
    }
}
