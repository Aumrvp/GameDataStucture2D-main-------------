using System.Collections.Generic;
using UnityEngine;

public class PlayerAmmoInventory : MonoBehaviour
{
    [System.Serializable] public struct Entry { public AmmoType type; public int amount; }

    [Header("Initial ammo")]
    public Entry[] initial;

    Dictionary<AmmoType, int> pool = new();

    void Awake()
    {
        foreach (var e in initial)
            pool[e.type] = Mathf.Max(0, e.amount);
    }

    public int Get(AmmoType t) => pool.TryGetValue(t, out var v) ? v : 0;

    public int Consume(AmmoType t, int need)
    {
        int have = Get(t);
        int use = Mathf.Clamp(need, 0, have);
        pool[t] = have - use;
        return use;
    }

    public void Add(AmmoType t, int add)
    {
        pool[t] = Get(t) + Mathf.Max(0, add);
    }
}
