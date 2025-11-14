using System.Collections;
using UnityEngine;

public class EnemySpeed : EnemyBase
{
    [Header("Dash")]
    public float dashCheckRange = 6f;      // ระยะเริ่มพุ่ง
    public float dashSpeedMultiplier = 3f; // ความเร็วตอนพุ่ง
    public float dashDuration = 0.25f;
    public float dashCooldown = 1.5f;

    bool dashing;
    float dashTimer;

    protected override void Awake()
    {
        base.Awake();
        dealContactDamage = true; // ชนแล้วเจ็บ
    }

    protected override void Tick()
    {
        if (!target) return;

        dashTimer -= Time.deltaTime;

        if (!dashing && dashTimer <= 0f)
        {
            var dist = Vector2.Distance(transform.position, target.position);
            if (dist <= dashCheckRange && dist > stopDistance * 1.2f)
                StartCoroutine(CoDash());
        }

        if (!dashing) ChaseMove();
    }

    IEnumerator CoDash()
    {
        dashing = true;
        dashTimer = dashCooldown;

        // พุ่งทิศทางไปหา player ณ ขณะเริ่มพุ่ง
        Vector2 dir = (target.position - transform.position).normalized;
        float t = 0f;
        while (t < dashDuration)
        {
            t += Time.deltaTime;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = dir * moveSpeed * dashSpeedMultiplier;
#else
            rb.velocity = dir * moveSpeed * dashSpeedMultiplier;
#endif
            yield return null;
        }

        dashing = false;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
    }

    // ⬇️ ใช้ override ให้ตรงกับ base
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, dashCheckRange);
    }
}
