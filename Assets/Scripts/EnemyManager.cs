using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float _maxHealth = 2f;
    [SerializeField] private int _currencyReward = 50;
    [SerializeField] private Slider _healthBarSlider;
    [SerializeField] private EnemyAnim _enemyAnim;
    [SerializeField] private EnemyMovement _enemyMovement;

    private float _currentHealth;
    public bool isEnemyDead {get; private set;} = false;


    private void Start()
    {
        _currentHealth = _maxHealth;
        _healthBarSlider.value = 1f;

        _healthBarSlider.gameObject.SetActive(false);
    }

    public void TakeDamage(float damage)
    {
        if (isEnemyDead)
            return;

        _healthBarSlider.gameObject.SetActive(true);

        _currentHealth -= damage;
        _healthBarSlider.value = _currentHealth / _maxHealth;
        if (_currentHealth <= 0f && !isEnemyDead)
        {
            _enemyMovement.UpdateSpeed(0f);
            this.gameObject.GetComponent<Collider2D>().enabled = false;  // Vô hiệu hóa collider để tránh va chạm thêm
            EnemySpawner.onEnemyDestroy.Invoke();   
            LevelManager.Instance.IncreaseCurrency(_currencyReward);
            isEnemyDead = true;
            _healthBarSlider.gameObject.SetActive(false);
            _enemyAnim.PlayDeathAnimation();
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
