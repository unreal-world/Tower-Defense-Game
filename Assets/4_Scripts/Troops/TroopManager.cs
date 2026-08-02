using UnityEngine;
using UnityEngine.UI;

public class TroopManager : MonoBehaviour, IStatsProvider
{
    [Header("Troop Database")]
    [SerializeField] private TroopDatabase _troopDatabase;
    [SerializeField] private int _troopIndex = 0; // Chỉ số để xác định loại lính nào trong database này

    protected virtual TroopInfo Stats
    {
        get
        {
            if (_troopDatabase == null || _troopIndex < 0 || _troopIndex >= _troopDatabase.troopList.Count)
                return null;
            return _troopDatabase.troopList[_troopIndex];
        }
    }

    [Header("References")]
    [SerializeField] private Slider _healthBarSlider;
    [SerializeField] private TroopAnim _troopAnim;
    [SerializeField] private Sprite _troopAvatar;

    protected float _currentHealth;
    protected float _attackCooldown;
    protected Transform _enemyTarget;
    protected EnemyManager _currentEnemyManager;
    protected EnemyMovement _currentEnemyMovement;
    protected Collider2D _troopCollider;
    protected bool _isLockedByEnemy;
    protected bool _isMovingToEnemy;
    protected Vector3? _rallyPoint;
    protected Vector3? _detourPoint;
    protected Vector3 _originalRallyPoint;
    protected bool _hasReachedFirstRallyPoint = false;
    protected float _idleTimer = 0f;
    protected bool _isHealthInitialized = false;
    public bool IsDead { get; private set; } = false;
    public bool IsReadyForCombat => _hasReachedFirstRallyPoint || !_rallyPoint.HasValue;

    public TroopInfo ActiveStats => Stats;


    private void Start()
    {
        if (!_isHealthInitialized)
        {
            _currentHealth = Stats.maxHealth;
            if (_healthBarSlider != null)
            {
                _healthBarSlider.value = 1f;
                _healthBarSlider.gameObject.SetActive(false);
            }
        }

        _attackCooldown = 1f / Stats.attackSpeed;
        _troopCollider = GetComponent<Collider2D>();
    }

    public float HealthPercentage => Stats.maxHealth > 0 ? _currentHealth / Stats.maxHealth : 1f;

    public void SetHealthPercentage(float percentage)
    {
        _currentHealth = Stats.maxHealth * percentage;
        _isHealthInitialized = true;

        if (_healthBarSlider != null)
        {
            _healthBarSlider.value = percentage;
            _healthBarSlider.gameObject.SetActive(_currentHealth < Stats.maxHealth);
        }
    }

    private void Update()
    {
        _attackCooldown -= Time.deltaTime;

        // Nếu chưa ra tới đường (chưa sẵn sàng chiến đấu), lính chỉ tập trung chạy ra đường
        if (!IsReadyForCombat)
        {
            if (_rallyPoint.HasValue)
            {
                MoveTowardsRallyPoint();
            }
            return;
        }

        if (!TryGetLockedEnemy(out EnemyManager enemy))
        {
            if (_rallyPoint.HasValue)
            {
                MoveTowardsRallyPoint();
            }
            else
            {
                SetMovementAnimationState(false);

                // Múi giờ rảnh: nếu đã từng đến đường đi rồi, ta đếm giờ
                if (_hasReachedFirstRallyPoint)
                {
                    _idleTimer += Time.deltaTime;
                    if (_idleTimer >= 3f)
                    {
                        // Nếu lính đang đứng xa trạm chính > 0.5f, lện cho nó về lại _originalRallyPoint
                        if (Vector2.Distance(transform.position, _originalRallyPoint) > 0.5f)
                        {
                            _rallyPoint = _originalRallyPoint;
                        }
                        _idleTimer = 0f;
                    }
                }
            }
            return;
        }

        // Nếu có mục tiêu, reset giờ nghỉ
        _idleTimer = 0f;

        FaceOppositeEnemyDirection();

        if (!IsEnemyAttackRangeTouchingTroop())
        {
            SetMovementAnimationState(true);
            MoveTowardsEnemy();
            return;
        }
        else
        {
            SetMovementAnimationState(false);
        }

        if (_attackCooldown <= 0f)
        {
            Attack();
        }
    }

    public void TakeDamage(float damage, DamageType damageType)
    {
        if (IsDead)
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
        if (_currentHealth <= 0f)
        {
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            IsDead = true;
            ClearEnemyLock();
            SetMovementAnimationState(false);
            _healthBarSlider.gameObject.SetActive(false);
            _troopAnim.PlayDeathAnimation();
            return;
        }
    }

