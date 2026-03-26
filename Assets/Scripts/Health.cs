using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private int _hitPoints = 2;
    [SerializeField] private int _currencyReward = 50;

    private bool _isDestroyed = false;

    public void TakeDamage(int damage)
    {
        _hitPoints -= damage;
        if (_hitPoints <= 0 && !_isDestroyed)
        {
            EnemySpawner.onEnemyDestroy.Invoke();   
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            _isDestroyed = true;
            Destroy(gameObject);
        }
    }
}
