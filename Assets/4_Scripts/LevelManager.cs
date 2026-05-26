using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Settings")]
    [SerializeField] private int _initialCurrency = 1000;
    [SerializeField] private int _levelHealth = 20;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;
    [SerializeField] private GameObject _gameOverPanel;

    public Pathway[] paths;
    public Collider2D walkableAreaCollider;

    public int currency { get; private set; }
    public bool HasWaveStarted { get; set; } = false;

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
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(false);
        }
        currency = _initialCurrency;
        HasWaveStarted = false;
        UpdateCurrencyText();
        UpdateLevelHealthText();
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
        UpdateCurrencyText();
    }

    public bool SpendCurrency(int amount)
    {
        if (currency >= amount)
        {
            currency -= amount;
            UpdateCurrencyText();
            return true;
        }
        else
        {
            Debug.Log("Not enough currency!");
            return false;
        }
    }

    private void UpdateCurrencyText()
    {
        if (_currencyText != null)
        {
            _currencyText.text = $"Currency: {currency}";
        }
    }

    private void UpdateLevelHealthText()
    {
        if (_levelHealthText != null)
        {
            _levelHealthText.text = $"Level Health: {_levelHealth}";
        }
    }

    public void DecreaseLevelHealth(int amount)
    {
        _levelHealth -= amount;
        if (_levelHealth < 0) _levelHealth = 0;

        UpdateLevelHealthText();

        if (_levelHealth <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Time.timeScale = 0f;
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }
        Debug.Log("Game Over!");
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
