using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuardianTower : BaseTower
{
    [Header("References")]
    [SerializeField] private GameObject _troopPrefab;
    [SerializeField] private Transform _rallyPoint;
    [SerializeField] private Transform _doorPosition;
    [SerializeField] private GuardianTowerAnim _towerAnim;

    [Header("Attributes")]
    [SerializeField] private int _maxTroops = 3;
    [SerializeField] private float _respawnTime = 5f;

    private List<GameObject> _spawnedTroops = new List<GameObject>();
    private float _respawnCooldown = 0f;
    private int _spawningCount = 0;
    private bool _isInitializing = false;
    private bool _hasUpgradedTroops = false;

    protected override void Start()
    {
        base.Start();
        if (_towerAnim == null)
            _towerAnim = GetComponentInChildren<GuardianTowerAnim>();

        if (!_hasUpgradedTroops)
        {
            _isInitializing = true;
            StartCoroutine(SpawnInitialTroopsRoutine());
        }
        else
        {
            _isInitializing = false;
        }
    }

    private void Update()
    {
        if (_isInitializing) return;

        // Clean up dead/destroyed troops from the list
        _spawnedTroops.RemoveAll(t => t == null || t.GetComponent<TroopManager>().IsDead);

        if (_spawnedTroops.Count + _spawningCount < _maxTroops)
        {
            _respawnCooldown -= Time.deltaTime;
            if (_respawnCooldown <= 0f)
            {
                SpawnTroop();
                _respawnCooldown = _respawnTime;
            }
        }
    }

    private IEnumerator SpawnInitialTroopsRoutine()
    {
        for (int i = 0; i < _maxTroops; i++)
        {
            SpawnTroop();
            yield return new WaitForSeconds(0.5f); // Cách nhau 0.5s để nhìn tự nhiên hơn
        }

        // Chờ đến khi tất cả lính ban đầu đã hoàn tất việc chạy ra khỏi cửa
        while (_spawningCount > 0)
        {
            yield return null;
        }

        _respawnCooldown = _respawnTime;
        _isInitializing = false;
    }

    private void SpawnTroop()
    {
        if (_troopPrefab == null || _rallyPoint == null || _doorPosition == null) return;
        _spawningCount++;
        StartCoroutine(SpawnTroopRoutine());
    }

    private IEnumerator SpawnTroopRoutine()
    {
        if (_towerAnim != null)
        {
            _towerAnim.OpenDoor();
            yield return new WaitForSeconds(0.1f); // Đợi cửa mở một chút
        }

        // Spawn tại vị trí Cửa thay vì điểm Rally Point
        GameObject troop = Instantiate(_troopPrefab, _doorPosition.position, Quaternion.identity);
        _spawnedTroops.Add(troop);
        _spawningCount--;

        // Ra lệnh cho quân lính vừa sinh ra di chuyển về hướng SpawnPoint (Rally Point)
        TroopManager troopManager = troop.GetComponent<TroopManager>();
        if (troopManager != null)
        {
            Vector3 rallyPos = _rallyPoint.position + (Vector3)Random.insideUnitCircle * 0.5f;
            troopManager.MoveToRallyPoint(rallyPos);
        }

        if (_towerAnim != null)
        {
            yield return new WaitForSeconds(0.1f); // Đợi lính đi ra khỏi cửa một đoạn
            _towerAnim.CloseDoor();
        }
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

    public void ReceiveAndUpgradeTroops(List<GameObject> oldTroops)
    {
        _hasUpgradedTroops = true; // prevent initial spawning

        foreach (var oldTroop in oldTroops)
        {
            if (oldTroop == null) continue;

            // Xoá lính cũ và tạo lính mới tại vị trí lính cũ bằng TroopUpgrade
            GameObject upgradedTroop = TroopUpgrade.UpgradeTroopAtPosition(oldTroop, _troopPrefab);

            if (upgradedTroop != null)
            {
                _spawnedTroops.Add(upgradedTroop);

                // Giao nhiệm vụ cho lính mới tới rally point của tháp mới
                TroopManager troopManager = upgradedTroop.GetComponent<TroopManager>();
                if (troopManager != null && _rallyPoint != null)
                {
                    Vector3 rallyPos = _rallyPoint.position + (Vector3)UnityEngine.Random.insideUnitCircle * 0.5f;
                    troopManager.MoveToRallyPoint(rallyPos);
                }
            }
        }
    }

    public override void TransferStateTo(BaseTower newTower)
    {
        base.TransferStateTo(newTower);

        if (newTower is GuardianTower newGuardianTower)
        {
            newGuardianTower.ReceiveAndUpgradeTroops(_spawnedTroops);
            _spawnedTroops.Clear(); // Ngăn tháp cũ huỷ quân khi Destroy
        }
    }
}
