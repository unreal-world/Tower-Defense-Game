using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootBullet : MonoBehaviour
{
    private RangerTower _tower;

    private void Start()
    {
        _tower = GetComponentInParent<RangerTower>();
    }

    public void SpawnBullet()
    {
        _tower.SpawnBullet();
    }
}
