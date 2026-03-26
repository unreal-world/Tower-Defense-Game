using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceForTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _hoverColor;

    private GameObject _tower;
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
        if (_tower != null)
            return;

        Tower towerToBuild = BuildManager.Instance.GetSelectedTower();

        if (towerToBuild.cost > LevelManager.Instance.currency)
        {
            Debug.Log("Not enough currency to build this tower!");
            return;
        }

        LevelManager.Instance.SpendCurrency(towerToBuild.cost);
        
        _tower = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
    }
}
