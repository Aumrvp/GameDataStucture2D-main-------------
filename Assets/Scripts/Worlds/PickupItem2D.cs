using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PickupItem2D : MonoBehaviour
{
    [Header("Item")]
    [Tooltip("itemId ต้องตรงกับใน ItemDatabase (ไม่สนตัวพิมพ์เล็ก/ใหญ่)")]
    public string itemId = "gold";
    [Min(1)] public int amount = 1;

    [Header("Optional")]
    [Tooltip("ปลายทาง Inventory (ถ้าเว้นว่างจะหาอัตโนมัติจากผู้ชน / ในซีน)")]
    public InventoryLide inventoryOverride;
    [Tooltip("กำหนดให้เก็บได้เฉพาะวัตถุที่มีแท็กนี้ (เว้นว่าง = ไม่บังคับ)")]
    public string requiredTag = "Player";

    [Header("FX")]
    public GameObject pickupVFX;
    public AudioClip pickupSFX;
    [Range(0f, 1f)] public float sfxVolume = 0.85f;
    public float destroyDelay = 0.02f;

    Collider2D col;
    bool collected;

    void Reset()
    {
        col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        // ถ้ามีการบังคับแท็ก ให้กรองก่อน
        if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag))
            return;

        // หา Inventory เป้าหมาย
        var inv = inventoryOverride
                  ?? other.GetComponentInParent<InventoryLide>()
#if UNITY_2023_1_OR_NEWER
                  ?? FindAnyObjectByType<InventoryLide>();
#else
                  ?? FindObjectOfType<InventoryLide>();
#endif

        if (!inv)
        {
            Debug.LogWarning($"[Pickup] No InventoryLide found for '{itemId}'.");
            return;
        }

        // เพิ่มของ
        bool ok = inv.AddItem(itemId, amount);
        if (!ok)
        {
            Debug.LogWarning($"[Pickup] AddItem failed: '{itemId}' x{amount}");
            return;
        }

        // แสดงข้อความลอย "DisplayName + amount"
        var display = inv.GetDisplayName(itemId) ?? itemId;
        var whoHit = other.transform; // ผู้เล่นหรือเป้าหมายที่ชน
        if (PickupToastManager.Instance)
        {
            PickupToastManager.Instance.Show(whoHit, $"{display} + {amount}");
        }

        // เอฟเฟกต์และทำลายตัวเอง
        collected = true;
        if (pickupVFX) Instantiate(pickupVFX, transform.position, Quaternion.identity);
        if (pickupSFX) AudioSource.PlayClipAtPoint(pickupSFX, transform.position, sfxVolume);
        Destroy(gameObject, destroyDelay);
    }
}
