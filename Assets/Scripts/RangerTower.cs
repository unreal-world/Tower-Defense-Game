using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class RangerTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private LayerMask _enemyMask;
    [SerializeField] private GameObject _bulltetPrefab;
    [SerializeField] private Transform _firePoint;

    [Header("Attributes")]
    [SerializeField] private float _targetRange = 3f;
    [SerializeField] private float _bulletPerSecond = 1f;

    private Transform _target;
    private float _fireCooldown;

    private void Update()
    {
        if (_target == null)
        {
            FindTarget();
            return;
        }

        FlipTowardsTarget();

        if (!CheckTargetIsInRange())
        {
            _target = null;
        }
        else
        {
            _fireCooldown += Time.deltaTime;
            if(_fireCooldown >= 1f / _bulletPerSecond)
            {
                Shoot();
                _fireCooldown = 0f;
            }
        }
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _targetRange, (Vector2) transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
    }

    private void Shoot()
    {
        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);
        Bullet bullet = bulletObject.GetComponent<Bullet>();
        bullet.SetTarget(_target);
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(transform.position, _target.position) <= _targetRange;
    }

    private void FlipTowardsTarget()
    {
        if (_target == null)
            return;

        if (_target.position.x < _flipPoint.transform.position.x)
        {
            _flipPoint.GetComponent<SpriteRenderer>().flipX = false;
        }
        else
        {
            _flipPoint.GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.red; 
        Handles.DrawWireDisc(transform.position, transform.forward, _targetRange);
    }
}
