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
    public bool isEnemyDead {get; private set;} = false;


    private void Start()
    {
        _currentHealth = _maxHealth;
        _slider.value = 1f;

        _slider.gameObject.SetActive(false);
    }

    public void TakeDamage(float damage)
    {
        if (isEnemyDead)
            return;

        _slider.gameObject.SetActive(true);

        _currentHealth -= damage;
        _slider.value = _currentHealth / _maxHealth;
        if (_currentHealth <= 0 && !isEnemyDead)
        {
            _enemyMovement.UpdateSpeed(0f);
            EnemySpawner.onEnemyDestroy.Invoke();   
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            isEnemyDead = true;
            _slider.gameObject.SetActive(false);
            _enemyAnim.PlayDeathAnimation();
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
