using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Reflection;

public class VitalsUI : MonoBehaviour
{
    [Header("UI Links")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Slider mpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text mpText;

    [Header("Options")]
    public bool updateEveryFrame = true;
    public bool colorByPercent = true;
    [Range(0f, 1f)] public float lowThreshold = 0.25f;

    // ---- Runtime ----
    private Component player; // PlayerController2D
    private MemberAccessor hpCur, hpMax, mpCur, mpMax;

    void Reset() { TryAutoWire(); }

    void Awake()
    {
        TryAutoWire();
        CacheAccessors();
        UpdateUI();
    }

    void Update()
    {
        if (updateEveryFrame) UpdateUI();
    }

    void UpdateUI()
    {
        if (!player)
        {
            TryAutoWire();
            CacheAccessors();
        }

        float chp = GetValue(hpCur);
        float mhp = Mathf.Max(1f, GetValue(hpMax));
        float cmp = GetValue(mpCur);
        float mmp = Mathf.Max(1f, GetValue(mpMax));

        if (hpSlider) { hpSlider.maxValue = mhp; hpSlider.value = Mathf.Clamp(chp, 0f, mhp); }
        if (mpSlider) { mpSlider.maxValue = mmp; mpSlider.value = Mathf.Clamp(cmp, 0f, mmp); }

        if (hpText) hpText.text = $"{Mathf.RoundToInt(chp)} / {Mathf.RoundToInt(mhp)}";
        if (mpText) mpText.text = $"{Mathf.RoundToInt(cmp)} / {Mathf.RoundToInt(mmp)}";

        if (colorByPercent && hpText)
        {
            float p = mhp > 0f ? chp / mhp : 0f;
            hpText.color = (p <= lowThreshold) ? Color.red : Color.white;
        }
    }

    // ---------------- Helpers ----------------
    void TryAutoWire()
    {
#if UNITY_2023_1_OR_NEWER || UNITY_2022_2_OR_NEWER
        if (!player)
        {
            player = FindFirstObjectByType(typeof(PlayerController2D), FindObjectsInactive.Exclude) as Component
                  ?? FindAnyObjectByType(typeof(PlayerController2D), FindObjectsInactive.Include) as Component;
        }
#else
        if (!player) player = FindObjectOfType<PlayerController2D>();
#endif

        // *อย่าลืม* ลาก mpSlider/mpText ด้วยนะ ถ้ามี 2 สไลเดอร์ในลูก ๆ
        if (!hpSlider) hpSlider = GetComponentInChildren<Slider>(true);
        if (!hpText) hpText = GetComponentInChildren<TMP_Text>(true);
    }

    void CacheAccessors()
    {
        if (!player) return;
        var t = player.GetType();

        // รองรับชื่อที่คุณใช้จริง (CurrentHP / TotalMaxHP / CurrentMana / TotalMaxMana)
        hpCur = FindAccessor(t, player, "CurrentHP", "HP", "hp", "currentHP");
        hpMax = FindAccessor(t, player, "TotalMaxHP", "MaxHP", "HPMax", "maxHP", "hpMax");

        mpCur = FindAccessor(t, player, "CurrentMana", "CurrentMP", "MP", "Mana", "mp", "currentMana");
        mpMax = FindAccessor(t, player, "TotalMaxMana", "MaxMP", "MaxMana", "MPMax", "maxMP", "maxMana", "manaMax");

        // debug เตือนถ้าหาไม่เจอ จะได้ไล่ชื่อได้ง่าย
        if (!hpCur.isValid) Debug.LogWarning("[VitalsUI] Cannot find current HP member on Player (e.g., CurrentHP).");
        if (!hpMax.isValid) Debug.LogWarning("[VitalsUI] Cannot find max HP member on Player (e.g., TotalMaxHP).");
        if (!mpCur.isValid) Debug.LogWarning("[VitalsUI] Cannot find current MP/Mana member on Player (e.g., CurrentMana).");
        if (!mpMax.isValid) Debug.LogWarning("[VitalsUI] Cannot find max MP/Mana member on Player (e.g., TotalMaxMana).");
    }

    float GetValue(MemberAccessor acc)
    {
        if (!acc.isValid) return 0f;
        object v = acc.Get();
        if (v == null) return 0f;
        try { return Convert.ToSingle(v); } catch { return 0f; }
    }

    MemberAccessor FindAccessor(Type t, object target, params string[] names)
    {
        foreach (var n in names)
        {
            var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (p != null && p.CanRead) return new MemberAccessor(target, p);

            var f = t.GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null) return new MemberAccessor(target, f);
        }
        return MemberAccessor.Invalid;
    }

    struct MemberAccessor
    {
        private readonly object target;
        private readonly PropertyInfo prop;
        private readonly FieldInfo field;

        public bool isValid => target != null && (prop != null || field != null);
        public static MemberAccessor Invalid => new MemberAccessor(null, (PropertyInfo)null);

        public MemberAccessor(object target, PropertyInfo p) { this.target = target; this.prop = p; this.field = null; }
        public MemberAccessor(object target, FieldInfo f) { this.target = target; this.prop = null; this.field = f; }

        public object Get()
        {
            if (prop != null) return prop.GetValue(target, null);
            if (field != null) return field.GetValue(target);
            return null;
        }
    }
}
