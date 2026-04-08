using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator _animator;
    [SerializeField] private EnemyMovement _enemyMovement;

    private Vector2 _currentDirection = Vector2.zero;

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

    public void ResetRunAnimation()
    {
        _animator.SetTrigger("Run");
    }

    public void PlayDeathAnimation()
    {
        _currentDirection = GetComponent<EnemyMovement>().GetDirection().normalized;
        
        if (_currentDirection.x > 0.1f) // Right
        {
            _animator.SetTrigger("RightDeath");
        }
        else if (_currentDirection.x < -0.1f) // Left
        {
            _animator.SetTrigger("LeftDeath");
        }
        else if (_currentDirection.y > 0.1f) // Up
        {
            _animator.SetTrigger("UpDeath");
        }
        else                                // Down 
        {
            _animator.SetTrigger("DownDeath");
        }   
    }

    public void PlayAttackAnimation()
    {
        _currentDirection = GetComponent<EnemyMovement>().GetDirection().normalized;
        
        if (_currentDirection.x > 0.1f) // Right
        {
            _animator.SetTrigger("RightAttack");
        }
        else if (_currentDirection.x < -0.1f) // Left
        {
            _animator.SetTrigger("LeftAttack");
        }
        else if (_currentDirection.y > 0.1f) // Up
        {
            _animator.SetTrigger("UpAttack");
        }
        else                                // Down 
        {
            _animator.SetTrigger("DownAttack");
        }   
    }

    public void PlayIdleAnimation()
    {
        _currentDirection = GetComponent<EnemyMovement>().GetDirection().normalized;
        
        if (_currentDirection.x > 0.1f) // Right
        {
            _animator.SetTrigger("RightIdle");
        }
        else if (_currentDirection.x < -0.1f) // Left
        {
            _animator.SetTrigger("LeftIdle");
        }
        else if (_currentDirection.y > 0.1f) // Up
        {
            _animator.SetTrigger("UpIdle");
        }
        else                                // Down 
        {
            _animator.SetTrigger("DownIdle");
        }   
    }
}
