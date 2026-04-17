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
    public void PlayDeathAnimation() => _animator.SetTrigger(DeathTag);
    public void PlayAttackAnimation() => _animator.SetTrigger(AttackTag);
    public virtual void PlayIdleAnimation() => _animator.SetTrigger(IdleTag);
    public void PlayRunAnimation() => _animator.SetTrigger(RunTag);

}