    protected virtual void Attack()
    {
        if (_enemyTarget == null || IsDead)
            return;

        if (_currentEnemyManager == null || _currentEnemyManager.IsEnemyDead)
            return;

        _isMovingToEnemy = false;
        _troopAnim.PlayAttackAnimation();
        _attackCooldown = 1f / Stats.attackSpeed;
    }

    //Được call từ animation event trong Death animation clip
    private void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    //DealDamage được call từ animation event trong Attack animation clip
    private void DealDamage()
    {
        // Animation event can fire after enemy lock is cleared (enemy died/despawned).
        if (!TryGetLockedEnemy(out EnemyManager enemy))
            return;

        enemy.TakeDamage(CalculateDamage(), Stats.damageType);
    }

    private float CalculateDamage()
    {
        if (Stats == null) return 0f;
        return Random.Range(Stats.minDamage, Stats.maxDamage)
        * (Stats.critRate > 0f && Random.value < Stats.critRate / 100f ? Stats.critDamage / 100f : 1f);
    }
    public void LockByEnemy(Transform enemyTarget)
    {
        if (enemyTarget == null)
            return;

        EnemyManager enemyManager = enemyTarget.GetComponent<EnemyManager>();
        if (enemyManager == null || enemyManager.IsEnemyDead)
            return;

        _enemyTarget = enemyTarget;
        _currentEnemyManager = enemyManager;
        _currentEnemyMovement = enemyTarget.GetComponent<EnemyMovement>();
        _isLockedByEnemy = true;
    }

    public void UnlockByEnemy(Transform enemyTarget)
    {
        if (_enemyTarget != enemyTarget)
            return;

        ClearEnemyLock();
    }

    protected virtual void ClearEnemyLock()
    {
        _enemyTarget = null;
        _currentEnemyManager = null;
        _currentEnemyMovement = null;
        _isLockedByEnemy = false;

        if (!_rallyPoint.HasValue)
        {
            SetMovementAnimationState(false);
        }
    }

    protected virtual bool TryGetLockedEnemy(out EnemyManager enemy)
    {
        enemy = null;

        // 1. Ưu tiên kẻ địch khóa trực tiếp lính này (1vs1 trực tiếp)
        if (_isLockedByEnemy && _enemyTarget != null)
        {
            enemy = _currentEnemyManager;
            if (enemy != null && !enemy.IsEnemyDead)
            {
                return true;
            }
            ClearEnemyLock();
        }

        // 2. Nếu lính không bị kẻ địch nào khóa trực tiếp (hoặc kẻ địch cũ đã chết):
        // Tìm kẻ địch gần nhất mà lính nằm trong DetectionRange của kẻ địch đó
        EnemyManager nearbyEnemy = FindNearbyEnemyInDetectionRange();
        if (nearbyEnemy != null)
        {
            _enemyTarget = nearbyEnemy.transform;
            _currentEnemyManager = nearbyEnemy;
            _currentEnemyMovement = nearbyEnemy.GetComponent<EnemyMovement>();
            enemy = nearbyEnemy;
            return true;
        }

        // 3. Không tìm thấy kẻ địch phù hợp
        if (_enemyTarget != null && !_isLockedByEnemy)
        {
            _enemyTarget = null;
            _currentEnemyManager = null;
            _currentEnemyMovement = null;
        }

        return false;
    }

    protected virtual EnemyManager FindNearbyEnemyInDetectionRange()
    {
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        LayerMask mask = enemyLayer != -1 ? (1 << enemyLayer) : ~0;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 15f, mask);

        EnemyManager closestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (var hit in hits)
        {
            EnemyManager enemy = hit.GetComponent<EnemyManager>();
            if (enemy == null || enemy.IsEnemyDead) continue;

            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            // Kiểm tra lính có nằm trong tầm phát hiện (DetectionRange) của kẻ địch không
            if (distanceToEnemy <= enemy.DetectionRange)
            {
                if (distanceToEnemy < minDistance)
                {
                    minDistance = distanceToEnemy;
                    closestEnemy = enemy;
                }
            }
        }

