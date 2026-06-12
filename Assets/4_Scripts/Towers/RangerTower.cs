using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class RangerTower : BaseTower
{
    [Header("References")]
    [SerializeField] protected GameObject _flipPoint;
    [SerializeField] protected LayerMask _enemyMask;
    [SerializeField] protected GameObject _bulltetPrefab;
    [SerializeField] protected Transform _firePoint;
    [SerializeField] protected RangerTowerAnim _rangerTowerAnim;

    protected Transform _target;
    protected float _fireCooldown = 0f; // Start ready to fire
    protected bool _isShooting = false;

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
        if (Stats == null) return;
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, Stats.attackRange, (Vector2)transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
    }

    public void Shoot()
    {
        _rangerTowerAnim.PlayShootAnimation();
    }

    public virtual void SpawnBullet()
    {
        _isShooting = false;
        _fireCooldown = 1f / (Stats != null ? Stats.attackSpeed : 1f);

        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
            bullet.GetDamageFromTower(this);
        }
    }

    private bool CheckTargetIsInRange()
    {
        return Stats != null && Vector2.Distance(transform.position, _target.position) <= Stats.attackRange;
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

    public float CalculateDamage()
    {
        if (Stats == null) return 0f;
        return Random.Range(Stats.minDamage, Stats.maxDamage)
                * (Stats.critRate > 0f && Random.value < Stats.critRate / 100f ? Stats.critDamage / 100f : 1f);
    }

    public override DamageType GetDamageType()
    {
        return Stats != null ? Stats.damageType : DamageType.Physical;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (Stats != null)
        {
            Gizmos.DrawWireSphere(transform.position, Stats.attackRange);
        }
    }
#endif
}
