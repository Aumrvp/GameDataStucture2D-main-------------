using UnityEngine;

public class PickupFloatBob : MonoBehaviour
{
    public float amplitude = 0.08f;
    public float frequency = 2.2f;
    public float rotatePerSecond = 0f; // 0 = ไม่หมุน

    Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        float y = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = startPos + new Vector3(0f, y, 0f);

        if (rotatePerSecond != 0f)
            transform.Rotate(0f, 0f, rotatePerSecond * Time.deltaTime);
    }
}
