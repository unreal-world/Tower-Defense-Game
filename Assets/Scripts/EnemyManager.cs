using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private int _currencyReward = 50;
    [SerializeField] private Slider _slider;
    [SerializeField] private EnemyAnim _enemyAnim;
    [SerializeField] private EnemyMovement _enemyMovement;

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
            _enemyMovement.UpdateSpeed(0f);
            EnemySpawner.onEnemyDestroy.Invoke();   
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            _isDestroyed = true;
            _slider.gameObject.SetActive(false);
            _enemyAnim.PlayDeathAnimation();
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
