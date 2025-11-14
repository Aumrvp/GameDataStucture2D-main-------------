// Assets/Scripts/Enemies/EnemyNormal.cs
using UnityEngine;

public class EnemyNormal : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();
        dealContactDamage = true; // ชนแล้วเจ็บ
    }

    // เดินไล่ + คะแนนเจ็บเมื่อชน ใช้ของ base ได้เลย
}
