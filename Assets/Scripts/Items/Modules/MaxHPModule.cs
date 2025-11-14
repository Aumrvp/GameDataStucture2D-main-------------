using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "Game/Items/Modules/MaxHp", fileName = "M_MaxHp_")]
public class MaxHPModule : ItemModule
{
    [Tooltip("เพิ่ม Max HP (+)")]
    public int maxHPAdd = 0;
}