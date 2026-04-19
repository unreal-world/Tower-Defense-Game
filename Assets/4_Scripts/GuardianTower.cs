using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuardianTower : BaseTower
{
    [Header("References")]
    [SerializeField] private GameObject _troopPrefab;
    [SerializeField] private Transform _spawnPoint;

    [Header("Attributes")]
    [SerializeField] private int _maxTroops = 3;
    [SerializeField] private float _respawnTime = 5f;

    private List<GameObject> _spawnedTroops = new List<GameObject>();
    private float _respawnTimer = 0f;

    protected override void Start()
    {
        base.Start();
        SpawnInitialTroops();
    }

    private void Update()
    {
        // Clean up dead/destroyed troops from the list
        _spawnedTroops.RemoveAll(t => t == null || t.GetComponent<TroopManager>().IsDead);

        if (_spawnedTroops.Count < _maxTroops)
        {
            _respawnTimer -= Time.deltaTime;
            if (_respawnTimer <= 0f)
            {
                SpawnTroop();
                _respawnTimer = _respawnTime;
            }
        }
    }

    private void SpawnInitialTroops()
    {
        for (int i = 0; i < _maxTroops; i++)
        {
            SpawnTroop();
        }
        _respawnTimer = _respawnTime;
    }

    private void SpawnTroop()
    {
        if (_troopPrefab == null || _spawnPoint == null) return;
        
        // Add random offset so they don't stack perfectly at exactly the same point
        Vector3 spawnPos = _spawnPoint.position + (Vector3)Random.insideUnitCircle * 0.5f;

        GameObject troop = Instantiate(_troopPrefab, spawnPos, Quaternion.identity);
        _spawnedTroops.Add(troop);
    }

    private void OnDestroy()
    {
        // Destroy all spawned troops when the tower is upgraded or destroyed
        foreach (var troop in _spawnedTroops)
        {
            if (troop != null)
            {
                Destroy(troop);
            }
        }
        _spawnedTroops.Clear();
    }
}
