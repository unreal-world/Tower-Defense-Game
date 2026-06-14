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


    private TroopManager _cachedTroopManager;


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
        if (LevelManager.Instance == null || LevelManager.Instance.walkableAreaCollider == null)
            return;

        if (_rallyPoint == null)
            return;

        Vector2 towerPos = transform.position;
        Vector2 closestPoint = LevelManager.Instance.ClampPositionToPath(towerPos);

        // Đẩy Rally Point sâu vào trong đường đi một chút (tránh nằm ngay mép rìa sát tháp)
        Vector2 pushDirection = (closestPoint - towerPos).normalized;
        Vector2 deeperPoint = closestPoint + pushDirection * 1.5f; // Đẩy vào 1.5 unit
        closestPoint = LevelManager.Instance.ClampPositionToPath(deeperPoint);

        // Đảm bảo điểm cắm cờ không vượt quá tầm bắn của tháp
        if (Stats != null && Vector2.Distance(towerPos, closestPoint) > Stats.attackRange)
        {
            Vector2 direction = (closestPoint - towerPos).normalized;
            closestPoint = towerPos + direction * Stats.attackRange;
            // Clamp lại lần cuối để chắc chắn vẫn nằm trên đường
            closestPoint = LevelManager.Instance.ClampPositionToPath(closestPoint);
        }

        _rallyPoint.position = new Vector3(closestPoint.x, closestPoint.y, _rallyPoint.position.z);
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
        if (Stats == null) return false;

        if (Vector2.Distance(transform.position, newPosition) > Stats.attackRange)
        {
            return false;
        }

        if (LevelManager.Instance != null && !LevelManager.Instance.IsPointOnPath(newPosition))
        {
            return false;
        }

        Vector3 newPos3D = new Vector3(newPosition.x, newPosition.y, transform.position.z);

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
        if (Stats == null) return false;

        if (Vector2.Distance(transform.position, position) > Stats.attackRange)
        {
            return false;
        }

        if (LevelManager.Instance != null)
        {
            return LevelManager.Instance.IsPointOnPath(position);
        }

        return false;
    }

    private void AssignRallyPointToTroop(TroopManager troopManager, Vector3 startPos, Vector3 rallyPos)
    {
        if (troopManager == null) return;

        Vector3? detourPoint = FindDetourAroundPlaceForTower(startPos, rallyPos);
        troopManager.MoveToRallyPoint(rallyPos, detourPoint);
    }

    /// <summary>
    /// Dùng Physics2D.Linecast kiểm tra xem đường thẳng từ startPos đến endPos
    /// có thực sự cắt qua collider của PlaceForTower nào không.
    /// Nếu có, tính 1 điểm detour né vòng qua obstacle đó.
    /// </summary>
    private Vector3? FindDetourAroundPlaceForTower(Vector3 startPos, Vector3 endPos)
    {
        Vector2 start2D = startPos;
        Vector2 end2D = endPos;

        RaycastHit2D[] hits = Physics2D.LinecastAll(start2D, end2D);

        // Tìm PlaceForTower collider đầu tiên chắn đường (gần startPos nhất)
        Collider2D blockingCollider = null;
        float closestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit.collider == null) continue;
            PlaceForTower place = hit.collider.GetComponent<PlaceForTower>();
            if (place == null) place = hit.collider.GetComponentInParent<PlaceForTower>();
            if (place == null) continue;

            float dist = Vector2.Distance(start2D, hit.point);
            if (dist < closestDist)
            {
                closestDist = dist;
                blockingCollider = hit.collider;
            }
        }

        // Không có PlaceForTower nào chắn đường → đi thẳng
        if (blockingCollider == null) return null;

        // Tính detour point né vòng qua obstacle
        Vector2 obstacleCenter = blockingCollider.bounds.center;
        float halfW = blockingCollider.bounds.extents.x;
        float margin = 0.4f; // Khoảng cách đệm để lính không sát mép

        // Chọn bên trái hoặc bên phải obstacle (bên nào gần rallyPos hơn)
        float leftX = obstacleCenter.x - halfW - margin;
        float rightX = obstacleCenter.x + halfW + margin;

        float distLeftToEnd = Mathf.Abs(leftX - end2D.x);
        float distRightToEnd = Mathf.Abs(rightX - end2D.x);

        float detourX = distLeftToEnd <= distRightToEnd ? leftX : rightX;

        // Y của detour point: lấy Y gần vị trí bắt đầu để lính rẽ sang bên trước rồi tiếp tục đi lên/xuống
        float detourY = startPos.y;

        return new Vector3(detourX, detourY, startPos.z);
    }


    private TroopManager TroopPrefabManager
    {
        get
        {
            if (_cachedTroopManager == null && _troopPrefab != null)
            {
                _cachedTroopManager = _troopPrefab.GetComponent<TroopManager>();
            }
            return _cachedTroopManager;
        }
    }

    // Override IStatsProvider to return Troop stats instead of Tower stats
    public override string GetName() => TroopPrefabManager != null ? TroopPrefabManager.GetName() : base.GetName();
    public override string GetUnitType() => TroopPrefabManager != null ? TroopPrefabManager.GetUnitType() : base.GetUnitType();
    public override Sprite GetAvatar() => TroopPrefabManager != null ? TroopPrefabManager.GetAvatar() : base.GetAvatar();
    public override bool HasHP() => TroopPrefabManager != null ? TroopPrefabManager.HasHP() : base.HasHP();
    public override float GetCurrentHP() => TroopPrefabManager != null ? TroopPrefabManager.GetMaxHP() : base.GetCurrentHP();
    public override float GetMaxHP() => TroopPrefabManager != null ? TroopPrefabManager.GetMaxHP() : base.GetMaxHP();
    public override float GetMinDamage() => TroopPrefabManager != null ? TroopPrefabManager.GetMinDamage() : base.GetMinDamage();
    public override float GetMaxDamage() => TroopPrefabManager != null ? TroopPrefabManager.GetMaxDamage() : base.GetMaxDamage();
    public override float GetAttackSpeed() => TroopPrefabManager != null ? TroopPrefabManager.GetAttackSpeed() : base.GetAttackSpeed();
    public override float GetAttackRange() => 0f; // Hide the range from the stats board
    public override DamageType GetDamageType() => TroopPrefabManager != null ? TroopPrefabManager.GetDamageType() : base.GetDamageType();
    public override float GetPhysicalResistance() => TroopPrefabManager != null ? TroopPrefabManager.GetPhysicalResistance() : base.GetPhysicalResistance();
    public override float GetMagicResistance() => TroopPrefabManager != null ? TroopPrefabManager.GetMagicResistance() : base.GetMagicResistance();
    public override float GetCritRate() => TroopPrefabManager != null ? TroopPrefabManager.GetCritRate() : base.GetCritRate();
    public override float GetCritDamage() => TroopPrefabManager != null ? TroopPrefabManager.GetCritDamage() : base.GetCritDamage();

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        if (Stats != null)
        {
            Gizmos.DrawWireSphere(transform.position, Stats.attackRange);
        }
    }
#endif
}
