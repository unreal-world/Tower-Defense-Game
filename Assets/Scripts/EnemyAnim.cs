using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator _animator;
    [SerializeField] private EnemyMovement _enemyMovement;

    private void FixedUpdate()
    {
        RunAnimation();
    }

    private void RunAnimation()
    {
        if (_enemyMovement == null || _animator == null)
            return;

        Vector2 direction = _enemyMovement.GetDirection();
        _animator.SetFloat("XRun", direction.x);
        _animator.SetFloat("YRun", direction.y);
    }

}
