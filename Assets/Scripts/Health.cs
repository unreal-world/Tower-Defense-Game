using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private int _currencyReward = 50;
    [SerializeField] private Slider _slider;

    private float _currentHealth;
    private bool _isDestroyed = false;

    private void Start()
    {
        _currentHealth = _maxHealth;
        _slider.value = 1f;

        _slider.gameObject.SetActive(false);
    }

    public void TakeDamage(float damage)
    {
        _slider.gameObject.SetActive(true);
        _currentHealth -= damage;
        _slider.value = _currentHealth / _maxHealth;
        if (_currentHealth <= 0 && !_isDestroyed)
        {
            EnemySpawner.onEnemyDestroy.Invoke();   
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            _isDestroyed = true;
            Destroy(gameObject);
        }
    }
}
