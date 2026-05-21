using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D _rb;

    [Header("Attributes")]
    [SerializeField] private float _bulletSpeed = 10f;

    Transform _target;
    //private Vector3 _lastPosition;
    private Vector3 _targetPosition;  // Lưu vị trí target ban đầu
    private bool _hasReachedTarget = false;  // Kiểm tra đã chạm vị trí target
    private float _destroyTimer = 0f;  // Timer đợi trước khi destroy
    private bool _isDealingDamage = false;
    private float _bulletDamage = 1f;
    private DamageType _damageType;

    public void SetTarget(Transform target)
    {
        _target = target;
        _targetPosition = target.position;  // Lưu vị trí target
        //_lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // 1. Nếu đã đạt vị trí target hoặc đã va chạm, chỉ đếm ngược để xóa
        if (_hasReachedTarget || _isDealingDamage)
        {
            _rb.velocity = Vector2.zero;
            _destroyTimer += Time.fixedDeltaTime;
            if (_destroyTimer >= 0.5f)
            {
                Destroy(gameObject);
            }
            return;
        }

        // 2. Cập nhật vị trí nếu target còn sống
        if (_target != null && _target.gameObject.activeInHierarchy)
        {
            _targetPosition = _target.position;
        }

        // 3. Di chuyển
        Vector2 direction = ((Vector2)_targetPosition - (Vector2)transform.position).normalized;
        _rb.velocity = direction * _bulletSpeed;

        // 4. Xoay theo hướng vận tốc
        if (_rb.velocity.sqrMagnitude > 0.1f)
        {
            float angle = Mathf.Atan2(_rb.velocity.y, _rb.velocity.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        // 5. Kiểm tra khoảng cách bằng sqrMagnitude (Nhanh hơn Distance)
        float distanceSqr = ((Vector2)_targetPosition - (Vector2)transform.position).sqrMagnitude;
        if (distanceSqr < 0.01f) // 0.1 * 0.1 = 0.01
        {
            if (!_isDealingDamage && _target != null)
            {
                _isDealingDamage = true;
                EnemyManager enemy = _target.GetComponent<EnemyManager>();
                if (enemy != null && !enemy.IsEnemyDead)
                {
                    enemy.TakeDamage(_bulletDamage, _damageType);
                }
            }

            _hasReachedTarget = true;
            _destroyTimer = 0f;
            // Tắt collider ngay khi đến đích để tránh va chạm nhầm thằng khác
            if (TryGetComponent<Collider2D>(out Collider2D col)) col.enabled = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Kiểm tra Khóa: Nếu đang xử lý va chạm rồi thì thoát ngay
        if (_isDealingDamage) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            // 2. Bật Khóa ngay lập tức
            _isDealingDamage = true;

            // 3. Tắt Collider và dừng đạn
            GetComponent<Collider2D>().enabled = false;
            _rb.velocity = Vector2.zero;

            // 4. Gây sát thương
            EnemyManager enemy = collision.gameObject.GetComponent<EnemyManager>();
            if (enemy != null)
            {
                enemy.TakeDamage(_bulletDamage, _damageType);
            }

            // 5. Xóa đạn
            Destroy(gameObject);
        }
    }

    public void GetDamageFromTower(RangerTower tower)
    {
        _bulletDamage = tower.CalculateDamage();
        _damageType = tower.GetDamageType();
    }
}

