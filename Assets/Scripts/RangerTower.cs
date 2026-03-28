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

    [Header("Attributes")]
    [SerializeField] private float _targetRange = 3f;
    [SerializeField] private float _bulletPerSecond = 1f;
    [SerializeField] private int _baseUpgradeCost = 100;

    private float _bulltetPerSecondBase;
    private float _targetRangeBase;

    private Transform _target;
    private float _fireCooldown;
    private int _level = 1;

    private void Start()
    {
        _bulltetPerSecondBase = _bulletPerSecond;
        _targetRangeBase = _targetRange;

        _upgradeBtn.onClick.AddListener(UpgradeTower);
    }

    private void Update()
    {
        if (_target == null)
        {
            FindTarget();
            return;
        }

        FlipTowardsTarget();

        if (!CheckTargetIsInRange())
        {
            _target = null;
        }
        else
        {
            _fireCooldown += Time.deltaTime;
            if(_fireCooldown >= 1f / _bulletPerSecond)
            {
                Shoot();
                _fireCooldown = 0f;
            }
        }
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _targetRange, (Vector2) transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            _target = hits[0].transform;
        }
    }

    private void Shoot()
    {
        GameObject bulletObject = Instantiate(_bulltetPrefab, _firePoint.position, Quaternion.identity);
        //Bullet bullet = bulletObject.GetComponent<Bullet>();
        //bullet.SetTarget(_target);
        ParabolArrow parabolArrow = bulletObject.GetComponent<ParabolArrow>();
        parabolArrow.target = _target;
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(transform.position, _target.position) <= _targetRange;
    }

    private void FlipTowardsTarget()
    {
        if (_target == null)
            return;

        if (_target.position.x < _flipPoint.transform.position.x)
        {
            _flipPoint.GetComponent<SpriteRenderer>().flipX = false;
        }
        else
        {
            _flipPoint.GetComponent<SpriteRenderer>().flipX = true;
        }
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
        if (LevelManager.Instance.currency < CalculateUpgradeCost())
            return;

        LevelManager.Instance.SpendCurrency(CalculateUpgradeCost());
        _level++;

        _bulletPerSecond = CalculateBulletPerSecond();
        _targetRange = CalculateTargetRange();

        CloseUpgradeUI();
        Debug.Log("New Bullet Per Second: " + _bulletPerSecond);
        Debug.Log("New Target Range: " + _targetRange);
        Debug.Log("New Cost: " + CalculateUpgradeCost());
    }

    private int CalculateUpgradeCost()
    {
        return Mathf.RoundToInt(_baseUpgradeCost * Mathf.Pow(_level, 0.8f));
    }

    private float CalculateBulletPerSecond()
    {
        return _bulltetPerSecondBase * Mathf.Pow(_level, 0.5f);
    }

    private float CalculateTargetRange()
    {
        return _targetRangeBase * Mathf.Pow(_level, 0.3f);
    }

    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.red; 
        Handles.DrawWireDisc(transform.position, transform.forward, _targetRange);
    }
}
