using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnim : UnitAnim
{
    [Header("Atributes")]
    [SerializeField] private EnemyMovement _enemyMovement;

    private void Update()
    {
        UpdateAnimationDirection();
    }

    private void UpdateAnimationDirection()
    {
        if (_enemyMovement == null || _animator == null)
            return;

        Vector2 direction = _enemyMovement.GetDirection();
        
        // Chỉ update animation khi có movement (direction != 0)
        // Nếu direction = (0,0) -> bỏ qua, để Idle animation play
        if (direction != Vector2.zero)
        {
            _animator.SetFloat(XRun, direction.x);
            _animator.SetFloat(YRun, direction.y);
        }
    }

    // Override để reset hướng khi chuyển sang Idle (tránh animation Blend Tree bị ảnh hưởng)
    public override void PlayIdleAnimation()
    {
        if (_enemyMovement != null)
        {
            _enemyMovement.SetDirection(Vector2.zero);
        }
        base.PlayIdleAnimation();
    }

}
