using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitAnim : MonoBehaviour
{
    [SerializeField] protected Animator _animator;

    protected void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    // Cache các ID để tăng hiệu suất
    protected static readonly int XRun = Animator.StringToHash("XRun");
    protected static readonly int YRun = Animator.StringToHash("YRun");
    protected static readonly int AttackTag = Animator.StringToHash("Attack");
    public static readonly int IdleTag = Animator.StringToHash("Idle");
    protected static readonly int RunTag = Animator.StringToHash("Run");
    protected static readonly int DeathTag = Animator.StringToHash("Death");

    // Các hàm này giờ chỉ tập trung vào việc kích hoạt Trigger
    public void PlayDeathAnimation()
    {
        if (_animator == null) return;
        _animator.ResetTrigger(RunTag);
        _animator.ResetTrigger(IdleTag);
        _animator.ResetTrigger(AttackTag);
        _animator.SetTrigger(DeathTag);
    }

    public void PlayAttackAnimation()
    {
        if (_animator == null) return;
        _animator.ResetTrigger(RunTag);
        _animator.ResetTrigger(IdleTag);
        _animator.SetTrigger(AttackTag);
    }

    public virtual void PlayIdleAnimation()
    {
        if (_animator == null) return;
        _animator.ResetTrigger(RunTag);
        _animator.ResetTrigger(AttackTag);
        _animator.SetTrigger(IdleTag);
    }

    public void PlayRunAnimation()
    {
        if (_animator == null) return;
        _animator.ResetTrigger(IdleTag);
        _animator.ResetTrigger(AttackTag);
        _animator.SetTrigger(RunTag);
    }

}
