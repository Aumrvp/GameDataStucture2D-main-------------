using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryWindowToggle : MonoBehaviour
{
    [Header("Input (New Input System)")]
    public InputActionReference toggleAction; // Tab
    public InputActionReference closeAction;  // Escape

    [Header("Target Panel")]
    public GameObject panelRoot;

    [Header("Options")]
    public bool startHidden = true;
    public bool pauseWhenOpen = false;

    float prevTimeScale = 1f;

    void Awake()
    {
        if (!panelRoot) panelRoot = gameObject;
        SetVisible(!startHidden);
    }

    void OnEnable()
    {
        if (toggleAction) { toggleAction.action.Enable(); toggleAction.action.performed += OnToggle; }
        if (closeAction) { closeAction.action.Enable(); closeAction.action.performed += OnClose; }
    }

    void OnDisable()
    {
        if (toggleAction) { toggleAction.action.performed -= OnToggle; toggleAction.action.Disable(); }
        if (closeAction) { closeAction.action.performed -= OnClose; closeAction.action.Disable(); }
    }

    void OnToggle(InputAction.CallbackContext _) => SetVisible(!panelRoot.activeSelf);
    void OnClose(InputAction.CallbackContext _)
    {
        if (panelRoot && panelRoot.activeSelf) SetVisible(false);
    }

    public void SetVisible(bool visible)
    {
        if (!panelRoot) return;

        panelRoot.SetActive(visible);
        if (!visible) ItemTooltipUI.Instance?.Hide(); // ซ่อน tooltip เมื่อปิด

        if (pauseWhenOpen)
        {
            if (visible) { prevTimeScale = Time.timeScale; Time.timeScale = 0f; }
            else { Time.timeScale = prevTimeScale; }
        }
    }

    // เผื่อเรียกจากปุ่ม UI
    public void Open() => SetVisible(true);
    public void Close() => SetVisible(false);
    public void Toggle() => SetVisible(!panelRoot.activeSelf);
}
