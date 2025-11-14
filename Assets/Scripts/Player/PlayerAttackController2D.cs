using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackController2D : MonoBehaviour
{
    [Header("Refs")]
    public PlayerController2D player;
    public Transform attackOrigin;

    [Header("Input (optional)")]
    [Tooltip("Action: Attack (Button). ถ้าเว้นว่างจะใช้ Mouse.left")]
    public InputActionReference attackAction;

    [Header("Melee Settings")]
    public float attackRange = 0.8f;
    public float hitRadius = 0.6f;
    public float windup = 0.08f;
    public float activeTime = 0.10f;
    public float recovery = 0.12f;
    public float cooldown = 0.15f;

    public LayerMask hitMask;

    [Header("Multiple Hit Control")]
    public bool preventMultiHitSameTarget = true;

    public System.Action OnAttackStart;

    bool busy;
    float cdTimer;

    void Awake()
    {
        if (!player) player = GetComponentInParent<PlayerController2D>();
        if (!attackOrigin) attackOrigin = transform;
    }

    void OnEnable() { attackAction?.action.Enable(); }
    void OnDisable() { attackAction?.action.Disable(); }

    void Update()
    {
        if (cdTimer > 0f) cdTimer -= Time.deltaTime;

        bool pressed = false;
        if (attackAction && attackAction.action.enabled)
            pressed = attackAction.action.WasPressedThisFrame();
        else if (Mouse.current != null)
            pressed = Mouse.current.leftButton.wasPressedThisFrame;

        if (pressed) TryAttack();
    }

    void TryAttack()
    {
        if (busy) return;
        if (cdTimer > 0f) return;
        StartCoroutine(CoAttack());
    }

    IEnumerator CoAttack()
    {
        busy = true;
        cdTimer = cooldown + windup + activeTime + recovery;

        OnAttackStart?.Invoke();

        if (windup > 0f) yield return new WaitForSeconds(windup);

        var alreadyHit = preventMultiHitSameTarget ? new System.Collections.Generic.HashSet<EnemyBase>() : null;

        float t = 0f;
        while (t < activeTime)
        {
            t += Time.deltaTime;
            DoHitSweep(alreadyHit);
            yield return null;
        }

        if (recovery > 0f) yield return new WaitForSeconds(recovery);
        busy = false;
    }

    void DoHitSweep(System.Collections.Generic.HashSet<EnemyBase> alreadyHit)
    {
        Vector2 dir = GetFacingRight() ? Vector2.right : Vector2.left;
        Vector2 center = (attackOrigin ? (Vector2)attackOrigin.position : (Vector2)transform.position) + dir * attackRange;
        var hits = Physics2D.OverlapCircleAll(center, hitRadius, hitMask);

        int max = (player != null) ? Mathf.Max(1, player.TotalATK) : 1;

        foreach (var h in hits)
        {
            var enemy = h.GetComponentInParent<EnemyBase>() ?? h.GetComponent<EnemyBase>();
            if (!enemy) continue;

            if (alreadyHit != null)
            {
                if (alreadyHit.Contains(enemy)) continue;
                alreadyHit.Add(enemy);
            }

            int dmg = CombatMath.RollDamage(max, 3);        // ✅ สุ่มดาเมจจาก MaxATK
            enemy.TakeDamage(dmg);
            DamageNumberSpawner.Pop(enemy.transform, dmg, enemyHitPlayer: false); // เด้งเลข
        }
    }

    bool GetFacingRight()
    {
        if (player != null)
        {
            if (player.spriteToFlip)
                return player.defaultFacingRight ? !player.spriteToFlip.flipX : player.spriteToFlip.flipX;
            if (player.flipRoot)
                return player.flipRoot.localScale.x >= 0f;
        }
        return true;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!attackOrigin) attackOrigin = transform;
        Vector2 dir = Vector2.right;
        if (player)
        {
            if (player.spriteToFlip)
                dir = (player.defaultFacingRight ? (!player.spriteToFlip.flipX) : player.spriteToFlip.flipX) ? Vector2.right : Vector2.left;
            else if (player.flipRoot)
                dir = player.flipRoot.localScale.x >= 0 ? Vector2.right : Vector2.left;
        }
        Vector2 c = (Vector2)attackOrigin.position + dir * attackRange;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(c, hitRadius);
    }
#endif
}
