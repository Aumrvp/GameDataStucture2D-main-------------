using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "Game/Items/Modules/Mana", fileName = "M_Mana_")]
public class MaxManaModule : ItemModule
{
    [Tooltip("เพิ่ม Max Mana (+)")]
    public int maxManaAdd = 0;
}