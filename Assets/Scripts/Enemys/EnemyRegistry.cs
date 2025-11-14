// Assets/Scripts/Enemies/EnemyRegistry.cs
using UnityEngine;

public enum EnemyKind { Normal, Speed, Tank, Boss }

[CreateAssetMenu(fileName = "EnemyRegistry", menuName = "Game/Waves/Enemy Registry")]
public class EnemyRegistry : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public EnemyKind kind;
        public GameObject prefab;
    }
    public Entry[] entries;

    public GameObject GetPrefab(EnemyKind kind)
    {
        foreach (var e in entries) if (e.kind == kind) return e.prefab;
        return null;
    }
}
