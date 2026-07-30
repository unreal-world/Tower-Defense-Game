using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour, IStatsProvider
{
    [Header("Enemy Database")]
    [SerializeField] private EnemyDatabase _enemyDatabase;
    [SerializeField] private int _enemyIndex = 0; // Index để lấy dữ liệu từ EnemyDatabase

    protected virtual EnemyInfo Stats
    {
        get
        {
            if (_enemyDatabase == null || _enemyIndex < 0 || _enemyIndex >= _enemyDatabase.enemyList.Count)
                return null;
            return _enemyDatabase.enemyList[_enemyIndex];
        }
    }

    [Header("Ranges")]
    [SerializeField] private float _attackRange = 1f;
    [SerializeField] private float _detectionRange = 5f;

    [Header("References")]
    [SerializeField] private Slider _healthBarSlider;
    [SerializeField] private EnemyAnim _enemyAnim;
    [SerializeField] private EnemyMovement _enemyMovement;
    [SerializeField] private LayerMask _playerMask;
    [SerializeField] private Sprite _enemyAvatar;

    private float _currentHealth;
    private float _attackCooldown;
    private Transform _playerTarget;
    private bool _isSearching = false;
    private bool _isAttacking = false;

    public bool HasTarget => _playerTarget != null;
    public Transform PlayerTarget => _playerTarget;
    public bool IsEnemyDead { get; private set; } = false;
    public float AttackRange => _attackRange;
    public float DetectionRange => _detectionRange;

    private void Start()
    {
        _currentHealth = Stats.maxHealth;
        _healthBarSlider.value = 1f;
        _attackCooldown = 1f / Stats.attackSpeed;

        _healthBarSlider.gameObject.SetActive(false);
    }

    private void Update()
    {
        // 1. Chặn toàn bộ logic nếu quái đã chết
        if (IsEnemyDead) return;

        _attackCooldown -= Time.deltaTime;

        // 2. Xác thực mục tiêu: Bỏ mục tiêu nếu nó đã bị hủy, tắt GameObject, hoặc tắt Collider
        if (_playerTarget != null)
        {
            Collider2D targetCollider = _playerTarget.GetComponent<Collider2D>();
            if (!_playerTarget.gameObject.activeInHierarchy || (targetCollider != null && !targetCollider.enabled))
            {
                _playerTarget.GetComponent<TroopManager>()?.UnlockByEnemy(transform);
                ClearAttackerFromTarget();
                _playerTarget = null;

                _enemyMovement.ClearMoveTarget();
            }
        }

        // 3. Nếu KHÔNG CÓ mục tiêu -> Đi tìm
        if (_playerTarget == null)
        {
            FindTarget();

            if (_playerTarget == null) // Tìm xong vẫn không thấy -> Trở lại trạng thái di chuyển bình thường
            {
                if (!_isSearching)
                {
                    _isSearching = true;
                    _isAttacking = false;
                    _enemyMovement.ClearMoveTarget();
                    _enemyMovement.ResetSpeed(); // Đi tiếp theo đường mặc định
                    _enemyAnim.PlayRunAnimation();
                }
                return;
            }
        }

        // --- TỪ ĐÂY TRỞ ĐI: CHẮC CHẮN ĐÃ CÓ MỤC TIÊU HỢP LỆ ---

        // 4. Kiểm tra tầm phát hiện (Detection Range)
        if (!CheckTargetIsInDetectionRange())
        {
            // Rời khỏi tầm phát hiện -> Bỏ mục tiêu
            _playerTarget.GetComponent<TroopManager>()?.UnlockByEnemy(transform);
            ClearAttackerFromTarget();
            _playerTarget = null;
            _enemyMovement.ClearMoveTarget();
            return; // Return để frame sau nó tự động quay lại bước 3 (Đi tìm)
        }

        // 5. Nếu mục tiêu là Lính (Troop) nhưng lính chưa ra tới đường -> Đứng đợi
        TroopManager troop = _playerTarget.GetComponent<TroopManager>();
        if (troop != null && !troop.IsReadyForCombat)
        {
            _isSearching = false;
            _isAttacking = false;
            _enemyMovement.UpdateSpeed(0f); // Dừng lại
            _enemyAnim.PlayIdleAnimation(); // Đứng chờ
            return;
        }

        // 6. Kiểm tra tầm đánh (Attack Range)
        if (CheckTargetIsInAttackRange())
        {
            // Kiểm tra xem có quyền tấn công target này không
            if (!LevelManager.Instance.IsTargetAvailable(_playerTarget, this))
            {
                // Không có quyền -> Bỏ target và đi theo pathway
                _playerTarget.GetComponent<TroopManager>()?.UnlockByEnemy(transform);
                ClearAttackerFromTarget();
                _playerTarget = null;
                _isAttacking = false;
                _isSearching = true;
                _enemyMovement.ResetSpeed();
                _enemyMovement.ClearMoveTarget();
                _enemyAnim.PlayRunAnimation();
                return;
            }

            // TRONG TẦM ĐÁNH -> Dừng lại và tấn công
            if (!_isAttacking)
            {
                Debug.Log("Target in attack range: " + _playerTarget.name);
                _isSearching = false;
                _isAttacking = true;
                _enemyMovement.UpdateSpeed(0f); // Dừng hẳn lại
                _enemyAnim.PlayIdleAnimation(); // Đứng chờ
            }

            if (_attackCooldown <= 0f)
            {
                Attack();
            }
        }
        else
        {
            // TRONG TẦM PHÁT HIỆN nhưng NGOÀI TẦM ĐÁNH -> Tiến lại gần mục tiêu
            _isSearching = false;
            _isAttacking = false;

            _enemyMovement.ResetSpeed();
            _enemyMovement.SetMoveTarget(_playerTarget);
            _enemyAnim.PlayRunAnimation(); // Đảm bảo quái chạy animation Run khi lao tới lính
        }
    }

    public void TakeDamage(float damage, DamageType damageType)
    {
        if (IsEnemyDead)
            return;

        float resistance = 0f;
        if (damageType == DamageType.Physical)
        {
            resistance = Stats.physicalResistance;
        }
        else if (damageType == DamageType.Magic)
        {
            resistance = Stats.magicResistance;
        }

        damage = damage * (1f - (resistance / 100f));
        if (damage < 0f) damage = 0f;

        _healthBarSlider.gameObject.SetActive(true);

        _currentHealth -= damage;
        _healthBarSlider.value = _currentHealth / Stats.maxHealth;
        if (_currentHealth <= 0f && !IsEnemyDead)
        {
            _playerTarget?.GetComponent<TroopManager>()?.UnlockByEnemy(transform);
            ClearAttackerFromTarget();
            _enemyMovement.UpdateSpeed(0f);
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            EnemySpawner.onEnemyDestroy.Invoke();
            LevelManager.Instance.IncreaseCurrency(Stats.currencyReward);
            IsEnemyDead = true;
            _healthBarSlider.gameObject.SetActive(false);
            _enemyAnim.PlayDeathAnimation();
        }
    }

    private void FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _detectionRange, _playerMask);
        if (hits.Length > 0)
        {
            Transform closestTarget = null;
            float minDistance = Mathf.Infinity;

            foreach (var hit in hits)
            {
                // CHECK QUAN TRỌNG: Chỉ xét những mục tiêu chưa bị ai đánh, HOẶC đang bị chính con quái này đánh
                if (LevelManager.Instance.IsTargetAvailable(hit.transform, this))
                {
                    float dist = Vector2.Distance(transform.position, hit.transform.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        closestTarget = hit.transform;
                    }
                }
            }

            if (closestTarget != null)
            {
                _playerTarget = closestTarget;
                LevelManager.Instance.LockTarget(_playerTarget, this);
                _playerTarget.GetComponent<TroopManager>()?.LockByEnemy(transform);
            }
        }
    }

    //Được call từ animation event trong Death animation clip
    private void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    //DealDamage được call từ animation event trong Attack animation clip
    private void DealDamage()
    {
        if (_playerTarget != null)
        {
            _playerTarget.GetComponent<TroopManager>()?.TakeDamage(CalculateDamage(), Stats.damageType);
        }
    }

    private float CalculateDamage()
    {
        return Random.Range(Stats.minDamage, Stats.maxDamage);
    }

    private void Attack()
    {
        _enemyAnim.PlayAttackAnimation();
        _attackCooldown = 1f / Stats.attackSpeed;
    }

    private bool CheckTargetIsInDetectionRange()
    {
        // Dùng chung một công thức tính với FindTarget
        return Vector2.Distance(transform.position, _playerTarget.position) <= _detectionRange;
    }

    private bool CheckTargetIsInAttackRange()
    {
        // Dùng chung một công thức tính với FindTarget
        return Vector2.Distance(transform.position, _playerTarget.position) <= _attackRange;
    }

    /// Hủy đăng ký attacker từ LevelManager khi cần
    private void ClearAttackerFromTarget()
    {
        if (_playerTarget != null && LevelManager.Instance != null)
        {
            LevelManager.Instance.RemoveAttacker(_playerTarget, this);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
#endif

    // IStatsProvider Implementation
    public string GetName() => Stats != null ? Stats.enemyName : "Enemy";
    public string GetUnitType() => Stats != null ? Stats.enemyType.ToString() : "Enemy";
    public Sprite GetAvatar() => _enemyAvatar;
    public bool HasHP() => true;
    public float GetCurrentHP() => _currentHealth;
    public float GetMaxHP() => Stats != null ? Stats.maxHealth : 0f;
    public float GetMinDamage() => Stats != null ? Stats.minDamage : 0f;
    public float GetMaxDamage() => Stats != null ? Stats.maxDamage : 0f;
    public float GetAttackSpeed() => Stats != null ? Stats.attackSpeed : 0f;
    public float GetAttackRange() => 0f; // Hide from UI as it is not in the database Scriptable Object
    public DamageType GetDamageType() => Stats != null ? Stats.damageType : DamageType.Physical;
    public float GetPhysicalResistance() => Stats != null ? Stats.physicalResistance : 0f;
    public float GetMagicResistance() => Stats != null ? Stats.magicResistance : 0f;
    public float GetCritRate() => 0f;
    public float GetCritDamage() => 0f;
    public bool IsActive() => this != null && !IsEnemyDead && gameObject.activeInHierarchy;
}
