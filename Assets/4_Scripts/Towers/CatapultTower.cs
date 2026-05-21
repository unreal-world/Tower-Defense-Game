using UnityEngine;

public class CatapultTower : RangerTower
{
    public override void SpawnBullet()
    {
        _isShooting = false;
        _fireCooldown = 1f / _towerDatabase.towerList[_towerIndex].attackSpeed;

        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);

        // Chuyên tìm và truyền mục tiêu cho CatapultBullet
        CatapultBullet bullet = bulletObject.GetComponent<CatapultBullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
            bullet.GetDamageFromTower(this);
        }
    }
}
