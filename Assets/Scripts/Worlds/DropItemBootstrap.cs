// Scripts/World/DropItemBootstrap.cs
using UnityEngine;

public class DropItemBootstrap : MonoBehaviour
{
    public GameObject pickupPrefab;
    void Awake() => DropItemUtility.SetPickupPrefab(pickupPrefab);
}
