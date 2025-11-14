using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeSeconds = 2f;
    public int maxDamage = 8;     // สุ่มจริงตอนชน
    public int pierce = 0;        // ทะลุได้กี่ตัว

    Rigidbody2D rb;
    float t;

    public void Fire(Vector2 dir, float speed, float life, int maxDamage, int pierce)
    {
        rb = GetComponent<Rigidbody2D>();
        this.speed = speed;
        this.lifeSeconds = life;
        this.maxDamage = maxDamage;
        this.pierce = Mathf.Max(0, pierce);
        rb.linearVelocity = dir.normalized * speed;
        transform.right = dir; // หันปลายกระสุนตามทิศ
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= lifeSeconds) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ชนศัตรู
        var enemy = other.GetComponentInParent<EnemyBase>() ?? other.GetComponent<EnemyBase>();
        if (enemy)
        {
            int dmg = CombatMath.RollDamage(maxDamage, 3);
            enemy.TakeDamage(dmg);
            DamageNumberSpawner.Pop(enemy.transform, dmg, enemyHitPlayer: false);
            if (pierce > 0) { pierce--; return; }
            Destroy(gameObject); return;
        }

        // ชนกำแพง/ฉาก
        if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
