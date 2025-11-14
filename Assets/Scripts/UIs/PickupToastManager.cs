using System.Collections.Generic;
using UnityEngine;

public class PickupToastManager : MonoBehaviour
{
    public static PickupToastManager Instance { get; private set; }

    [Header("Prefab & Defaults")]
    public FloatingPickupText floatingTextPrefab;
    public Vector3 spawnLocalOffset = new Vector3(0f, 0.2f, 0f);
    public float defaultDuration = 2f;
    public float defaultFloatUpSpeed = 0.5f;

    // กันข้อความซ้อนทับกันบน Anchor เดียวกัน
    private readonly Dictionary<Transform, int> stackCount = new();

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    /// <summary> แสดงข้อความบน Anchor/Target (จะหาลูกชื่อ PickupTextAnchor ให้ก่อน) </summary>
    public void Show(Transform targetOrAnchor, string message, float? duration = null, float? floatUpSpeed = null)
    {
        if (!floatingTextPrefab || !targetOrAnchor) return;

        Transform anchor = targetOrAnchor.Find("PickupTextAnchor") ?? targetOrAnchor;

        // จัดตำแหน่งซ้อนตามจำนวนที่มีอยู่
        int idx = 0;
        stackCount.TryGetValue(anchor, out idx);
        stackCount[anchor] = idx + 1;

        var inst = Instantiate(floatingTextPrefab, anchor);
        inst.transform.localPosition = spawnLocalOffset + new Vector3(0f, 0.15f * idx, 0f);
        inst.duration = duration ?? defaultDuration;
        inst.floatUpSpeed = floatUpSpeed ?? defaultFloatUpSpeed;
        inst.SetText(message);

        // เมื่อโดนลบให้ลดเคานต์
        StartCoroutine(ReleaseWhenDestroyed(inst.gameObject, anchor));
    }

    System.Collections.IEnumerator ReleaseWhenDestroyed(GameObject go, Transform key)
    {
        while (go) yield return null;
        if (stackCount.ContainsKey(key))
            stackCount[key] = Mathf.Max(0, stackCount[key] - 1);
    }
}