        return closestEnemy;
    }


    private void FaceOppositeEnemyDirection()
    {
        if (_enemyTarget == null || _currentEnemyMovement == null)
            return;

        Vector2 enemyDirection = _currentEnemyMovement.GetDirection();
        if (enemyDirection.sqrMagnitude > Mathf.Epsilon)
        {
            _troopAnim.UpdateAnimationDirection(-enemyDirection);
        }
    }

    private bool IsEnemyAttackRangeTouchingTroop()
    {
        if (_currentEnemyManager == null || _enemyTarget == null || _troopCollider == null)
            return false;

        Vector2 enemyPosition = _enemyTarget.position;
        Vector2 closestPointOnTroop = _troopCollider.ClosestPoint(enemyPosition);
        float distanceToTroopCollider = Vector2.Distance(enemyPosition, closestPointOnTroop);

        return distanceToTroopCollider <= _currentEnemyManager.AttackRange;
    }

    protected virtual void MoveTowardsEnemy()
    {
        if (_enemyTarget == null || IsDead)
            return;

        Vector3 targetPosition = _enemyTarget.position;
        targetPosition.z = transform.position.z;

        Vector2 direction = targetPosition - transform.position;
        if (direction.sqrMagnitude > Mathf.Epsilon && _troopAnim != null)
        {
            _troopAnim.UpdateAnimationDirection(direction);
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Stats.moveSpeed * Time.deltaTime);
    }

    protected virtual void SetMovementAnimationState(bool isMoving)
    {
        if (_troopAnim == null || _isMovingToEnemy == isMoving)
            return;

        _isMovingToEnemy = isMoving;
        if (_isMovingToEnemy)
        {
            _troopAnim.PlayRunAnimation();
        }
        else
        {
            _troopAnim.PlayIdleAnimation();
        }
    }

    public void MoveToRallyPoint(Vector3 rallyPoint, Vector3? detourPoint = null)
    {
        if (LevelManager.Instance != null)
        {
            rallyPoint = LevelManager.Instance.ClampPositionToPath(rallyPoint);
        }

        _rallyPoint = rallyPoint;
        _detourPoint = detourPoint;
        _originalRallyPoint = rallyPoint;
        _idleTimer = 0f;

        // Tạm thời bỏ trói lính vào path để lính có thể đi detour vòng qua tháp
        _hasReachedFirstRallyPoint = false;
    }

    private void MoveTowardsRallyPoint()
    {
        if (!_rallyPoint.HasValue || IsDead)
            return;

        Vector3 currentTarget = _detourPoint.HasValue ? _detourPoint.Value : _rallyPoint.Value;

        float distance = Vector2.Distance(transform.position, currentTarget);
        if (distance > 0.15f) // Tăng khoảng cách lên một chút để tránh việc các lính đẩy nhau không thể tới đích tuyệt đối
        {
            SetMovementAnimationState(true);

            // Cập nhật hướng quay mặt
            Vector2 direction = currentTarget - transform.position;
            if (direction.sqrMagnitude > Mathf.Epsilon && _troopAnim != null)
            {
                _troopAnim.UpdateAnimationDirection(direction);
            }

            transform.position = Vector3.MoveTowards(transform.position, currentTarget, Stats.moveSpeed * Time.deltaTime);
        }
        else
        {
            if (_detourPoint.HasValue)
            {
                // Đã đến detour point, tiếp tục đến rally point
                _detourPoint = null;
            }
            else
            {
                // Đã đến nơi
                SetMovementAnimationState(false);
                _rallyPoint = null;
                _hasReachedFirstRallyPoint = true;
            }
        }
    }

    private void LateUpdate()
    {
        if (IsDead || LevelManager.Instance == null) return;

        // Chỉ trói lính vào đường đi sau khi nó đã chạy từ cửa tháp ra đến điểm tập kết (trên đường)
        if (_hasReachedFirstRallyPoint)
        {
            transform.position = LevelManager.Instance.ClampPositionToPath(transform.position);
        }
    }

    // IStatsProvider Implementation
    public virtual string GetName() => Stats != null ? Stats.troopName : "Troop";
    public virtual string GetUnitType() => null;
    public virtual Sprite GetAvatar() => _troopAvatar;
    public virtual bool HasHP() => true;
    public virtual float GetCurrentHP() => _currentHealth;
    public virtual float GetMaxHP() => Stats != null ? Stats.maxHealth : 0f;
    public virtual float GetMinDamage() => Stats != null ? Stats.minDamage : 0f;
    public virtual float GetMaxDamage() => Stats != null ? Stats.maxDamage : 0f;
    public virtual float GetAttackSpeed() => Stats != null ? Stats.attackSpeed : 0f;
    public virtual float GetAttackRange() => 0f; // Troops/Heroes are melee/implied range
    public virtual DamageType GetDamageType() => Stats != null ? Stats.damageType : DamageType.Physical;
    public virtual float GetPhysicalResistance() => Stats != null ? Stats.physicalResistance : 0f;
    public virtual float GetMagicResistance() => Stats != null ? Stats.magicResistance : 0f;
    public virtual float GetCritRate() => Stats != null ? Stats.critRate : 0f;
    public virtual float GetCritDamage() => Stats != null ? Stats.critDamage : 0f;
    public virtual bool IsActive() => this != null && !IsDead && gameObject.activeInHierarchy;
}
