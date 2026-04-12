using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TroopManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private float _attackSpeed = 1f;
    [SerializeField] private float _moveSpeed = 2f;

    [Header("References")]
    [SerializeField] private Slider _healthBarSlider;
    [SerializeField] private TroopAnim _troopAnim;
    [SerializeField] private LayerMask _enemyMask;

    private float _currentHealth;
    private float _attackCooldown;
    private Transform _enemyTarget;
    //private bool _isSearching = false;
    //private bool _isAttacking = false;
    private float _findTargetRange = 2f;
    private float _baseSpeed;

    //public bool IsEnemyDead { get; private set; } = false;


    private void Start()
    {
        _currentHealth = _maxHealth;
        _healthBarSlider.value = 1f;
        _attackCooldown = 1f / _attackSpeed;
        _baseSpeed = _moveSpeed;

        _healthBarSlider.gameObject.SetActive(false);
    }

    private void Update()
    {
        // _attackCooldown -= Time.deltaTime;

        // if (_enemyTarget == null)
        // {
        //     FindTarget();
        //     return;
        // }

        // if (CheckTargetIsInRange() == false)
        // {
        //     if (!_isSearching)
        //     {
        //         _enemyTarget = null;
        //         Debug.Log("Player out of range, searching for new target...");
        //         _troopAnim.ResetAnimationTriggers();
        //         _troopAnim.PlayRunAnimation(); // Chuyển sang chạy để tìm tiếp
        //         _isSearching = true;
        //     }
        // }
        // else
        // {
        //     MoveTowardsTarget();
        //     _isSearching = false;
        //     _troopAnim.PlayIdleAnimation(); // Chuyển sang idle khi có mục tiêu trong tầm           
        //     if (_attackCooldown <= 0f)
        //     {
        //         Attack();
        //     }
        // }
    }

    private void MoveTowardsTarget()
    {
        if (_enemyTarget != null)
        {
            Vector2 direction = (_enemyTarget.position - transform.position).normalized;
            transform.Translate(direction * _moveSpeed * Time.deltaTime); // Điều chỉnh tốc độ di chuyển nếu cần
            _troopAnim.PlayRunAnimation();
        }
    }

    public void TakeDamage(float damage)
    {
        //if (IsEnemyDead)
        // return;

        _healthBarSlider.gameObject.SetActive(true);

        _currentHealth -= damage;
        _healthBarSlider.value = _currentHealth / _maxHealth;
        if (_currentHealth <= 0f)
        {
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            EnemySpawner.onEnemyDestroy.Invoke();
            // IsEnemyDead = true;
            _healthBarSlider.gameObject.SetActive(false);
            _troopAnim.PlayDeathAnimation();
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    private void Die()
    {
        // Troop tự xóa nó khỏi danh sách của LevelManager trước khi biến mất
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RemoveAttacker(this.transform, null); // Có thể sửa lại logic RemoveAttacker bên LevelManager một chút để ai cũng xóa được target
        }
        Destroy(gameObject);
    }

    private void FindTarget()
    {
        // Tìm tất cả các Collider trong tầm
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _findTargetRange, _enemyMask);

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

            if (minDistance <= _attackRange)
            {
                _enemyTarget = closestTarget;
                Debug.Log("Enemy found: " + _enemyTarget.name);
            }
        }
    }

    private void Attack()
    {
        _troopAnim.PlayAttackAnimation();
        _attackCooldown = 1f / _attackSpeed;
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(transform.position, _enemyTarget.position) <= _findTargetRange;
    }

    public void UpdateSpeed(float newSpeed)
    {
        _moveSpeed = newSpeed;
    }

    public void ResetSpeed()
    {
        _moveSpeed = _baseSpeed;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _findTargetRange);
    }

}
