using UnityEngine;
using TMPro;

public class FloatingPickupText : MonoBehaviour
{
    [Header("Refs")]
    public TMP_Text label;

    [Header("Behavior")]
    public float duration = 2f;
    public float floatUpSpeed = 0.5f;                 // ลอยขึ้น (local Y / วินาที)
    public Vector3 startLocalOffset = new Vector3(0f, 0.5f, 0f);

    float t;
    Color baseColor;

    void Awake()
    {
        if (!label) label = GetComponent<TMP_Text>();
        if (label)
        {
            baseColor = label.color;
            transform.localPosition += startLocalOffset;
        }
    }

    public void SetText(string text)
    {
        if (!label) label = GetComponent<TMP_Text>();
        if (label) label.text = text;
    }

    void Update()
    {
        if (!label) return;

        t += Time.deltaTime;

        // ลอยขึ้นเล็กน้อย
        transform.localPosition += new Vector3(0f, floatUpSpeed * Time.deltaTime, 0f);

        // ค่อย ๆ จาง
        float k = Mathf.Clamp01(1f - (t / duration));
        var c = baseColor; c.a = k;
        label.color = c;

        if (t >= duration) Destroy(gameObject);
    }
}
