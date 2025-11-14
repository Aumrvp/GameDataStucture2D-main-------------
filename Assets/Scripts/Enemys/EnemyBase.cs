using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public int maxHP = 20;
    public float moveSpeed = 3f;
    public int attackDamage = 5; // ถือเป็น MaxDamage

    [Header("Behavior")]
    public float chaseRange = 30f;
    public float stopDistance = 0.2f;

    [Header("Hit (on-touch)")]
    public bool dealContactDamage = false;
    public float contactDamageCooldown = 0.6f;

    [Header("XP Reward")]
    public int xpReward = 10;   // ✅ ฆ่าตัวนี้แล้วได้กี่ XP

    protected int hp;
    protected Rigidbody2D rb;
    protected Transform target;
    protected PlayerController2D player;
    protected PlayerXP playerXP;  // ✅ อ้างอิง PlayerXP
    float contactTimer;

    public System.Action OnDied; // ให้ WaveSpawner ฟัง

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        hp = maxHP;
        var pgo = GameObject.FindGameObjectWithTag("Player");
        if (pgo)
        {
            target = pgo.transform;
            player = pgo.GetComponent<PlayerController2D>();
            playerXP = pgo.GetComponent<PlayerXP>(); // ✅ จับ PlayerXP ไว้
        }
    }

    protected virtual void Update()
    {
        contactTimer -= Time.deltaTime;
        if (!target) return;
        Tick();
    }

    protected virtual void FixedUpdate() { FixedTick(); }

    protected virtual void Tick() { ChaseMove(); }
    protected virtual void FixedTick() { }

    protected void ChaseMove()
    {
        if (!target) return;
        var d = target.position - transform.position;
        if (d.sqrMagnitude > chaseRange * chaseRange)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            return;
        }

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = (d.magnitude > stopDistance) ? d.normalized * moveSpeed : Vector2.zero;
#else
        rb.velocity = (d.magnitude > stopDistance) ? d.normalized * moveSpeed : Vector2.zero;
#endif
    }

    public virtual void TakeDamage(int amount)
    {
        if (hp <= 0) return;
        hp = Mathf.Max(0, hp - amount);
        if (hp == 0) Die();
    }

    protected virtual void Die()
    {
        // 1. ให้ XP ผู้เล่น
        PlayerXP xp = FindObjectOfType<PlayerXP>();
        if (xp != null)
            xp.GainXP(xpReward);

        // 2. แจ้ง WaveSpawner ว่าศัตรูตัวนี้ตายแล้ว (การแก้ไขที่สำคัญ)
        OnDied?.Invoke();

        // 3. ทำลายตัวเอง
        Destroy(gameObject);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (!dealContactDamage) return;
        TryContactDamage(other);
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        if (!dealContactDamage) return;
        TryContactDamage(other);
    }

    void TryContactDamage(Collider2D other)
    {
        if (contactTimer > 0f) return;
        if (other.CompareTag("Player") && player != null)
        {
            int dmg = CombatMath.RollDamage(attackDamage, 3); // ✅ สุ่มจาก MaxDamage
            player.TakeDamage(dmg);
            DamageNumberSpawner.Pop(player.transform, dmg, enemyHitPlayer: true);
            contactTimer = contactDamageCooldown;
        }
    }

    protected void DealDamageToPlayer(int dmg)
    {
        if (player != null) player.TakeDamage(dmg);
    }

    public virtual void ApplyExternalScale(int newMaxHP, int newAttack, float newSpeed, bool refillHP = true)
    {
        maxHP = Mathf.Max(1, newMaxHP);
        attackDamage = Mathf.Max(0, newAttack);
        moveSpeed = Mathf.Max(0f, newSpeed);
        if (refillHP) hp = maxHP;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}