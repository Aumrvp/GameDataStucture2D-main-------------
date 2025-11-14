using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    public TMP_Text text;
    public float life = 0.8f;
    public float floatSpeed = 40f;                 // หน่วยพิกเซล/วิ บน UI
    public Vector3 worldOffset = new(0f, 1.0f, 0f);// ยกจากหัวตัวละคร (หน่วยโลก)
    public Color colorPlayerHitEnemy = new(1f, 0.92f, 0.25f);
    public Color colorEnemyHitPlayer = new(1f, 0.3f, 0.3f);

    Canvas canvas;
    Camera cam;
    RectTransform rect;     // ของเลข (UI)
    RectTransform canvasRT; // ของ Canvas
    Transform follow;
    float t;

    public void Show(Canvas canvas, Camera cam, Transform followTarget, int dmg, bool enemyHitPlayer)
    {
        this.canvas = canvas;
        this.cam = cam;
        this.follow = followTarget;
        this.t = 0f;

        if (!text) text = GetComponentInChildren<TMP_Text>(true);
        rect = (RectTransform)transform;
        canvasRT = canvas ? canvas.GetComponent<RectTransform>() : null;

        if (text)
        {
            text.text = dmg.ToString();
            text.color = enemyHitPlayer ? colorEnemyHitPlayer : colorPlayerHitEnemy;
            var c = text.color; c.a = 1f; text.color = c;
        }

        // วางตำแหน่งครั้งแรก
        UpdatePositionUI();
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!follow || !canvasRT) { Destroy(gameObject); return; }

        t += Time.deltaTime;

        // ลอยขึ้นบน UI (หน่วยพิกเซล)
        rect.anchoredPosition += Vector2.up * (floatSpeed * Time.deltaTime);

        // เฟดหาย
        if (text)
        {
            var c = text.color;
            c.a = Mathf.Clamp01(1f - (t / life));
            text.color = c;
        }

        // ตำแหน่งฐาน (ตามหัวตัวละคร) อัปเดตทุกเฟรมเผื่อกล้อง/ตัวละครขยับ
        UpdatePositionUI();

        if (t >= life) Destroy(gameObject);
    }

    void UpdatePositionUI()
    {
        if (!follow || !canvas) return;

        // 1) world → screen
        var worldPos = follow.position + worldOffset;
        Vector2 screen = cam ? (Vector2)cam.WorldToScreenPoint(worldPos)
                             : (Vector2)UnityEngine.RectTransformUtility.WorldToScreenPoint(null, worldPos);

        // 2) screen → local (anchored) ในเรคแท็งเกิลของ Canvas
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRT,
            screen,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : cam,
            out local
        );

        // 3) ตั้ง anchoredPosition ตามฐาน (ก่อนบวกลอย)
        //   หมายเหตุ: เราเพิ่มลอยใน Update โดยการบวก rect.anchoredPosition ด้านบนแล้ว
        rect.anchoredPosition = new Vector2(local.x, local.y);
    }
}
