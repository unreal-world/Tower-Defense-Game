using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class EnemySpawnConfig
{
    public GameObject enemyPrefab;
    public int quantity = 1;
    public float spawnInterval = 1f;
    public int pathIndex = 0;
    public float timeBeforeSpawnNextEnemy = 0f;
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

    [Header("UI")]
    public GameObject nextWaveButtonObj;
    public Button nextWaveButton;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();

    private int _currentWaveIndex = 0;
    private int _enemiesAlive = 0;
    private bool _isSpawningWave = false;
    private Coroutine _waveCountdownCoroutine;
    private bool _isWaitingForButtonClick = false;

    private void Awake()
    {
        onEnemyDestroy.AddListener(EnemyDestroyed);
        if (nextWaveButton != null)
        {
            nextWaveButton.onClick.AddListener(OnNextWaveButtonClicked);
        }
        if (nextWaveButtonObj != null)
        {
            nextWaveButtonObj.SetActive(false);
        }
    }

    private void Start()
    {
        if (waves != null && waves.Length > 0)
        {
            StartNextWaveCountdown();
        }
    }

    private void EnemyDestroyed()
    {
        _enemiesAlive--;
        if (_enemiesAlive < 0) _enemiesAlive = 0;
    }

    private void StartNextWaveCountdown()
    {
        if (_currentWaveIndex >= waves.Length) return;
        _waveCountdownCoroutine = StartCoroutine(WaveCountdownRoutine());
    }

    private IEnumerator WaveCountdownRoutine()
    {
        WaveConfig currentWave = waves[_currentWaveIndex];

        if (_currentWaveIndex > 0)
        {
            // Đếm ngược timeBeforeWave cho các wave sau
            yield return new WaitForSeconds(currentWave.timeBeforeWave);
        }

        // Hiện button
        if (nextWaveButtonObj != null)
        {
            nextWaveButtonObj.SetActive(true);
        }

        _isWaitingForButtonClick = true;

        if (_currentWaveIndex == 0)
        {
            // Wave đầu tiên: Chờ người chơi ấn nút, không tự động chuyển
            while (_isWaitingForButtonClick)
            {
                yield return null;
            }
        }
        else
        {
            // Các wave sau: Đợi tối đa 2s, nếu không ấn button thì tự động chuyển wave
            float waitTimer = 2f;
            while (waitTimer > 0f && _isWaitingForButtonClick)
            {
                waitTimer -= Time.deltaTime;
                yield return null;
            }

            if (_isWaitingForButtonClick)
            {
                StartWave();
            }
        }
    }

    public void OnNextWaveButtonClicked()
    {
        if (!_isWaitingForButtonClick) return;

        StartWave();
    }

    private void StartWave()
    {
        _isWaitingForButtonClick = false;

        if (nextWaveButtonObj != null)
        {
            nextWaveButtonObj.SetActive(false);
        }

        if (_waveCountdownCoroutine != null)
        {
            StopCoroutine(_waveCountdownCoroutine);
        }

        StartCoroutine(SpawnWaveRoutine());
    }

    private IEnumerator SpawnWaveRoutine()
    {
        _isSpawningWave = true;
        WaveConfig currentWave = waves[_currentWaveIndex];

        if (currentWave.spawnConfigs != null)
        {
            int activeSpawns = 0;

            foreach (var config in currentWave.spawnConfigs)
            {
                if (config.enemyPrefab == null) continue;

                activeSpawns++;
                StartCoroutine(SpawnConfigRoutine(config, () => activeSpawns--));
            }

            // Đợi cho đến khi tất cả các config trong wave spawn xong
            while (activeSpawns > 0)
            {
                yield return null;
            }
        }

        _isSpawningWave = false;
        _currentWaveIndex++;

        // Bắt đầu đếm ngược cho wave tiếp theo ngay khi wave hiện tại spawn xong
        StartNextWaveCountdown();
    }

    private IEnumerator SpawnConfigRoutine(EnemySpawnConfig config, System.Action onComplete)
    {
        // Đếm ngược timeBeforeSpawnNextEnemy từ đầu wave trước khi bắt đầu spawn loại enemy này
        if (config.timeBeforeSpawnNextEnemy > 0f)
        {
            yield return new WaitForSeconds(config.timeBeforeSpawnNextEnemy);
        }

        for (int i = 0; i < config.quantity; i++)
        {
            SpawnEnemy(config.enemyPrefab, config.pathIndex);
            _enemiesAlive++;
            yield return new WaitForSeconds(config.spawnInterval);
        }

        onComplete?.Invoke();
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
