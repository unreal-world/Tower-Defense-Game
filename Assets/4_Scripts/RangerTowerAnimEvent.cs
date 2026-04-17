using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangerTowerAnimEvent : MonoBehaviour
{
    private RangerTower _tower;

    private void Start()
    {
        _tower = GetComponentInParent<RangerTower>();
    }

    public void  ShootBulletEvent()
    {
        _tower.SpawnBullet();
    }
}
