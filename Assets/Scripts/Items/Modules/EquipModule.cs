// Scripts/Items/Modules/EquipModule.cs
using UnityEngine;

public enum EquipSlotKind { Weapon, Head, Body, Boots, Accessory }

[CreateAssetMenu(menuName = "Game/Items/Modules/Equip", fileName = "M_Equip_")]
public class EquipModule : ItemModule
{
    [Header("Which slot this item fits")]
    public EquipSlotKind slotKind = EquipSlotKind.Weapon;
}
