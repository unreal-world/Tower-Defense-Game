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
    [SerializeField] private float _bulletDamage = 1f;

    Transform _target;
    private Vector3 _lastPosition;
    private Vector3 _targetPosition;  // Lưu vị trí target ban đầu
    private bool _hasReachedTarget = false;  // Kiểm tra đã chạm vị trí target
    private float _destroyTimer = 0f;  // Timer đợi trước khi destroy

    public void SetTarget(Transform target)
    {
        _target = target;
        _targetPosition = target.position;  // Lưu vị trí target
        _lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // Nếu đã đạt vị trí target (nhưng enemy chết), dừng lại và đợi destroy
        if (_hasReachedTarget)
        {
            _rb.velocity = Vector2.zero;
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            _destroyTimer += Time.fixedDeltaTime;
            if (_destroyTimer >= 1f)
            {
                Destroy(gameObject);
            }
            return;
        }

        // Cập nhật vị trí target nếu enemy còn sống
        if(_target != null)
        {
            _targetPosition = _target.position;
        }

        // Bay đến vị trí target
        Vector2 direction = (_targetPosition - transform.position).normalized;
        _rb.velocity = direction * _bulletSpeed;

        // Xoay mũi tên theo hướng bay
        UpdateRotation(transform.position);
        _lastPosition = transform.position;

        // Kiểm tra khi chạm vị trị target (ngay cả khi target đã chết)
        float distanceToTarget = Vector3.Distance(transform.position, _targetPosition);
        if (distanceToTarget < 0.1f)  // Nếu sát vào vị trí target
        {
            _hasReachedTarget = true;
            _destroyTimer = 0f;
        }
    }

    private void UpdateRotation(Vector3 currentPos)
    {
        // Tính hướng từ vị trí frame trước đến vị trí hiện tại
        Vector3 direction = currentPos - _lastPosition;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;  // -90f để mũi tên hướng lên
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyManager>().TakeDamage(_bulletDamage);
            Destroy(gameObject);
        }
    }
}
