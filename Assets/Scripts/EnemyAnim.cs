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

        // Snap về 4 hướng chính để tránh blend chéo gây trigger animation event 2 lần.
        if (direction != Vector2.zero)
        {
            Vector2 cardinalDirection;
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                cardinalDirection = new Vector2(Mathf.Sign(direction.x), 0f);
            }
            else
            {
                cardinalDirection = new Vector2(0f, Mathf.Sign(direction.y));
            }

            _animator.SetFloat(XRun, cardinalDirection.x);
            _animator.SetFloat(YRun, cardinalDirection.y);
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
