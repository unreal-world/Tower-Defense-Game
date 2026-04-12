using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    [SerializeField] private int _initialCurrency = 1000;

    public Transform startPoint;
    public Transform[] path;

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

    /// Enemy muốn tấn công target - Kiểm tra xem target đã bị Enemy khác tấn công chưa
    public bool CanAttackTarget(Transform target, EnemyManager enemy)
    {
        // Nếu target chưa bị ai tấn công → cho phép
        if (!_targetAttackers.ContainsKey(target))
        {
            _targetAttackers[target] = enemy;
            return true;
        }
        
        // Nếu đang bị enemy này tấn công → cho phép
        if (_targetAttackers[target] == enemy)
        {
            return true;
        }

        // Enemy khác đang tấn công → từ chối
        return false;
    }

    /// Hủy đăng ký Enemy đang tấn công target
    public void RemoveAttacker(Transform target, EnemyManager enemy)
    {
        if (_targetAttackers.ContainsKey(target) && _targetAttackers[target] == enemy)
        {
            _targetAttackers.Remove(target);
        }
    }
}
