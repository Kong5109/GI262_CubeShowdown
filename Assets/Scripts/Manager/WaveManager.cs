using System;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    #region Fields & Properties
    [field: Header("Wave Config")]
    [field: SerializeField] public int CurrentWave { get; private set; } = 1;
    [field: SerializeField] public WaveRule[] WaveRules { get; private set; }
    [field: SerializeField] public float SpawnInterval { get; private set; } = 0.5f;

    [field: Header("Spawn Points")]
    [field: SerializeField] public Transform[] SpawnPoints { get; private set; }

    public bool IsSpawning { get; private set; }
    public bool IsWaveActive { get; private set; }
    public bool CanStartNextWave => !IsSpawning && _aliveEnemies.Count == EmptyQueueCount;
    public int RemainingEnemiesToSpawn => _enemyLeftToSpawn.Count;

    public event Action<int> OnWaveStarted;
    public event Action<GameObject> OnEnemySpawned;
    public event Action<int> OnWaveSpawnCompleted;
    public event Action<int> OnWaveCleared;

    private const float ReadyTimer = 0f;
    private const float MinSpawnInterval = 0f;
    private const int EmptyQueueCount = 0;
    private const int MinWaveNumber = 1;

    private readonly Queue<GameObject> _enemyLeftToSpawn = new Queue<GameObject>();
    private readonly HashSet<Enemy> _aliveEnemies = new HashSet<Enemy>();
    private float _spawnTimer;
    #endregion

    #region Unity Lifecycle
    private void Update()
    {
        if (!IsSpawning)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer > ReadyTimer)
        {
            return;
        }

        SpawnNextEnemy();
    }
    #endregion

    #region Public Methods
    [ContextMenu("Start Wave")]
    public void StartWave()
    {
        if (!CanStartNextWave)
        {
            return;
        }

        CurrentWave++;
        CalculateEnemyToSpawn();
        IsWaveActive = true;
        OnWaveStarted?.Invoke(CurrentWave);

        if (_enemyLeftToSpawn.Count == EmptyQueueCount)
        {
            IsSpawning = false;
            OnWaveSpawnCompleted?.Invoke(CurrentWave);
            CheckWaveCleared();
            return;
        }

        IsSpawning = true;
        _spawnTimer = ReadyTimer;
    }

    public void ResetCurrentWaveOnPlayerDeath()
    {
        if (IsWaveActive)
        {
            CurrentWave = Mathf.Max(MinWaveNumber, CurrentWave - 1);
        }

        IsSpawning = false;
        IsWaveActive = false;
        _enemyLeftToSpawn.Clear();
        ClearAllAliveEnemies();
        OnWaveCleared?.Invoke(CurrentWave);
    }

    public void CalculateEnemyToSpawn()
    {
        if (WaveRules == null)
        {
            return;
        }

        for (int i = 0; i < WaveRules.Length; i++)
        {
            WaveRule rule = WaveRules[i];
            if (rule == null)
            {
                continue;
            }

            int spawnAmount = rule.GetSpawnAmount(CurrentWave);
            for (int j = 0; j < spawnAmount; j++)
            {
                _enemyLeftToSpawn.Enqueue(rule.EnemyPrefab);
            }
        }
    }
    #endregion

    #region Private Methods
    private void SpawnNextEnemy()
    {
        if (_enemyLeftToSpawn.Count == EmptyQueueCount)
        {
            FinishSpawningWave();
            return;
        }

        GameObject enemyPrefab = _enemyLeftToSpawn.Dequeue();
        if (enemyPrefab != null)
        {
            Transform spawnPoint = GetSpawnPoint();
            GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
            RegisterSpawnedEnemy(spawnedEnemy);
            OnEnemySpawned?.Invoke(spawnedEnemy);
        }

        if (_enemyLeftToSpawn.Count == EmptyQueueCount)
        {
            FinishSpawningWave();
            return;
        }

        _spawnTimer = Mathf.Max(MinSpawnInterval, SpawnInterval);
    }

    private void FinishSpawningWave()
    {
        IsSpawning = false;
        OnWaveSpawnCompleted?.Invoke(CurrentWave);
        CheckWaveCleared();
    }

    private void RegisterSpawnedEnemy(GameObject spawnedEnemy)
    {
        if (spawnedEnemy == null || !spawnedEnemy.TryGetComponent(out Enemy enemy))
        {
            return;
        }

        if (_aliveEnemies.Add(enemy))
        {
            enemy.OnDied += HandleSpawnedEnemyDied;
        }
    }

    private void HandleSpawnedEnemyDied(Enemy enemy)
    {
        if (enemy != null)
        {
            enemy.OnDied -= HandleSpawnedEnemyDied;
            _aliveEnemies.Remove(enemy);
        }

        CheckWaveCleared();
    }

    private void CheckWaveCleared()
    {
        _aliveEnemies.RemoveWhere(e => e == null || e.IsDead);
        if (!IsWaveActive || IsSpawning || _aliveEnemies.Count > EmptyQueueCount)
        {
            return;
        }

        IsWaveActive = false;
        OnWaveCleared?.Invoke(CurrentWave);
    }

    private void ClearAllAliveEnemies()
    {
        foreach (Enemy tracked in _aliveEnemies)
        {
            if (tracked != null)
            {
                tracked.OnDied -= HandleSpawnedEnemyDied;
                Destroy(tracked.gameObject);
            }
        }
        _aliveEnemies.Clear();

        Enemy[] sceneEnemies = FindObjectsByType<Enemy>();
        for (int i = 0; i < sceneEnemies.Length; i++)
        {
            Enemy enemy = sceneEnemies[i];
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }
    }

    private Transform GetSpawnPoint()
    {
        if (SpawnPoints == null || SpawnPoints.Length == 0)
        {
            return transform;
        }

        Transform selectedPoint = SpawnPoints[UnityEngine.Random.Range(0, SpawnPoints.Length)];
        return selectedPoint != null ? selectedPoint : transform;
    }
    #endregion
}

