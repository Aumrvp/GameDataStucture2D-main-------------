using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Refs")]
    public PlayerController2D player;
    public PlayerAttackController2D attack; // จะยิงอีเวนต์ OnAttackStart ให้

    [Header("Animator Param Names")]
    public string speedParam = "Speed";
    public string deadParam = "Dead";
    public string attackTrig = "Attack";
    public string hurtTrig = "Hurt";

    Animator anim;
    Rigidbody2D rb;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponentInParent<Rigidbody2D>(); // เผื่อ Animator อยู่บน child
        if (!player) player = GetComponentInParent<PlayerController2D>();
        if (!attack) attack = GetComponentInParent<PlayerAttackController2D>();
    }

    void OnEnable()
    {
        if (player != null)
        {
            player.OnDamaged += HandleHurt;
            player.OnDeath += HandleDeath;
        }
        if (attack != null)
        {
            attack.OnAttackStart += HandleAttack;
        }
    }

    void OnDisable()
    {
        if (player != null)
        {
            player.OnDamaged -= HandleHurt;
            player.OnDeath -= HandleDeath;
        }
        if (attack != null)
        {
            attack.OnAttackStart -= HandleAttack;
        }
    }

    void Update()
    {
        // อัปเดตความเร็วเพื่อขยับ Idle/Walk
        float speed = 0f;
        if (rb != null)
            speed = rb.linearVelocity.magnitude;
        else if (player != null)
            speed = Mathf.Abs(player.TotalSPEED); // fallback

        if (anim && !string.IsNullOrEmpty(speedParam))
            anim.SetFloat(speedParam, speed);
    }

    void HandleAttack()
    {
        if (anim && !string.IsNullOrEmpty(attackTrig))
            anim.SetTrigger(attackTrig);
    }

    void HandleHurt(int dmg)
    {
        if (anim && !string.IsNullOrEmpty(hurtTrig))
            anim.SetTrigger(hurtTrig);
    }

    void HandleDeath()
    {
        if (anim && !string.IsNullOrEmpty(deadParam))
            anim.SetBool(deadParam, true);
    }
}
