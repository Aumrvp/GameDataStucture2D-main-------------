using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Items/Item Definition", fileName = "Item_")]
public class ItemDefinition : ScriptableObject
{
    [Header("Common")]
    [SerializeField] private string itemId;         // e.g. "sword_bronze"
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;

    [Header("Stacking")]
    [SerializeField] private bool stackable = true;
    [SerializeField] private int maxStack = 99;

    [Header("Modules (add any)")]
    [SerializeField] private List<ItemModule> modules = new();

    public string ItemId => itemId;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public bool Stackable => stackable;
    public int MaxStack => Mathf.Max(1, maxStack);

    public bool TryGetModule<T>(out T module) where T : ItemModule
    {
        foreach (var m in modules)
            if (m is T mm) { module = mm; return true; }
        module = null; return false;
    }
}
