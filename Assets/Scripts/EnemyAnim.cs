using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator _animator;
    [SerializeField] private EnemyMovement _enemyMovement;

    // Cache các ID để tăng hiệu suất
    private static readonly int XRun = Animator.StringToHash("XRun");
    private static readonly int YRun = Animator.StringToHash("YRun");
    private static readonly int AttackTag = Animator.StringToHash("Attack");
    private static readonly int IdleTag = Animator.StringToHash("Idle");
    private static readonly int RunTag = Animator.StringToHash("Run");
    private static readonly int DeathTag = Animator.StringToHash("Death");

    private void Update()
    {
        UpdateAnimationDirection();
    }

    // Các hàm này giờ chỉ tập trung vào việc kích hoạt Trigger
    public void PlayDeathAnimation() => _animator.SetTrigger(DeathTag);
    public void PlayAttackAnimation() => _animator.SetTrigger(AttackTag);
    public void PlayIdleAnimation() => _animator.SetTrigger(IdleTag);
    public void PlayRunAnimation() => _animator.SetTrigger(RunTag);

    private void UpdateAnimationDirection()
    {
        if (_enemyMovement == null || _animator == null) 
            return;

        Vector2 direction = _enemyMovement.GetDirection();
        _animator.SetFloat(XRun, direction.x);
        _animator.SetFloat(YRun, direction.y);
    }

    public void ResetAnimationTriggers()
    {
        _animator.ResetTrigger(RunTag);
        _animator.ResetTrigger(AttackTag);
        _animator.ResetTrigger(IdleTag);
    }

}
