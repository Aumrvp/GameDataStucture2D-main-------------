using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler, IPointerClickHandler
{
    [Header("Main")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI qtyText;
    public TextMeshProUGUI extraText;

    [Header("Action Badge (small button)")]
    public Button actionButton;           // ปุ่มมุมซ้ายบน (EQUIP/UNEQUIP)
    public TextMeshProUGUI actionLabel;
    public Image actionBackground;

    [Header("Hover Behavior")]
    public bool showActionOnHoverOnly = true;
    [Range(0f, 0.4f)] public float hoverShowDelay = 0f;

    // ===== Callbacks =====
    public Action OnPrimaryClick;        // single click
    public Action OnRightClick;          // drop/split

    // (เดิม) ใช้สร้าง tooltip แบบ manual -> คงไว้แต่ "ไม่เรียกใช้" แล้ว
    public Func<(Sprite icon, string title, string desc)> OnGetTooltip;

    // (ใหม่) แหล่งข้อมูลจริงของไอเท็ม
    public Func<ItemDefinition> OnGetItemDef;  // ให้คืน ItemDefinition ของช่องนี้
    public Func<string> OnGetItemId;    // หรือคืน itemId ของช่องนี้

    bool pointerInside;
    float hoverTimer;
    bool hasAction;
    Action actionCallback;

    void Awake()
    {
        if (actionButton) actionButton.gameObject.SetActive(!showActionOnHoverOnly);
    }

    void Update()
    {
        if (showActionOnHoverOnly && hasAction && actionButton && pointerInside)
        {
            hoverTimer += Time.unscaledDeltaTime;
            if (!actionButton.gameObject.activeSelf && hoverTimer >= hoverShowDelay)
                actionButton.gameObject.SetActive(true);
        }
        // ไม่ลาก tooltip ตามเมาส์
    }

    void OnDisable()
    {
        if (pointerInside)
        {
            pointerInside = false;
            ItemTooltipUI.Instance?.Hide(); // กัน tooltip ค้าง
        }
    }

    // ===== API =====
    public void Set(Sprite icon, string displayName, int quantity)
    {
        if (iconImage) iconImage.sprite = icon;
        if (nameText) nameText.text = displayName ?? "";
        if (qtyText) qtyText.text = quantity > 1 ? $"x{quantity}" : "";
    }

    public void SetExtra(string extra)
    {
        if (!extraText) return;
        extraText.text = extra ?? "";
        extraText.gameObject.SetActive(!string.IsNullOrEmpty(extra));
    }

    public void ClearAction()
    {
        hasAction = false; actionCallback = null;
        if (!actionButton) return;
        actionButton.onClick.RemoveAllListeners();
        actionButton.gameObject.SetActive(false);
    }

    public void SetAction(string label, Color bg, Action onClick)
    {
        hasAction = true; actionCallback = onClick;
        if (!actionButton) return;

        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => actionCallback?.Invoke());
        if (actionLabel) actionLabel.text = label;
        if (actionBackground) actionBackground.color = bg;

        actionButton.gameObject.SetActive(!showActionOnHoverOnly);
        hoverTimer = 0f;
    }

    // ===== Hover / Focus =====
    public void OnPointerEnter(PointerEventData e)
    {
        pointerInside = true; hoverTimer = 0f;
        if (showActionOnHoverOnly && hasAction && actionButton && hoverShowDelay <= 0f)
            actionButton.gameObject.SetActive(true);

        // ✅ เรียก tooltip จาก "ข้อมูลจริง" ก่อนเสมอ
        if (OnGetItemDef != null)
        {
            var def = OnGetItemDef.Invoke();
            if (def) ItemTooltipUI.Instance?.ShowForItem(def);
            else ItemTooltipUI.Instance?.Hide();
            return;
        }
        if (OnGetItemId != null)
        {
            var id = OnGetItemId.Invoke();
            if (!string.IsNullOrEmpty(id)) ItemTooltipUI.Instance?.ShowForItemId(id);
            else ItemTooltipUI.Instance?.Hide();
            return;
        }

        // (Fallback) ถ้ายังไม่ได้เซ็ต delegate แบบใหม่ไว้ ก็ไม่ต้องแสดง tooltip
        // ถ้าอยากใช้แบบเก่า ให้เพิ่ม wrapper Show/Hide ใน ItemTooltipUI เอง
    }

    public void OnPointerExit(PointerEventData e)
    {
        pointerInside = false; hoverTimer = 0f;
        if (showActionOnHoverOnly && actionButton) actionButton.gameObject.SetActive(false);
        ItemTooltipUI.Instance?.Hide();
    }

    public void OnSelect(BaseEventData e)
    {
        if (showActionOnHoverOnly && hasAction && actionButton)
            actionButton.gameObject.SetActive(true);
    }

    public void OnDeselect(BaseEventData e)
    {
        if (showActionOnHoverOnly && actionButton && !pointerInside)
            actionButton.gameObject.SetActive(false);
    }

    // ===== Clicks =====
    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left)
            OnPrimaryClick?.Invoke();
        else if (e.button == PointerEventData.InputButton.Right)
            OnRightClick?.Invoke();
    }
}
