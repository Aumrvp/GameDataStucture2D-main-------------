using UnityEngine;

[ExecuteAlways]
public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector2 offset;
    [Range(0.02f, 0.5f)] public float smoothTime = 0.12f;

    private Vector3 vel;

    void LateUpdate()
    {
        if (!target) return;
        var desired = new Vector3(target.position.x + offset.x,
                                  target.position.y + offset.y,
                                  -10f); // URP 2D camera depth
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref vel, smoothTime);
    }
}
