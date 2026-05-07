using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PathDefinition
{
    public float pathWidth = 1f;
    public Transform startPoint;
    public Transform[] waypoints;
    public Vector2[] cachedWaypoints { get; private set; }

    public void CacheWaypoints()
    {
        List<Vector2> wp = new List<Vector2>();
        if (startPoint != null) wp.Add(startPoint.position);
        if (waypoints != null)
        {
            foreach (var p in waypoints)
            {
                if (p != null) wp.Add(p.position);
            }
        }
        cachedWaypoints = wp.ToArray();
    }
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    [SerializeField] private int _initialCurrency = 1000;

    public PathDefinition[] paths;

    public int currency { get; private set; }

    // --- Quản lý Enemy tấn công bất kỳ target nào (Troop, Player, v.v.) ---
    private Dictionary<Transform, EnemyManager> _targetAttackers = new Dictionary<Transform, EnemyManager>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        currency = _initialCurrency;
        CacheWaypoints();
    }

    private void CacheWaypoints()
    {
        if (paths == null) return;
        foreach (var pathDef in paths)
        {
            if (pathDef != null)
            {
                pathDef.CacheWaypoints();
            }
        }
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
    }

    public bool SpendCurrency(int amount)
    {
        if (currency >= amount)
        {
            currency -= amount;
            return true;
        }
        else
        {
            Debug.Log("Not enough currency!");
            return false;
        }
    }

    /// Hủy đăng ký Enemy đang tấn công target
    public void RemoveAttacker(Transform target, EnemyManager enemy)
    {
        if (_targetAttackers.ContainsKey(target) && _targetAttackers[target] == enemy)
        {
            _targetAttackers.Remove(target);
        }
    }

    // Hàm này CHỈ ĐỂ KIỂM TRA, tuyệt đối không ghi sổ
    public bool IsTargetAvailable(Transform target, EnemyManager enemy)
    {
        if (!_targetAttackers.ContainsKey(target))
        {
            return true; // Rảnh
        }

        if (_targetAttackers[target] == enemy)
        {
            return true; // Chính mình đang đánh
        }

        return false; // Bị đứa khác đánh
    }

    // Hàm này CHỈ ĐỂ KHÓA MỤC TIÊU sau khi đã chốt sổ
    public void LockTarget(Transform target, EnemyManager enemy)
    {
        _targetAttackers[target] = enemy;
    }

    public Vector3 ClampPositionToPath(Vector3 currentPosition, float width = -1f, int pathIndex = -1)
    {
        if (paths == null || paths.Length == 0) return currentPosition;

        Vector2 pos2D = currentPosition;
        Vector2 closestPoint = Vector2.zero;
        float minDistanceSqr = float.MaxValue;
        PathDefinition closestPathDef = null;

        for (int pIndex = 0; pIndex < paths.Length; pIndex++)
        {
            if (pathIndex >= 0 && pIndex != pathIndex) continue;

            var pathDef = paths[pIndex];
            if (pathDef == null || pathDef.cachedWaypoints == null || pathDef.cachedWaypoints.Length < 2) continue;

            for (int i = 0; i < pathDef.cachedWaypoints.Length - 1; i++)
            {
                Vector2 p1 = pathDef.cachedWaypoints[i];
                Vector2 p2 = pathDef.cachedWaypoints[i + 1];

                Vector2 pointOnSegment = GetClosestPointOnSegment(p1, p2, pos2D);
                float distSqr = (pos2D - pointOnSegment).sqrMagnitude;
                if (distSqr < minDistanceSqr)
                {
                    minDistanceSqr = distSqr;
                    closestPoint = pointOnSegment;
                    closestPathDef = pathDef;
                }
            }
        }

        if (closestPathDef != null)
        {
            float targetWidth = width >= 0f ? width : closestPathDef.pathWidth;
            float targetWidthSqr = targetWidth * targetWidth;

            // So sánh bằng bình phương khoảng cách để tránh lệnh căn bậc 2 đắt đỏ
            if (minDistanceSqr <= targetWidthSqr)
            {
                return currentPosition;
            }

            Vector2 direction = (pos2D - closestPoint).normalized;
            Vector2 clampedPos = closestPoint + direction * targetWidth;

            return new Vector3(clampedPos.x, clampedPos.y, currentPosition.z);
        }

        return currentPosition;
    }

    private Vector2 GetClosestPointOnSegment(Vector2 lineStart, Vector2 lineEnd, Vector2 point)
    {
        Vector2 lineDirection = lineEnd - lineStart;
        float segmentLength = lineDirection.magnitude;
        if (segmentLength <= 0f) return lineStart;

        lineDirection.Normalize();

        Vector2 pointVector = point - lineStart;
        float dotProduct = Vector2.Dot(pointVector, lineDirection);

        if (dotProduct <= 0) return lineStart;
        else if (dotProduct >= segmentLength) return lineEnd;
        else return lineStart + lineDirection * dotProduct;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Hàm này giúp bạn NHÌN THẤY độ rộng của đường đi trực tiếp trên Scene
        Gizmos.color = new Color(0f, 1f, 0f, 0.5f); // Màu xanh lá mờ

        if (paths == null) return;

        foreach (var pathDef in paths)
        {
            if (pathDef == null) continue;

            List<Vector2> waypoints = new List<Vector2>();
            if (pathDef.startPoint != null) waypoints.Add(pathDef.startPoint.position);
            if (pathDef.waypoints != null)
            {
                foreach (var p in pathDef.waypoints) if (p != null) waypoints.Add(p.position);
            }

            if (waypoints.Count < 2) continue;

            float currentPathWidth = pathDef.pathWidth;

            // Vẽ các khối cầu dọc theo đường nối để tạo hình ảnh "ống trụ" giới hạn đi lại
            for (int i = 0; i < waypoints.Count - 1; i++)
            {
                Vector2 p1 = waypoints[i];
                Vector2 p2 = waypoints[i + 1];

                float dist = Vector2.Distance(p1, p2);
                // Cứ mỗi đoạn ngắn bằng currentPathWidth, ta vẽ 1 vòng tròn
                int stepCount = Mathf.CeilToInt(dist / Mathf.Max(0.1f, currentPathWidth));
                stepCount = Mathf.Clamp(stepCount, 1, 100); // Ngăn không bị lag scene

                for (int j = 0; j <= stepCount; j++)
                {
                    float t = (float)j / stepCount;
                    Vector3 pointOnLine = Vector3.Lerp((Vector3)p1, (Vector3)p2, t);
                    Gizmos.DrawWireSphere(pointOnLine, currentPathWidth);
                }
            }
        }
    }
#endif
}
