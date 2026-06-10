using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MageTower : RangerTower
{
    public void CastLightning()
    {
        _isShooting = false;
        _fireCooldown = 1f / (Stats != null ? Stats.attackSpeed : 1f);

        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _target.position, Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
            bullet.GetDamageFromTower(this);
        }
    }
}
