using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    [SerializeField] private int _initialCurrency = 1000;

    public Transform startPoint;
    public Transform[] path;

    [Header("Path Constraints")]
    public float maxPathWidth = 1f;

    public int currency { get; private set; }

    // --- Quản lý Enemy tấn công bất kỳ target nào (Troop, Player, v.v.) ---
    private Dictionary<Transform, EnemyManager> _targetAttackers = new Dictionary<Transform, EnemyManager>();

    private Vector2[] _cachedWaypoints;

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
        if (path == null) return;
        List<Vector2> wp = new List<Vector2>();
        if (startPoint != null) wp.Add(startPoint.position);
        foreach (var p in path)
        {
            if (p != null) wp.Add(p.position);
        }
        _cachedWaypoints = wp.ToArray();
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

    public Vector3 ClampPositionToPath(Vector3 currentPosition, float width = -1f)
    {
        if (_cachedWaypoints == null || _cachedWaypoints.Length < 2) return currentPosition;

        float targetWidth = width >= 0f ? width : maxPathWidth;
        float targetWidthSqr = targetWidth * targetWidth;

        Vector2 pos2D = currentPosition;
        Vector2 closestPoint = Vector2.zero;
        float minDistanceSqr = float.MaxValue;

        for (int i = 0; i < _cachedWaypoints.Length - 1; i++)
        {
            Vector2 p1 = _cachedWaypoints[i];
            Vector2 p2 = _cachedWaypoints[i + 1];

            Vector2 pointOnSegment = GetClosestPointOnSegment(p1, p2, pos2D);
            float distSqr = (pos2D - pointOnSegment).sqrMagnitude;
            if (distSqr < minDistanceSqr)
            {
                minDistanceSqr = distSqr;
                closestPoint = pointOnSegment;
            }
        }

        // So sánh bằng bình phương khoảng cách để tránh lệnh căn bậc 2 đắt đỏ
        if (minDistanceSqr <= targetWidthSqr)
        {
            return currentPosition;
        }

        Vector2 direction = (pos2D - closestPoint).normalized;
        Vector2 clampedPos = closestPoint + direction * targetWidth;

        return new Vector3(clampedPos.x, clampedPos.y, currentPosition.z);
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

        List<Vector2> waypoints = new List<Vector2>();
        if (startPoint != null) waypoints.Add(startPoint.position);
        if (path != null)
        {
            foreach (var p in path) if (p != null) waypoints.Add(p.position);
        }

        if (waypoints.Count < 2) return;

        // Vẽ các khối cầu dọc theo đường nối để tạo hình ảnh "ống trụ" giới hạn đi lại
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            Vector2 p1 = waypoints[i];
            Vector2 p2 = waypoints[i + 1];

            float dist = Vector2.Distance(p1, p2);
            // Cứ mỗi đoạn ngắn bằng maxPathWidth, ta vẽ 1 vòng tròn
            int stepCount = Mathf.CeilToInt(dist / Mathf.Max(0.1f, maxPathWidth));
            stepCount = Mathf.Clamp(stepCount, 1, 100); // Ngăn không bị lag scene

            for (int j = 0; j <= stepCount; j++)
            {
                float t = (float)j / stepCount;
                Vector3 pointOnLine = Vector3.Lerp((Vector3)p1, (Vector3)p2, t);
                Gizmos.DrawWireSphere(pointOnLine, maxPathWidth);
            }
        }
    }
#endif
}
