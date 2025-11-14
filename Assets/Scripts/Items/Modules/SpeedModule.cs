using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "Game/Items/Modules/Speed", fileName = "M_Speed_")]
public class SpeedModule : ItemModule
{
    [Tooltip("เพิ่มความเร็วเคลื่อนที่ (+) หน่วยต่อวินาที")]
    public float moveSpeedAdd = 0f;
}


