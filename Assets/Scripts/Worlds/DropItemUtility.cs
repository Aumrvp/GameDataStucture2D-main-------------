// Scripts/World/DropItemUtility.cs
using UnityEngine;

public static class DropItemUtility
{
    public static GameObject pickupPrefab; // พรีแฟบที่มี PickupItem2D

    public static void SetPickupPrefab(GameObject prefab) => pickupPrefab = prefab;

    public static void SpawnPickupNearPlayer(string itemId, int amount)
    {
        if (!pickupPrefab) { Debug.LogWarning("Pickup prefab not set."); return; }
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!player) { Debug.LogWarning("Player not found."); return; }

        var pos = (Vector2)player.transform.position + Random.insideUnitCircle * 0.6f;
        var go = Object.Instantiate(pickupPrefab, pos, Quaternion.identity);
        var pi = go.GetComponent<PickupItem2D>();
        if (pi)
        {
            pi.itemId = itemId;
            pi.amount = amount;
            pi.requiredTag = "Player";
        }
    }
}
