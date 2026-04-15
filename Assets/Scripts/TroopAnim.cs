using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TroopAnim : UnitAnim
{
    public void UpdateAnimationDirection(Vector2 direction)
    {
        if (_animator == null)
            return;

        Vector2 normalizedDirection = direction.normalized;

        // Snap về 4 hướng chính để tránh blend chéo gây animation event bị gọi 2 lần.
        if (normalizedDirection == Vector2.zero)
            return;

        Vector2 cardinalDirection;
        if (Mathf.Abs(normalizedDirection.x) >= Mathf.Abs(normalizedDirection.y))
        {
            cardinalDirection = new Vector2(Mathf.Sign(normalizedDirection.x), 0f);
        }
        else
        {
            cardinalDirection = new Vector2(0f, Mathf.Sign(normalizedDirection.y));
        }

        _animator.SetFloat(XRun, cardinalDirection.x);
        _animator.SetFloat(YRun, cardinalDirection.y);
    }
}
