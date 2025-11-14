using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    [Header("Refs")]
    public EnemyRegistry registry;
    public LevelScalingConfig scaling;
    public PlayerLevelProvider playerLevel;
    public Transform[] spawnPoints;

    [Header("UI (TMP)")]
    public TMP_Text waveText;
    public TMP_Text enemyCounterText;
    public TMP_Text bannerText;
    public TMP_Text countdownText;

    [Header("UI Roots (with BG)")]
    public GameObject waveRoot;          // ⬅️ ใส่ GameObject root ที่มี BG ด้วย
    public GameObject enemyCounterRoot;  // ⬅️ "
    public GameObject bannerRoot;        // ⬅️ "
    public GameObject countdownRoot;     // ⬅️ "

    [Header("Sequence")]
    public List<WaveDefinition> waves = new();

    [Header("NPC after wave clear")]
    public GameObject npcPrefab;
    public Transform npcSpawnPoint;

    [Header("Flow")]
    public float timeBetweenWaves = 3f;
    public bool autoStart = true;

    int currentWaveIndex = -1;
    int spawnedThisWave = 0;
    int aliveThisWave = 0;
    Coroutine running;

    void Start()
    {
        // เริ่มด้วยการซ่อนบางอย่าง
        SetRootActive(bannerRoot, false);
        SetRootActive(countdownRoot, false);
        if (autoStart) StartNextWave();
    }

    public void StartNextWave()
    {
        if (running != null) StopCoroutine(running);
        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            SetText(bannerText, bannerRoot, "All Waves Completed!", true);
            SetRootActive(countdownRoot, false);
            return;
        }
        running = StartCoroutine(CoRunWave(waves[currentWaveIndex]));
    }

    IEnumerator CoRunWave(WaveDefinition wave)
    {
        spawnedThisWave = 0;
        aliveThisWave = 0;

        // Wave label
        SetText(waveText, waveRoot, $"WAVE {currentWaveIndex + 1}", true);

        // Boss banner ถ้าเป็นบอส
        if (wave.isBossWave)
            SetText(bannerText, bannerRoot, string.IsNullOrEmpty(wave.bossBannerText) ? "BOSS FIGHT" : wave.bossBannerText, true);
        else
            ClearText(bannerText, bannerRoot); // ซ่อน

        ClearText(countdownText, countdownRoot);

        // เตรียมแผน spawn
        var toSpawn = BuildSpawnPlan(wave, out int totalToSpawn);
        UpdateEnemyCounterUI(); // จะแสดง/อัปเดต root ให้อัตโนมัติ

        // สุ่ม spawn จนครบ
        while (totalToSpawn > 0)
        {
            int numPoints = Random.Range(
                Mathf.Max(1, wave.minConcurrentSpawnPoints),
                Mathf.Max(wave.minConcurrentSpawnPoints, wave.maxConcurrentSpawnPoints) + 1);

            var chosen = PickRandomPoints(numPoints);

            foreach (var point in chosen)
            {
                if (!TryPickNextKind(toSpawn, out var kind)) break;
                SpawnOne(kind, point.position);
                totalToSpawn--;
                if (wave.spawnInterval > 0f) yield return new WaitForSeconds(wave.spawnInterval);
            }
            if (wave.spawnInterval <= 0f) yield return null;
        }

        // รอเคลียร์ศัตรู
        while (aliveThisWave > 0)
        {
            UpdateEnemyCounterUI();
            yield return null;
        }

        // แสดง Wave Cleared!
        SetText(bannerText, bannerRoot, string.IsNullOrEmpty(wave.waveClearedText) ? "Wave Cleared!" : wave.waveClearedText, true);

        // สปอว์น NPC ให้คุย
        GameObject npcObj = null;
        NPCInteraction npc = null;
        if (npcPrefab)
        {
            npcObj = Instantiate(npcPrefab, npcSpawnPoint ? npcSpawnPoint.position : Vector3.zero, Quaternion.identity);
            npc = npcObj.GetComponent<NPCInteraction>();
        }

        bool closed = false;
        if (npc != null)
        {
            npc.OnConversationClosed += () => closed = true;
            yield return new WaitUntil(() => closed);
        }
        else
        {
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        // นับถอยหลัง 5 วิ
        yield return StartCoroutine(CoCountdown(5));

        StartNextWave();
    }

    // ---------- Helpers (เดิม + ฟังก์ชันจัดการ Root/ข้อความ) ----------

    Dictionary<EnemyKind, int> BuildSpawnPlan(WaveDefinition wave, out int total)
    {
        total = 0;
        var dict = new Dictionary<EnemyKind, int>();
        foreach (var e in wave.enemies)
        {
            int c = Mathf.Max(0, e.count);
            int lv = playerLevel ? playerLevel.currentLevel : 1;
            int steps = scaling ? scaling.StepsForLevel(lv) : 0;
            if (scaling && steps > 0)
            {
                float m = Mathf.Pow(Mathf.Max(1f, scaling.countMultiplierPerStep), steps);
                c = Mathf.CeilToInt(c * m);
            }
            if (c <= 0) continue;
            total += c;
            if (!dict.ContainsKey(e.kind)) dict[e.kind] = c;
            else dict[e.kind] += c;
        }
        return dict;
    }

    bool TryPickNextKind(Dictionary<EnemyKind, int> plan, out EnemyKind kind)
    {
        var list = new List<EnemyKind>();
        foreach (var kv in plan) if (kv.Value > 0) list.Add(kv.Key);
        if (list.Count == 0) { kind = default; return false; }
        kind = list[Random.Range(0, list.Count)];
        plan[kind]--;
        if (plan[kind] <= 0) plan.Remove(kind);
        return true;
    }

    List<Transform> PickRandomPoints(int n)
    {
        var all = new List<Transform>(spawnPoints);
        var chosen = new List<Transform>();
        n = Mathf.Min(n, all.Count);
        for (int i = 0; i < n; i++)
        {
            int idx = Random.Range(0, all.Count);
            chosen.Add(all[idx]);
            all.RemoveAt(idx);
        }
        return chosen;
    }

    void SpawnOne(EnemyKind kind, Vector3 pos)
    {
        if (!registry) { Debug.LogWarning("[WaveSpawner] Missing EnemyRegistry"); return; }
        var prefab = registry.GetPrefab(kind);
        if (!prefab) { Debug.LogWarning($"[WaveSpawner] No prefab for {kind}"); return; }

        var go = Instantiate(prefab, pos, Quaternion.identity);
        var enemy = go.GetComponentInChildren<EnemyBase>();
        if (enemy != null)
        {
            int lv = playerLevel ? playerLevel.currentLevel : 1;
            int steps = scaling ? scaling.StepsForLevel(lv) : 0;
            float hpM = 1f, atkM = 1f, spdM = 1f;
            if (scaling && steps > 0)
            {
                hpM = Mathf.Pow(Mathf.Max(1f, scaling.hpMultiplierPerStep), steps);
                atkM = Mathf.Pow(Mathf.Max(1f, scaling.atkMultiplierPerStep), steps);
                spdM = Mathf.Pow(Mathf.Max(1f, scaling.speedMultiplierPerStep), steps);
            }

            int newHP = Mathf.CeilToInt(enemy.maxHP * hpM);
            int newATK = Mathf.CeilToInt(enemy.attackDamage * atkM);
            float newSp = enemy.moveSpeed * spdM;

            enemy.ApplyExternalScale(newHP, newATK, newSp, refillHP: true);
            enemy.OnDied += HandleEnemyDied;
        }

        spawnedThisWave++;
        aliveThisWave++;
        UpdateEnemyCounterUI();
    }

    void HandleEnemyDied()
    {
        aliveThisWave = Mathf.Max(0, aliveThisWave - 1);
        UpdateEnemyCounterUI();
    }

    void UpdateEnemyCounterUI()
    {
        if (enemyCounterText)
            enemyCounterText.SetText($"Alive: {aliveThisWave}  /  Spawned: {spawnedThisWave}");
        SetRootActive(enemyCounterRoot, true);
    }

    IEnumerator CoCountdown(int seconds)
    {
        SetRootActive(countdownRoot, true);
        SetText(bannerText, bannerRoot, string.Empty, false); // ปิด banner ตอนนับ
        for (int i = seconds; i > 0; i--)
        {
            SetText(countdownText, countdownRoot, $"Next wave in {i}...", true);
            yield return new WaitForSeconds(1f);
        }
        ClearText(countdownText, countdownRoot);
        SetRootActive(countdownRoot, false);
    }

    // ---------- UI helpers ----------
    static void SetRootActive(GameObject root, bool on)
    {
        if (root) root.SetActive(on);
    }

    static void SetText(TMP_Text t, GameObject root, string content, bool showRootIfNotEmpty)
    {
        if (t) t.SetText(content ?? "");
        if (root)
        {
            bool show = showRootIfNotEmpty ? !string.IsNullOrEmpty(content) : true;
            root.SetActive(show);
        }
    }

    static void ClearText(TMP_Text t, GameObject root)
    {
        if (t) t.SetText("");
        if (root) root.SetActive(false);
    }
}
