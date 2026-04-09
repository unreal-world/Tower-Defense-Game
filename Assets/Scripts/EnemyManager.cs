using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private int _currencyReward = 50;
    [SerializeField] private float _range = 2f;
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
        if (_playerTarget == null)
        {
            FindTarget();
            return;
        }

        if (CheckTargetIsInRange() == false)
        {
            if (!_isSearching)
            {
                _playerTarget = null;
                Debug.Log("Player out of range, searching for new target...");
                _enemyAnim.ResetAnimationTriggers();
                _enemyAnim.PlayRunAnimation(); // Chuyển sang chạy để tìm tiếp
                _enemyMovement.ResetSpeed();
                _isSearching = true;
            }
        }
        else
        {
            _isSearching = false;
            _enemyAnim.PlayIdleAnimation(); // Chuyển sang idle khi có mục tiêu trong tầm
            _enemyMovement.UpdateSpeed(0f); // Dừng di chuyển khi có mục tiêu trong tầm
            if (_attackCooldown <= 0f)
            {
                Attack();
            }
            else
            {
                _attackCooldown -= Time.deltaTime;
            }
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    private void FindTarget()
    {
        // Tìm tất cả các Collider trong tầm
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _range, _playerMask);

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

            if (minDistance <= _range)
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

    private bool CheckTargetIsInRange()
    {
        // Dùng chung một công thức tính với FindTarget
        return Vector2.Distance(transform.position, _playerTarget.position) <= _range;
    }
}
