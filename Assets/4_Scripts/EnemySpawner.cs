using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class EnemySpawnConfig
{
    public GameObject enemyPrefab;
    public int quantity = 1;
    public float spawnInterval = 1f;
    public int pathIndex = 0;
}

[System.Serializable]
public class WaveConfig
{
    public float timeBeforeWave = 5f;
    public EnemySpawnConfig[] spawnConfigs;
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuration")]
    public WaveConfig[] waves;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    private int _currentWaveIndex = 0;
    private int _enemiesAlive = 0;
    private bool _isSpawningWave = false;

    private void Awake()
    {
        onEnemyDestroy.AddListener(EnemyDestroyed);
    }

    private void Start()
    {
        if (waves != null && waves.Length > 0)
        {
            StartCoroutine(StartWaveRoutine());
        }
    }

    private void Update()
    {
        // Chuyển sang wave tiếp theo nếu đã spawn xong và quái trên bản đồ đã chết hết
        if (!_isSpawningWave && _enemiesAlive == 0 && _currentWaveIndex > 0)
        {
            if (_currentWaveIndex < waves.Length)
            {
                StartCoroutine(StartWaveRoutine());
            }
        }
    }

    private void EnemyDestroyed()
    {
        _enemiesAlive--;
        if (_enemiesAlive < 0) _enemiesAlive = 0;
    }

    private IEnumerator StartWaveRoutine()
    {
        _isSpawningWave = true;
        WaveConfig currentWave = waves[_currentWaveIndex];
        
        yield return new WaitForSeconds(currentWave.timeBeforeWave);

        if (currentWave.spawnConfigs != null)
        {
            foreach (var config in currentWave.spawnConfigs)
            {
                if (config.enemyPrefab == null) continue;

                for (int i = 0; i < config.quantity; i++)
                {
                    SpawnEnemy(config.enemyPrefab, config.pathIndex);
                    _enemiesAlive++;
                    yield return new WaitForSeconds(config.spawnInterval);
                }
            }
        }

        _isSpawningWave = false;
        _currentWaveIndex++;
    }

    private void SpawnEnemy(GameObject prefab, int pathIndex)
    {
        if (LevelManager.Instance == null || LevelManager.Instance.paths == null || pathIndex >= LevelManager.Instance.paths.Length)
        {
            Debug.LogWarning("Invalid path index or LevelManager paths not setup!");
            return;
        }

        Transform startPt = LevelManager.Instance.paths[pathIndex].startPoint;
        if (startPt == null) return;

        GameObject enemyObj = Instantiate(prefab, startPt.position, Quaternion.identity);
        EnemyMovement enemyMovement = enemyObj.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.SetPathIndex(pathIndex);
        }
    }
}
