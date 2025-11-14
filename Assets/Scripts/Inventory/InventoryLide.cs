using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryLide : MonoBehaviour
{
    [Header("Database")]
    public ItemDatabase database;

    [Header("Storage")]
    [SerializeField] private List<InventoryItem> items = new();

    public event Action OnInventoryChanged;
    public IReadOnlyList<InventoryItem> Items => items;

    // === Core ===
    public bool AddItem(string itemId, int amount = 1)
    {
        if (amount <= 0) return false;
        var def = database ? database.GetById(itemId) : null;
        if (!def) { Debug.LogWarning($"AddItem failed: '{itemId}' not found."); return false; }

        int remaining = amount;

        if (def.Stackable)
        {
            // เติมสแตกเดิม
            for (int i = 0; i < items.Count && remaining > 0; i++)
            {
                if (!items[i].itemId.Equals(itemId, StringComparison.OrdinalIgnoreCase)) continue;

                int canAdd = def.MaxStack - items[i].quantity;
                if (canAdd <= 0) continue;

                int addNow = Mathf.Min(canAdd, remaining);
                items[i] = new InventoryItem(items[i].itemId, items[i].quantity + addNow);
                remaining -= addNow;
            }
            // เปิดสแตกใหม่ถ้ายังเหลือ
            while (remaining > 0)
            {
                int addNow = Mathf.Min(def.MaxStack, remaining);
                items.Add(new InventoryItem(itemId, addNow));
                remaining -= addNow;
            }
        }
        else
        {
            // ไม่สแตก → 1 ชิ้น = 1 ช่อง
            for (int i = 0; i < amount; i++)
                items.Add(new InventoryItem(itemId, 1));
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public int RemoveItem(string itemId, int amount = 1)
    {
        if (amount <= 0) return 0;
        int toRemove = amount;

        for (int i = items.Count - 1; i >= 0 && toRemove > 0; i--)
        {
            if (!items[i].itemId.Equals(itemId, StringComparison.OrdinalIgnoreCase)) continue;

            int take = Mathf.Min(items[i].quantity, toRemove);
            int remain = items[i].quantity - take;

            if (remain > 0) items[i] = new InventoryItem(items[i].itemId, remain);
            else items.RemoveAt(i);

            toRemove -= take;
        }

        if (toRemove != amount) OnInventoryChanged?.Invoke();
        return amount - toRemove; // จำนวนที่ลบจริง
    }

    public int CountItem(string itemId)
    {
        int sum = 0;
        foreach (var it in items)
            if (it.itemId.Equals(itemId, StringComparison.OrdinalIgnoreCase))
                sum += it.quantity;
        return sum;
    }

    // === UI/Data Helpers ===
    public Sprite GetIcon(string itemId) => database ? database.GetIcon(itemId) : null;
    public string GetDisplayName(string itemId) => database ? database.GetName(itemId) : null;

    public bool TryGetModule<T>(string itemId, out T module) where T : ItemModule
    {
        module = null;
        if (!database) return false;
        var def = database.GetById(itemId);
        return def && def.TryGetModule(out module);
    }
}
