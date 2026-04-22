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

    // This function is called by the animation event at the moment of shooting
    private void SpawnBullet()
    {
        _tower.SpawnBullet();
    }

    private void CastLightning()
    {
        _tower.CastLightning();
    }
}
