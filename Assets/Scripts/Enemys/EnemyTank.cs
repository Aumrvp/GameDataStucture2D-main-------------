using System.Collections;
using UnityEngine;

public class EnemyTank : EnemyBase
{
    [Header("Tank Attack")]
    public float aoeRadius = 2.5f;
    public int aoeDamage = 10;           // ใช้เป็น MaxDamage ของระเบิด
    public float chargeTime = 1.2f;      // เวลาชาร์จ
    public float aoeCooldown = 3f;
    public LayerMask hitMask;

    [Header("Telegraph")]
    public SpriteRenderer telegraph;     // วงกลมบอกระยะ
    public Color telegraphColor = new(1f, 0f, 0f, 0.25f);
    public float flashDuration = 0.12f;

    float aoeTimer;

    protected override void Tick()
    {
        base.Tick();
        if (aoeTimer > 0f) aoeTimer -= Time.deltaTime;

        // ถ้าใกล้พอจะชาร์จ
        if (target && aoeTimer <= 0f)
        {
            float dist = Vector2.Distance(transform.position, target.position);
            if (dist <= aoeRadius * 0.85f) // เดินไปให้ถึงก่อนชาร์จ
            {
                aoeTimer = aoeCooldown;
                StartCoroutine(CoChargeAndBlast());
            }
        }
    }

    IEnumerator CoChargeAndBlast()
    {
        rb.linearVelocity = Vector2.zero;

        // เตรียมเทเลกราฟ
        if (telegraph)
        {
            telegraph.enabled = true;
            telegraph.color = new Color(telegraphColor.r, telegraphColor.g, telegraphColor.b, 0f);
            telegraph.transform.localScale = Vector3.zero;
        }

        float t = 0f;
        while (t < chargeTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / chargeTime);
            if (telegraph)
            {
                telegraph.color = new Color(telegraphColor.r, telegraphColor.g, telegraphColor.b, Mathf.Lerp(0f, telegraphColor.a, k));
                float s = Mathf.Lerp(0f, aoeRadius * 2f, k); // ขยายจากศูนย์ถึงเส้นผ่านศูนย์กลาง
                telegraph.transform.localScale = new Vector3(s, s, 1f);
            }
            yield return null;
        }

        // ระเบิด → ทำดาเมจแบบสุ่ม
        Vector2 pos = transform.position;
        var hits = Physics2D.OverlapCircleAll(pos, aoeRadius, hitMask);
        foreach (var h in hits)
        {
            if (h.CompareTag("Player") && player != null)
            {
                int dmg = CombatMath.RollDamage(aoeDamage, 3); // ✅ สุ่มจาก Max
                player.TakeDamage(dmg);
                DamageNumberSpawner.Pop(player.transform, dmg, enemyHitPlayer: true);
            }
        }

        // flash สั้น ๆ
        if (telegraph)
        {
            var c = telegraph.color; c.a = 1f; telegraph.color = c;
            yield return new WaitForSeconds(flashDuration);
            telegraph.enabled = false;
        }
    }

#if UNITY_EDITOR
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
#endif
}
