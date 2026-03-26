using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("References")]
    //[SerializeField] private GameObject[] _towerPrefabs;
    [SerializeField] private Tower[] _towerPrefabs;

    private int _selectedTower = 0;

    private void Awake()
    {
        if (Instance != null)        
            return;
        
        Instance = this;
    }

    public Tower GetSelectedTower()
    {
        return _towerPrefabs[_selectedTower];
    }

    public void SetSelectedTower(int selectedTower)
    {
        _selectedTower = selectedTower;
    }
}
