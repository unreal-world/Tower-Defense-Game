using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceForTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _hoverColor;

    public GameObject _towerObj;
    private RangerTower _rangerTower;
    private Color _startColor;

    private void Start()
    {
        _startColor = _spriteRenderer.color;
    }

    private void OnMouseEnter()
    {
        _spriteRenderer.color = _hoverColor;
    }

    private void OnMouseExit()
    {
        _spriteRenderer.color = _startColor;
    }

    private void OnMouseDown()
    {
        if (UIManager.Instance.IsHoveringUI())
            return;
        
        if (_towerObj != null)
        {
            _rangerTower.OpenUpgradeUI();
            return;
        }

        Tower towerToBuild = BuildManager.Instance.GetSelectedTower();

        if (towerToBuild.cost > LevelManager.Instance.currency)
        {
            Debug.Log("Not enough currency to build this tower!");
            return;
        }

        LevelManager.Instance.SpendCurrency(towerToBuild.cost);
        
        _towerObj = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
        _rangerTower = _towerObj.GetComponent<RangerTower>();
        
        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
        {
            upgradeManager.SetPlaceForTower(this);
        }

        _spriteRenderer.enabled = false; // Hide the placeholder sprite after building the tower
    }

    public void SetTowerObject(GameObject towerObject)
    {
        _towerObj = towerObject;
        _rangerTower = _towerObj.GetComponent<RangerTower>();
        
        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
        {
            upgradeManager.SetPlaceForTower(this);
        }
    }
}
