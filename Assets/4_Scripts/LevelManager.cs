using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    // Events for UI observers
    public static event Action<int> OnCurrencyChanged;
    public static event Action<int> OnHealthChanged;
    public static event Action OnGameOver;
    public static event Action OnVictory;

    public bool IsGameEnded { get; private set; } = false;

    [Header("Level Settings")]
    [SerializeField] private int _initialCurrency = 1000;
    [SerializeField] private int _levelHealth = 20;
    [SerializeField] private int _victoryReward = 500;
    [SerializeField] private float _endGameDelay = 1f;

    public Pathway[] paths;
    public Collider2D walkableAreaCollider;

    public int currency { get; private set; }
    public int LevelHealth => _levelHealth;
    public int VictoryReward => _victoryReward;
    public static event Action OnFirstWaveStarted;

    private bool _hasWaveStarted = false;
    public bool HasWaveStarted
    {
        get => _hasWaveStarted;
        set
        {
            bool isFirstStart = !_hasWaveStarted && value;
            _hasWaveStarted = value;
            if (isFirstStart)
                OnFirstWaveStarted?.Invoke();
        }
    }

    // --- Quản lý Enemy tấn công bất kỳ target nào (Troop, Player, v.v.) ---
    private Dictionary<Transform, EnemyManager> _targetAttackers = new Dictionary<Transform, EnemyManager>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        EnemyMovement.OnEnemyReachedEndPoint += DecreaseLevelHealth;
    }

    private void OnDisable()
    {
        EnemyMovement.OnEnemyReachedEndPoint -= DecreaseLevelHealth;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        currency = _initialCurrency;
        HasWaveStarted = false;
        IsGameEnded = false;

        OnCurrencyChanged?.Invoke(currency);
        OnHealthChanged?.Invoke(_levelHealth);
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
        OnCurrencyChanged?.Invoke(currency);
    }

    public bool SpendCurrency(int amount)
    {
        if (currency >= amount)
        {
            currency -= amount;
            OnCurrencyChanged?.Invoke(currency);
            return true;
        }
        else
        {
            Debug.Log("Not enough currency!");
            return false;
        }
    }

    public void DecreaseLevelHealth(int amount)
    {
        _levelHealth -= amount;
        if (_levelHealth < 0) _levelHealth = 0;

        OnHealthChanged?.Invoke(_levelHealth);

        if (_levelHealth <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        if (IsGameEnded) return;
        IsGameEnded = true;

        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null) spawner.StopSpawner();

        StartCoroutine(EndGameRoutine(isVictory: false));
    }

    public void Victory()
    {
        if (IsGameEnded || _levelHealth <= 0) return;
        IsGameEnded = true;

        string currentSceneName = SceneManager.GetActiveScene().name;
        PlayerSaveManager.MarkMapCompleted(currentSceneName);
        PlayerSaveManager.AddMoney(_victoryReward);

        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null) spawner.StopSpawner();

        StartCoroutine(EndGameRoutine(isVictory: true));
    }

    private IEnumerator EndGameRoutine(bool isVictory)
    {
        if (_endGameDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(_endGameDelay);
        }

        Time.timeScale = 0f;

        if (isVictory)
        {
            OnVictory?.Invoke();
            Debug.Log("Victory!");
        }
        else
        {
            OnGameOver?.Invoke();
            Debug.Log("Game Over!");
        }
    }

    /// Hủy đăng ký Enemy đang tấn công target
    public void RemoveAttacker(Transform target, EnemyManager enemy)
    {
        if (_targetAttackers.ContainsKey(target) && _targetAttackers[target] == enemy)
        {
            _targetAttackers.Remove(target);
        }
    }

    // Hàm này CHỈ ĐỂ KIỂM TRA, tuyệt đối không ghi sổ
    public bool IsTargetAvailable(Transform target, EnemyManager enemy)
    {
        if (!_targetAttackers.ContainsKey(target))
        {
            return true; // Rảnh
        }

        if (_targetAttackers[target] == enemy)
        {
            return true; // Chính mình đang đánh
        }

        return false; // Bị đứa khác đánh
    }

    // Hàm này CHỈ ĐỂ KHÓA MỤC TIÊU sau khi đã chốt sổ
    public void LockTarget(Transform target, EnemyManager enemy)
    {
        _targetAttackers[target] = enemy;
    }

    public Vector3 ClampPositionToPath(Vector3 currentPosition)
    {
        if (walkableAreaCollider == null) return currentPosition;

        Vector2 pos2D = currentPosition;
        if (walkableAreaCollider.OverlapPoint(pos2D))
        {
            return currentPosition; // Đã nằm trong vùng thì không cần bẻ lại
        }

        Vector2 closest = walkableAreaCollider.ClosestPoint(currentPosition);
        return new Vector3(closest.x, closest.y, currentPosition.z);
    }

    public bool IsPointOnPath(Vector2 pos2D)
    {
        if (walkableAreaCollider == null) return false;
        return walkableAreaCollider.OverlapPoint(pos2D);
    }
}
