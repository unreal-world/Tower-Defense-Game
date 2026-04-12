using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private int _currencyReward = 50;
    [SerializeField] private float _attackRange = 1f;
    [SerializeField] private float _attackSpeed = 1f;

    [Header("References")]
    [SerializeField] private Slider _healthBarSlider;
    [SerializeField] private EnemyAnim _enemyAnim;
    [SerializeField] private EnemyMovement _enemyMovement;
    [SerializeField] private LayerMask _playerMask;

    private float _currentHealth;
    private float _attackCooldown;
    private Transform _playerTarget;
    private bool _isSearching = false;
    private float _detectionRange = 2f;
    private bool _isAttacking = false;

    public bool HasTarget => _playerTarget != null;
    public bool IsEnemyDead { get; private set; } = false;

    private void Start()
    {
        _currentHealth = _maxHealth;
        _healthBarSlider.value = 1f;
        _attackCooldown = 1f / _attackSpeed;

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
                _playerTarget = null;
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
            _playerTarget = null;
            _enemyMovement.ClearMoveTarget();
            return; // Return để frame sau nó tự động quay lại bước 3 (Đi tìm)
        }

        // 5. Kiểm tra tầm đánh (Attack Range)
        if (CheckTargetIsInAttackRange())
        {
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

    public void TakeDamage(float damage)
    {
        if (IsEnemyDead)
            return;

        _healthBarSlider.gameObject.SetActive(true);

        _currentHealth -= damage;
        _healthBarSlider.value = _currentHealth / _maxHealth;
        if (_currentHealth <= 0f && !IsEnemyDead)
        {
            _enemyMovement.UpdateSpeed(0f);
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            EnemySpawner.onEnemyDestroy.Invoke();
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            IsEnemyDead = true;
            _healthBarSlider.gameObject.SetActive(false);
            _enemyAnim.PlayDeathAnimation();
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    private void FindTarget()
    {
        // Tìm tất cả các Collider trong tầm
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _detectionRange, _playerMask);

        if (hits.Length > 0)
        {
            Transform closestTarget = hits[0].transform;
            float minDistance = Vector2.Distance(transform.position, closestTarget.position);

            // Logic: Luôn tìm thằng gần nhất để tránh mục tiêu bị nhảy
            foreach (var hit in hits)
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestTarget = hit.transform;
                }
            }

            if (minDistance <= _detectionRange)
            {
                _playerTarget = closestTarget;
                Debug.Log("Player found: " + _playerTarget.name);
            }
        }
    }

    private void Attack()
    {
        _enemyAnim.PlayAttackAnimation();
        _attackCooldown = 1f / _attackSpeed;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
}
