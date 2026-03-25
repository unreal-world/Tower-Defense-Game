using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class RangerTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private LayerMask _enemyMask;

    [Header("Attributes")]
    [SerializeField] private float _targetRange = 3f;

    private Transform _target;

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
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _targetRange, (Vector2) transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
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
