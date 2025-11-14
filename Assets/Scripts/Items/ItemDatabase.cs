using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Items/Item Database", fileName = "ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemDefinition> items = new();
    private Dictionary<string, ItemDefinition> _byId;

    void OnEnable() => BuildIndex();

    string Key(string id) => (id ?? "").Trim().ToLowerInvariant();

    [ContextMenu("Rebuild Index")]
    public void BuildIndex()
    {
        _byId = new Dictionary<string, ItemDefinition>();
        foreach (var def in items)
        {
            if (!def) continue;
            var k = Key(def.ItemId);
            if (string.IsNullOrEmpty(k))
            {
                Debug.LogWarning($"Item '{def.name}' has empty itemId.");
                continue;
            }
            if (_byId.ContainsKey(k))
            {
                Debug.LogWarning($"Duplicate itemId '{def.ItemId}' on {def.name}");
                continue;
            }
            _byId.Add(k, def);
        }
    }

    public ItemDefinition GetById(string itemId)
    {
        if (_byId == null || _byId.Count == 0) BuildIndex();
        _byId.TryGetValue(Key(itemId), out var def);
        return def;
    }

    public Sprite GetIcon(string itemId) => GetById(itemId)?.Icon;
    public string GetName(string itemId) => GetById(itemId)?.DisplayName;
}
