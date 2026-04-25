using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatapultBullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _explosionEffect;

    [Header("Attributes")]
    [SerializeField] private float _bulletSpeed = 5f;
    [SerializeField] private float _bulletDamage = 2f;
    [SerializeField] private float _arcHeightFactor = 0.5f; // Tỉ lệ chiều cao Parabol so với khoảng cách
    [SerializeField] private float _explosionRadius = 1.5f; // Bán kính nổ (Sát thương lan)
    [SerializeField] private float _rotationSpeed = 360f; // Tốc độ xoay của viên đạn (đá)

    //private Transform _target;
    private Vector2 _targetPosition;
    private Vector2 _currentGroundPos;
    private float _initialDistance = 0f;
    private float _actualArcHeight = 0f;
    private bool _hasReachedTarget = false;

    public void SetTarget(Transform target)
    {
        //_target = target;
        _targetPosition = target.position;
        _currentGroundPos = transform.position;

        // Lưu lại khoảng cách ban đầu để tính độ cao Parabol
        _initialDistance = Vector2.Distance(_currentGroundPos, _targetPosition);

        // Tính độ cao thực tế dựa trên khoảng cách (khoảng cách càng xa ném càng cao)
        _actualArcHeight = _initialDistance * _arcHeightFactor;
    }

    private void Update()
    {
        if (_hasReachedTarget) return;

        // 1. Di chuyển "cái bóng" của viên đạn trên mặt đất về phía mục tiêu
        _currentGroundPos = Vector2.MoveTowards(_currentGroundPos, _targetPosition, _bulletSpeed * Time.deltaTime);

        // Khoảng cách còn lại đến mục tiêu
        float remainingDistance = Vector2.Distance(_currentGroundPos, _targetPosition);

        // 2. Tính toán phần trăm tiến độ bay (0.0 -> 1.0)
        float progress = 1f - (remainingDistance / Mathf.Max(_initialDistance, 0.1f));
        progress = Mathf.Clamp01(progress); // Đảm bảo luôn nằm trong khoảng 0-1

        // 3. Tính toán độ cao Parabol (dùng hàm Sin)
        float currentHeight = Mathf.Sin(progress * Mathf.PI) * _actualArcHeight;

        // Cập nhật vị trí thực tế của viên đá
        transform.position = new Vector3(_currentGroundPos.x, _currentGroundPos.y + currentHeight, transform.position.z);

        // Xoay viên đạn tạo cảm giác cục đá đang lộn nhào
        transform.Rotate(0, 0, _rotationSpeed * Time.deltaTime);

        // Kiểm tra chạm đích (khoảng cách trên mặt đất rất nhỏ)
        if (remainingDistance <= 0.05f)
        {
            Explode();
        }
    }

    private void Explode()
    {
        _hasReachedTarget = true;

        // Ẩn hình ảnh viên đạn thay vì xoá ngay lập tức
        SpriteRenderer[] bulletRenderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in bulletRenderers)
        {
            sr.enabled = false;
        }

        // Tạo sát thương diện rộng (AoE) khi chạm đất
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_targetPosition, _explosionRadius);
        foreach (Collider2D col in colliders)
        {
            if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyManager enemy = col.GetComponent<EnemyManager>();
                if (enemy != null && !enemy.IsEnemyDead)
                {
                    enemy.TakeDamage(_bulletDamage);
                }
            }
        }

        SpawnExplosionEffect();
    }

    private void SpawnExplosionEffect()
    {
        GameObject effect = Instantiate(_explosionEffect, _targetPosition, Quaternion.identity);

        // Scale the effect based on the explosion radius (diameter = radius * 2)
        effect.transform.localScale = new Vector3(_explosionRadius * 2f, _explosionRadius * 2f, 1f);

        SpriteRenderer[] srs = effect.GetComponentsInChildren<SpriteRenderer>();

        if (srs.Length > 0)
        {
            StartCoroutine(FadeOutAndDestroy(effect, srs, 1f));
        }
        else
        {
            Destroy(effect, 1f);
            Destroy(gameObject, 1f);
        }
    }

    private IEnumerator FadeOutAndDestroy(GameObject effect, SpriteRenderer[] srs, float duration)
    {
        float elapsedTime = 0f;
        Color[] startColors = new Color[srs.Length];

        for (int i = 0; i < srs.Length; i++)
        {
            startColors[i] = srs[i].color;
        }

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            for (int i = 0; i < srs.Length; i++)
            {
                if (srs[i] != null)
                {
                    float alpha = Mathf.Lerp(startColors[i].a, 0f, elapsedTime / duration);
                    srs[i].color = new Color(startColors[i].r, startColors[i].g, startColors[i].b, alpha);
                }
            }
            yield return null;
        }

        Destroy(effect);
        Destroy(gameObject); // Lúc này mới xoá viên đạn
    }

    public void GetDamageFromTower(RangerTower tower)
    {
        _bulletDamage = tower.CalculateDamage();
    }

    private void OnDrawGizmosSelected()
    {
        // Hiển thị vòng tròn sát thương trong Editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}
