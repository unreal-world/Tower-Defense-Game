using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MageTower : RangerTower
{
    public void CastLightning()
    {
        _isShooting = false;
        _fireCooldown = 1f / _towerDatabase.towerList[_towerIndex].attackSpeed;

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
