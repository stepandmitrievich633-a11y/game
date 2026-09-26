using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

[Serializable]
public class WaveData
{
    public string waveName = "Wave 1";
    public int    enemyCount    = 5;
    public float  spawnInterval = 1.5f;
    public int    enemyHP       = 30;
    public float  enemySpeed    = 2f;
    public int    goldReward    = 20;   // золото за КАЖДОГО врага
    public int    waveBonus     = 50;   // бонус за прохождение волны
}

/// <summary>
/// Управляет волнами врагов.
/// </summary>
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Waves")]
    public List<WaveData> waves = new List<WaveData>
    {
        new WaveData { waveName="Волна 1",  enemyCount=5,  spawnInterval=1.5f, enemyHP=30,  enemySpeed=1.5f, goldReward=15, waveBonus=50  },
        new WaveData { waveName="Волна 2",  enemyCount=8,  spawnInterval=1.2f, enemyHP=50,  enemySpeed=1.8f, goldReward=20, waveBonus=80  },
        new WaveData { waveName="Волна 3",  enemyCount=12, spawnInterval=1.0f, enemyHP=80,  enemySpeed=2.0f, goldReward=25, waveBonus=120 },
        new WaveData { waveName="Волна 4",  enemyCount=15, spawnInterval=0.8f, enemyHP=120, enemySpeed=2.2f, goldReward=30, waveBonus=160 },
        new WaveData { waveName="Волна 5 (ФИНАЛ)", enemyCount=20, spawnInterval=0.6f, enemyHP=200, enemySpeed=2.5f, goldReward=40, waveBonus=300 },
    };

    [Header("Spawn")]
    public Transform spawnPoint;
    public GameObject enemyPrefab;

    public int  CurrentWaveIndex  { get; private set; } = -1;
    public int  AliveEnemies      { get; private set; }
    public bool WavesStarted      { get; private set; }

    public event Action<int, int> OnWaveStarted;   // (index, total)
    public event Action<int>      OnWaveCompleted;  // (index)
    public event Action           OnAllWavesCleared;

    private bool waitingForNext = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartWaves()
    {
        WavesStarted = true;
        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        // Пауза перед первой волной
        yield return new WaitForSeconds(2f);

        for (int i = 0; i < waves.Count; i++)
        {
            if (GameManager.Instance.IsGameOver) yield break;

            CurrentWaveIndex = i;
            WaveData wave = waves[i];
            OnWaveStarted?.Invoke(i, waves.Count);

            // Спавним врагов
            for (int e = 0; e < wave.enemyCount; e++)
            {
                if (GameManager.Instance.IsGameOver) yield break;
                SpawnEnemy(wave);
                AliveEnemies++;
                yield return new WaitForSeconds(wave.spawnInterval);
            }

            // Ждём пока все враги не умрут/дойдут
            yield return new WaitUntil(() => AliveEnemies <= 0);

            GoldManager.Instance?.AddGold(wave.waveBonus);
            OnWaveCompleted?.Invoke(i);

            // Пауза между волнами
            if (i < waves.Count - 1)
                yield return new WaitForSeconds(5f);
        }

        if (!GameManager.Instance.IsGameOver)
            GameManager.Instance.TriggerWin();

        OnAllWavesCleared?.Invoke();
    }

    private void SpawnEnemy(WaveData wave)
    {
        if (enemyPrefab == null || spawnPoint == null) return;
        var go = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        var enemy = go.GetComponent<EnemyBase>();
        if (enemy != null)
        {
            enemy.maxHP         = wave.enemyHP;
            enemy.moveSpeed     = wave.enemySpeed;
            enemy.goldReward    = wave.goldReward;
            enemy.Init();
        }
    }

    public void OnEnemyRemoved()
    {
        AliveEnemies = Mathf.Max(0, AliveEnemies - 1);
    }
}
