using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuardianTower : BaseTower
{
    [Header("References")]
    [SerializeField] private GameObject _troopPrefab;
    [SerializeField] private Button _rallyBtn;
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
            SetRallyPointToNearestPath(); // Cập nhật Rally Point cho tháp mới
            _isInitializing = true;
            StartCoroutine(SpawnInitialTroopsRoutine());
        }
        else
        {
            _isInitializing = false;
        }

        if (_rallyBtn != null)
        {
            _rallyBtn.onClick.AddListener(EnableSetRallyPointMode);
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
            AssignRallyPointToTroop(troopManager, troop.transform.position, rallyPos);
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

    public void ReceiveAndUpgradeTroops(List<GameObject> oldTroops, Vector3 inheritedRallyPoint, float inheritedCooldown)
    {
        _hasUpgradedTroops = true; // prevent initial spawning
        _respawnCooldown = inheritedCooldown; // Kế thừa cooldown

        if (_rallyPoint != null)
        {
            _rallyPoint.position = inheritedRallyPoint; // Kế thừa cờ từ tháp cũ
        }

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
                    AssignRallyPointToTroop(troopManager, upgradedTroop.transform.position, rallyPos);
                }
            }
        }
    }

    public override void TransferStateTo(BaseTower newTower)
    {
        base.TransferStateTo(newTower);

        if (newTower is GuardianTower newGuardianTower)
        {
            Vector3 currentRallyPos = _rallyPoint != null ? _rallyPoint.position : transform.position;
            newGuardianTower.ReceiveAndUpgradeTroops(_spawnedTroops, currentRallyPos, _respawnCooldown);
            _spawnedTroops.Clear(); // Ngăn tháp cũ huỷ quân khi Destroy
        }
    }

    private void SetRallyPointToNearestPath()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.paths == null || LevelManager.Instance.paths.Length == 0)
            return;

        if (_rallyPoint == null)
            return;

        Vector2 towerPos = transform.position;
        Vector2 closestPoint = Vector2.zero;
        float minDistance = float.MaxValue;

        foreach (var pathDef in LevelManager.Instance.paths)
        {
            if (pathDef == null) continue;

            List<Vector2> waypoints = new List<Vector2>();
            if (pathDef.startPoint != null)
            {
                waypoints.Add(pathDef.startPoint.position);
            }
            if (pathDef.waypoints != null)
            {
                foreach (var p in pathDef.waypoints)
                {
                    if (p != null) waypoints.Add(p.position);
                }
            }

            if (waypoints.Count < 2) continue;

            // Tìm điểm gần nhất trên các đoạn thẳng nối giữa các waypoint
            for (int i = 0; i < waypoints.Count - 1; i++)
            {
                Vector2 p1 = waypoints[i];
                Vector2 p2 = waypoints[i + 1];

                Vector2 pointOnSegment = GetClosestPointOnSegment(p1, p2, towerPos);
                float dist = Vector2.Distance(towerPos, pointOnSegment);

                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestPoint = pointOnSegment;
                }
            }
        }

        // Dời Rally Point ra đúng điểm gần nhất trên đường đi
        if (minDistance < float.MaxValue)
        {
            // Đảm bảo điểm cắm cờ không vượt quá tầm bắn của tháp
            if (Vector2.Distance(towerPos, closestPoint) > _towerRange)
            {
                Vector2 direction = (closestPoint - towerPos).normalized;
                closestPoint = towerPos + direction * _towerRange;
            }

            _rallyPoint.position = new Vector3(closestPoint.x, closestPoint.y, _rallyPoint.position.z);
        }
    }

    private Vector2 GetClosestPointOnSegment(Vector2 lineStart, Vector2 lineEnd, Vector2 point)
    {
        Vector2 lineDirection = lineEnd - lineStart;
        float segmentLength = lineDirection.magnitude;
        if (segmentLength <= 0f) return lineStart;

        lineDirection.Normalize();

        Vector2 pointVector = point - lineStart;
        float dotProduct = Vector2.Dot(pointVector, lineDirection);

        if (dotProduct <= 0)
        {
            return lineStart; // Điểm gần nhất là điểm đầu
        }
        else if (dotProduct >= segmentLength)
        {
            return lineEnd; // Điểm gần nhất là điểm cuối
        }
        else
        {
            return lineStart + lineDirection * dotProduct; // Nằm trên đoạn thẳng
        }
    }

    // ------ RALLY POINT INTERACTION ------
    public void EnableSetRallyPointMode()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.RequestSetRallyPoint(this);
            // Không tự động ẩn bảng upgrade nữa, sẽ để BuildManager lo việc ẩn khi set thành công
        }
    }

    // Hàm này được BuildManager gọi ngay khi người chơi bấm click xuống màn hình MÀ KHÔNG PHẢI VÀO UI
    public bool UpdateRallyPoint(Vector2 newPosition)
    {
        Vector3 newPos3D = new Vector3(newPosition.x, newPosition.y, transform.position.z);

        if (Vector2.Distance(transform.position, newPosition) > _towerRange)
        {
            return false;
        }

        if (LevelManager.Instance != null)
        {
            Vector3 clampedPos = LevelManager.Instance.ClampPositionToPath(newPos3D);
            if (clampedPos != newPos3D)
            {
                return false;
            }
        }

        if (_rallyPoint != null)
        {
            _rallyPoint.position = newPos3D;
        }

        // Kêu gọi TẤT CẢ lính hiện có điều quân ra vị trí mới
        foreach (var troop in _spawnedTroops)
        {
            if (troop != null)
            {
                TroopManager troopManager = troop.GetComponent<TroopManager>();
                if (troopManager != null && !troopManager.IsDead && _rallyPoint != null)
                {
                    Vector3 rallyPos = _rallyPoint.position + (Vector3)UnityEngine.Random.insideUnitCircle * 0.5f;
                    AssignRallyPointToTroop(troopManager, troop.transform.position, rallyPos);
                }
            }
        }
        return true;
    }

    public bool IsValidRallyPoint(Vector2 position)
    {
        Vector3 newPos3D = new Vector3(position.x, position.y, transform.position.z);

        if (Vector2.Distance(transform.position, position) > _towerRange)
        {
            return false;
        }

        if (LevelManager.Instance != null)
        {
            Vector3 clampedPos = LevelManager.Instance.ClampPositionToPath(newPos3D);
            if (clampedPos != newPos3D)
            {
                return false;
            }
        }

        return true;
    }

    private void AssignRallyPointToTroop(TroopManager troopManager, Vector3 startPos, Vector3 rallyPos)
    {
        if (troopManager == null) return;

        Vector3 towerPos = transform.position;
        Vector3? detourPoint = null;

        // Nếu lính phải di chuyển từ dưới lên trên (đi ngang qua thân tháp)
        if (rallyPos.y > towerPos.y + 0.1f && startPos.y < towerPos.y + 0.1f)
        {
            float sign = (rallyPos.x >= towerPos.x) ? 1f : -1f;
            detourPoint = towerPos + new Vector3(sign * 1.8f, -0.2f, 0f);
        }
        // Nếu lính phải di chuyển từ trên xuống dưới
        else if (rallyPos.y < towerPos.y + 0.1f && startPos.y > towerPos.y + 0.1f)
        {
            float sign = (rallyPos.x >= towerPos.x) ? 1f : -1f;
            detourPoint = towerPos + new Vector3(sign * 0.8f, 0.4f, 0f);
        }

        troopManager.MoveToRallyPoint(rallyPos, detourPoint);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _towerRange);
    }
#endif
}
