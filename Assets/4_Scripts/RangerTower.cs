using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class RangerTower : BaseTower
{
    [Header("References")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private LayerMask _enemyMask;
    [SerializeField] private GameObject _bulltetPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private RangerTowerAnim _rangerTowerAnim;

    [Header("Attributes")]
    [SerializeField] private float _attackSpeed = 1f;

    private Transform _target;
    private float _fireCooldown = 0f; // Start ready to fire
    private bool _isShooting = false;

    public float FireCooldown => _fireCooldown;

    protected override void Start()
    {
        base.Start();
    }

    private void Update()
    {
        if (!_isShooting)
        {
            _fireCooldown -= Time.deltaTime;
        }

        if (_target == null)
        {
            FindTarget();
            return;
        }

        _rangerTowerAnim.FlipTowardsTarget(_target);

        if (!CheckTargetIsInRange() || !CheckTargetIsAlive())
        {
            _target = null;
        }
        else
        {
            if (_fireCooldown <= 0f && !_isShooting)
            {
                _isShooting = true;
                Shoot();
            }
        }
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _towerRange, (Vector2)transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
    }

    public void Shoot()
    {
        _rangerTowerAnim.PlayShootAnimation();
    }

    public void SpawnBullet()
    {
        _isShooting = false;
        _fireCooldown = 1f / _attackSpeed;

        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
        }
    }

     public void CastLightning()
    {
        _isShooting = false;
        _fireCooldown = 1f / _attackSpeed;

        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _target.position, Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
        }
    }


    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(transform.position, _target.position) <= _towerRange;
    }

    private bool CheckTargetIsAlive()
    {
        if (_target == null)
            return false;

        EnemyManager enemyManager = _target.GetComponent<EnemyManager>();
        if (enemyManager != null && enemyManager.IsEnemyDead)
            return false;

        return true;
    }

    public Transform GetTarget()
    {
        return _target;
    }

    public override void TransferStateTo(BaseTower newTower)
    {
        base.TransferStateTo(newTower);

        RangerTower rangerTower = newTower as RangerTower;
        if (rangerTower != null)
        {
            if (this._target != null)
            {
                rangerTower.SetTarget(this._target);
            }
            rangerTower.SetFireCooldown(this._fireCooldown);
        }
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    public void SetFireCooldown(float fireCooldown)
    {
        _fireCooldown = fireCooldown;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _towerRange);
    }
#endif
}
