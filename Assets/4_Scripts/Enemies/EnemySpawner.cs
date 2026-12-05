using System;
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
    [Tooltip("Thời gian chờ ngầm trước khi nút StartWave của wave này xuất hiện (giây).")]
    public float timeBeforeWave = 5f;
    public EnemySpawnConfig[] spawnConfigs;
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuration")]
    public WaveConfig[] waves;

    [Header("Start Wave Button (World Space)")]
    [Tooltip("Kéo Prefab nút StartWave của bạn vào đây")]
    [SerializeField] private GameObject _startWaveButtonPrefab;
    [Tooltip("Thời gian nút StartWave hiện lên chờ người chơi bấm trước khi tự động bắt đầu wave (giây)")]
    [SerializeField] private float _autoStartWaitDuration = 3f;
    [Tooltip("Khoảng cách dịch chuyển nút từ startPoint đi dọc theo đường đi vào trong bản đồ")]
    [SerializeField] private float _pathOffsetDistance = 1.5f;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new UnityEvent();
    public static event Action<int, int> OnWaveChanged;

    private int _currentWaveIndex = 0;
    private int _currentWaveNumber = 0;
    private Coroutine _waveCountdownCoroutine;
    private bool _isWaitingForButtonClick = false;
    private int _aliveEnemies = 0;
    private bool _allWavesSpawned = false;
    private readonly List<GameObject> _activeButtonInstances = new List<GameObject>();

    public int CurrentWaveIndex => _currentWaveIndex;
    public int CurrentWaveNumber => _currentWaveNumber;
    public int TotalWaves => waves != null ? waves.Length : 0;
    public bool IsWaitingForWaveCall => _isWaitingForButtonClick;

    private void OnEnable()
    {
        onEnemyDestroy.AddListener(HandleEnemyDestroyed);
        LevelManager.OnGameOver += StopSpawner;
        LevelManager.OnVictory += StopSpawner;
    }

    private void OnDisable()
    {
        onEnemyDestroy.RemoveListener(HandleEnemyDestroyed);
        LevelManager.OnGameOver -= StopSpawner;
        LevelManager.OnVictory -= StopSpawner;
    }

    public void StopSpawner()
    {
        _isWaitingForButtonClick = false;
        StopAllCoroutines();
        ClearActiveButtons();
    }

    private void Start()
    {
        _currentWaveNumber = 0;
        _aliveEnemies = 0;
        _allWavesSpawned = false;
        OnWaveChanged?.Invoke(_currentWaveNumber, TotalWaves);

        if (waves != null && waves.Length > 0)
        {
            StartNextWaveCountdown();
        }
    }

    private void StartNextWaveCountdown()
    {
        if (_currentWaveIndex >= waves.Length) return;
        _waveCountdownCoroutine = StartCoroutine(WaveCountdownRoutine());
    }

    private IEnumerator WaveCountdownRoutine()
    {
        WaveConfig currentWave = waves[_currentWaveIndex];

        // 1. Chờ hết thời gian timeBeforeWave trước khi hiện nút
        if (currentWave.timeBeforeWave > 0f)
        {
            yield return new WaitForSeconds(currentWave.timeBeforeWave);
        }

        // 2. Sau khi timeBeforeWave đếm ngược xong => MỚI SINH NÚT TRONG GAME WORLD
        SpawnWorldButtons(currentWave);
        _isWaitingForButtonClick = true;

        // 3. Thời gian chờ người chơi bấm nút
        if (_currentWaveIndex == 0 && currentWave.timeBeforeWave <= 0f)
        {
            // Wave 1 nếu timeBeforeWave = 0: Chờ người chơi bấm nút vô thời hạn để dàn trận
            while (_isWaitingForButtonClick)
            {
                yield return null;
            }
        }
        else
        {
            // Các wave sau: Đợi _autoStartWaitDuration giây, nếu không bấm thì tự động kích hoạt wave
            float waitTimer = _autoStartWaitDuration;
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

    private void SpawnWorldButtons(WaveConfig waveConfig)
    {
        ClearActiveButtons();

        if (_startWaveButtonPrefab == null || waveConfig == null || waveConfig.spawnConfigs == null) return;
        if (LevelManager.Instance == null || LevelManager.Instance.paths == null) return;

        // Xác định danh sách các pathIndex duy nhất có quái trong wave này
        HashSet<int> activePaths = new HashSet<int>();
        foreach (var cfg in waveConfig.spawnConfigs)
        {
            if (cfg != null && cfg.enemyPrefab != null)
            {
                activePaths.Add(cfg.pathIndex);
            }
        }

        // Sinh nút tại startPoint của từng path có quái
        foreach (int pathIdx in activePaths)
        {
            if (pathIdx < 0 || pathIdx >= LevelManager.Instance.paths.Length) continue;
            Pathway pathway = LevelManager.Instance.paths[pathIdx];
            if (pathway == null || pathway.startPoint == null) continue;

            Vector3 spawnPos = pathway.startPoint.position;

            // Dịch chuyển nút từ startPoint một khoảng cách dọc theo hướng của đường đi (về phía waypoint đầu tiên)
            if (pathway.waypoints != null && pathway.waypoints.Length > 0 && pathway.waypoints[0] != null)
            {
                Vector3 moveDir = (pathway.waypoints[0].position - pathway.startPoint.position).normalized;
                spawnPos += moveDir * _pathOffsetDistance;
            }

            GameObject btnObj = Instantiate(_startWaveButtonPrefab, spawnPos, Quaternion.identity);

            // Tự động tìm Button trên Prefab và gắn hàm OnStartWaveButtonClicked
            Button standardBtn = btnObj.GetComponentInChildren<Button>();
            if (standardBtn != null)
            {
                standardBtn.onClick.AddListener(OnStartWaveButtonClicked);
            }

            // Nếu Prefab dùng World Space Canvas, tự động gán Camera.main
            Canvas canvas = btnObj.GetComponentInChildren<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.WorldSpace && canvas.worldCamera == null)
            {
                canvas.worldCamera = Camera.main;
            }

            _activeButtonInstances.Add(btnObj);
        }
    }

    private void ClearActiveButtons()
    {
        for (int i = 0; i < _activeButtonInstances.Count; i++)
        {
            if (_activeButtonInstances[i] != null)
            {
                Destroy(_activeButtonInstances[i]);
            }
        }
        _activeButtonInstances.Clear();
    }

    public void OnStartWaveButtonClicked()
    {
        if (!_isWaitingForButtonClick) return;
        StartWave();
    }

    private void StartWave()
    {
        if (waves == null || _currentWaveIndex >= waves.Length) return;

        _currentWaveNumber = _currentWaveIndex + 1;
        OnWaveChanged?.Invoke(_currentWaveNumber, TotalWaves);

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.HasWaveStarted = true;
        }

        _isWaitingForButtonClick = false;

        if (_waveCountdownCoroutine != null)
        {
            StopCoroutine(_waveCountdownCoroutine);
        }

        // Xóa các nút StartWave đang hiển thị
        ClearActiveButtons();

        StartCoroutine(SpawnWaveRoutine());
    }

    private IEnumerator SpawnWaveRoutine()
    {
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

        _currentWaveIndex++;

        if (_currentWaveIndex >= waves.Length)
        {
            _allWavesSpawned = true;
            CheckVictoryCondition();
        }
        else
        {
            // Bắt đầu quy trình chờ cho wave tiếp theo ngay khi con quái cuối cùng của wave hiện tại spawn xong
            StartNextWaveCountdown();
        }
    }

    private IEnumerator SpawnConfigRoutine(EnemySpawnConfig config, Action onComplete)
    {
        // Đếm ngược timeBeforeSpawnNextEnemy từ đầu wave trước khi bắt đầu spawn loại enemy này
        if (config.timeBeforeSpawnNextEnemy > 0f)
        {
            yield return new WaitForSeconds(config.timeBeforeSpawnNextEnemy);
        }

        for (int i = 0; i < config.quantity; i++)
        {
            SpawnEnemy(config.enemyPrefab, config.pathIndex);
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

        Pathway pathway = LevelManager.Instance.paths[pathIndex];
        if (pathway == null) return;

        Transform startPt = pathway.startPoint;
        if (startPt == null) return;

        GameObject enemyObj = Instantiate(prefab, startPt.position, Quaternion.identity);
        _aliveEnemies++;
        EnemyMovement enemyMovement = enemyObj.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.SetPathway(pathway);
        }
    }

    private void HandleEnemyDestroyed()
    {
        _aliveEnemies = Mathf.Max(0, _aliveEnemies - 1);
        CheckVictoryCondition();
    }

    private void CheckVictoryCondition()
    {
        if (!_allWavesSpawned || _aliveEnemies > 0)
            return;

        if (LevelManager.Instance != null && !LevelManager.Instance.IsGameEnded)
        {
            LevelManager.Instance.Victory();
        }
    }
}
