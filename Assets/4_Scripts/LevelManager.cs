using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    [SerializeField] private int _initialCurrency = 1000;

    public Pathway[] paths;

    public int currency { get; private set; }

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

    private void Start()
    {
        currency = _initialCurrency;
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
    }

    public bool SpendCurrency(int amount)
    {
        if (currency >= amount)
        {
            currency -= amount;
            return true;
        }
        else
        {
            Debug.Log("Not enough currency!");
            return false;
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
        if (paths == null || paths.Length == 0) return currentPosition;

        Vector3 closestPos = currentPosition;
        float minDistanceSqr = float.MaxValue;

        foreach (var pathway in paths)
        {
            if (pathway == null) continue;

            Vector3 clampedPos = pathway.ClampPosition(currentPosition);
            float distSqr = (currentPosition - clampedPos).sqrMagnitude;

            if (distSqr < minDistanceSqr)
            {
                minDistanceSqr = distSqr;
                closestPos = clampedPos;
            }
        }

        return closestPos;
    }

    public bool IsPointOnPath(Vector2 pos2D)
    {
        if (paths == null || paths.Length == 0) return false;

        foreach (var pathway in paths)
        {
            if (pathway != null && pathway.IsPointOnPath(pos2D))
            {
                return true;
            }
        }

        return false;
    }
}
