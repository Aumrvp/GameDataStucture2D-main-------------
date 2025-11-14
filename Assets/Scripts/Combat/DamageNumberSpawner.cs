using UnityEngine;

public class DamageNumberSpawner : MonoBehaviour
{
    public static DamageNumberSpawner I { get; private set; }

    [Header("Refs")]
    public Canvas canvas;                // ⬅️ Canvas ที่จะใส่เลข (ต้องเป็น UI)
    public DamageNumber prefab;

    [Header("Camera (optional)")]
    public Camera cam;                   // ถ้าไม่ตั้ง จะใช้ canvas.worldCamera หรือ Camera.main

    void Awake()
    {
        if (I && I != this) { Destroy(gameObject); return; }
        I = this;

        if (!canvas) canvas = GetComponentInParent<Canvas>();
        if (!cam)
        {
            cam = canvas && canvas.worldCamera ? canvas.worldCamera : Camera.main;
        }
    }

    public static void Pop(Transform follow, int dmg, bool enemyHitPlayer)
    {
        if (!I || !I.prefab || !follow || !I.canvas) return;

        var n = Instantiate(I.prefab, I.canvas.transform);      // ⬅️ เป็นลูกของ Canvas
        n.Show(I.canvas, I.cam, follow, dmg, enemyHitPlayer);   // ⬅️ ส่ง Canvas+Camera เข้าไป
    }
}
