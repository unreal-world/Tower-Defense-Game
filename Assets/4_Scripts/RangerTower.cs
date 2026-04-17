using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class RangerTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private LayerMask _enemyMask;
    [SerializeField] private GameObject _bulltetPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _upgradeUI;
    [SerializeField] private Button _upgradeBtn;
    [SerializeField] private RangerTowerAnim _rangerTowerAnim;

    [Header("Attributes")]
    [SerializeField] private float _targetRange = 3f;
    [SerializeField] private float _attackSpeed = 1f;
    [SerializeField] private int _baseUpgradeCost = 100;

    //private float _bulltetPerSecondBase;
    //private float _targetRangeBase;
    private UpgradeTowerManager _upgradeTowerManager;
    private Transform _target;
    private float _fireCooldown = 0f; // Start ready to fire

    public float FireCooldown => _fireCooldown;

    private void Start()
    {
        _upgradeTowerManager = GetComponent<UpgradeTowerManager>();

        _upgradeBtn.onClick.AddListener(UpgradeTower);
    }

    private void Update()
    {
        _fireCooldown -= Time.deltaTime;

        if (_target == null)
        {
            FindTarget();
            return;
        }

        _rangerTowerAnim.FlipTowardsTarget(_target);

        if (!CheckTargetIsInRange() || !CheckTargetIsAlive())
        {
            _target = null;
        }
        else
        {
            if (_fireCooldown <= 0f)
            {
                Shoot();
                _fireCooldown = 1f / _attackSpeed;
            }
        }
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _targetRange, (Vector2)transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
    }

    public void Shoot()
    {
        _rangerTowerAnim.PlayShootAnimation();
    }

    public void SpawnBullet()
    {
        if (_target == null) return;

        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetTarget(_target);
        }
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(transform.position, _target.position) <= _targetRange;
    }

    private bool CheckTargetIsAlive()
    {
        if (_target == null)
            return false;

        EnemyManager enemyManager = _target.GetComponent<EnemyManager>();
        if (enemyManager != null && enemyManager.IsEnemyDead)
            return false;

        return true;
    }

    public void OpenUpgradeUI()
    {
        _upgradeUI.SetActive(true);
    }

    public void CloseUpgradeUI()
    {
        _upgradeUI.SetActive(false);
        UIManager.Instance.SetHoveringState(false);
    }

    public void UpgradeTower()
    {
        if (_upgradeTowerManager == null)
        {
            Debug.LogError("UpgradeTowerManager không tìm thấy!");
            return;
        }

        if (LevelManager.Instance.currency < _baseUpgradeCost)
            return;

        LevelManager.Instance.SpendCurrency(_baseUpgradeCost);
        CloseUpgradeUI();
        _upgradeTowerManager.UpgradeTower();
    }

    public Transform GetTarget()
    {
        return _target;
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    public void SetFireCooldown(float fireCooldown)
    {
        _fireCooldown = fireCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.red;
        Handles.DrawWireDisc(transform.position, transform.forward, _targetRange);
    }
}
