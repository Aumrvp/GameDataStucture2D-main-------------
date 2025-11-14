// Assets/Scripts/Waves/WaveDefinition.cs
using UnityEngine;

[CreateAssetMenu(fileName = "WaveDefinition", menuName = "Game/Waves/Wave Definition")]
public class WaveDefinition : ScriptableObject
{
    [System.Serializable]
    public struct EnemyCount
    {
        public EnemyKind kind;
        public int count;
    }

    [Header("Spawn")]
    public EnemyCount[] enemies;    // เช่น Normal x10, Speed x3
    public float spawnInterval = 0.2f; // ดีดทีละตัวเร็วๆ (0 = พร้อมกัน)
    public int minConcurrentSpawnPoints = 1;
    public int maxConcurrentSpawnPoints = 3;

    [Header("Boss")]
    public bool isBossWave = false;      // ถ้าเวฟนี้มีบอสให้ติ๊ก
    public string bossBannerText = "BOSS FIGHT";

    [Header("Post Wave")]
    public string waveClearedText = "Wave Cleared!";
}
