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
        _animator.SetFloat(XRun, normalizedDirection.x);
        _animator.SetFloat(YRun, normalizedDirection.y);
    }
}
