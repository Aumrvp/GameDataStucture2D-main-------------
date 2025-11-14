using System;

[Serializable]
public struct InventoryItem
{
    public string itemId;
    public int quantity;

    public InventoryItem(string id, int qty)
    {
        itemId = id;
        quantity = qty;
    }
}
