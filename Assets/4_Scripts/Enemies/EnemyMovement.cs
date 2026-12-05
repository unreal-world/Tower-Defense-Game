using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public static event Action<int> OnEnemyReachedEndPoint;
    [Header("References")]
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private EnemyManager _enemyManager;

    [Header("Attributes")]
    [SerializeField] private float _moveSpeed = 2f;

    private Transform _waypointTarget; // Mục tiêu là các điểm trên đường đi
    private int _pathIndex = 0;
    private float _baseSpeed;
    private Vector2 _currentDirection; // THÊM DÒNG NÀY: Để nhớ hướng đi hiện tại
    private Transform _moveTarget; // Mục tiêu để đuổi (từ EnemyManager)
    private Pathway _assignedPathway;

    public void SetPathway(Pathway pathway)
    {
        _assignedPathway = pathway;
        SetInitialWaypoint();
    }

    private void Start()
    {
        _baseSpeed = _moveSpeed;
        SetInitialWaypoint();
    }

    private void SetInitialWaypoint()
    {
        if (_waypointTarget != null) return;

        if (_assignedPathway != null && _assignedPathway.waypoints != null && _pathIndex < _assignedPathway.waypoints.Length)
        {
            _waypointTarget = _assignedPathway.waypoints[_pathIndex];
        }
    }

    private void Update()
    {
        // Nếu Manager đang có mục tiêu (đuổi/đánh lính) -> Dừng check chuyển Waypoint
        if (_enemyManager != null && _enemyManager.HasTarget) return;

        // Nếu KHÔNG có lính -> Đi theo đường tuần tra bình thường
        if (_waypointTarget != null)
        {
            if (Vector2.Distance(_waypointTarget.position, transform.position) < 0.15f)
            {
                _pathIndex++;

                if (_assignedPathway == null || _assignedPathway.waypoints == null || _pathIndex >= _assignedPathway.waypoints.Length)
                {
                    OnEnemyReachedEndPoint?.Invoke(1); //Gọi event khi enemy đi tới endPoint
                    EnemySpawner.onEnemyDestroy.Invoke();
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    _waypointTarget = _assignedPathway.waypoints[_pathIndex];
                }
            }
        }
    }

    private void FixedUpdate()
    {
        // Nếu không di chuyển (speed = 0) -> Dừng hẳn, không update direction
        if (_moveSpeed <= 0f)
        {
            _rb.velocity = Vector2.zero;
            return;
        }

        // Nếu có mục tiêu đuổi -> Di chuyển về phía mục tiêu + update direction
        if (_moveTarget != null)
        {
            _currentDirection = (_moveTarget.position - transform.position).normalized;
            _rb.velocity = _currentDirection * _moveSpeed;
            return;
        }

        // Nếu không có mục tiêu đuổi -> Di chuyển theo waypoint
        if (_waypointTarget != null)
        {
            _currentDirection = (_waypointTarget.position - transform.position).normalized;
            _rb.velocity = _currentDirection * _moveSpeed;
        }
    }

    private void LateUpdate()
    {
        if (LevelManager.Instance != null && !IsHeadingToOffPathEndpoint())
        {
            // Trói chặt vị trí của Enemy không cho lọt ra khỏi đường đi
            transform.position = LevelManager.Instance.ClampPositionToPath(transform.position);
        }
    }

    private bool IsHeadingToOffPathEndpoint()
    {
        if (_enemyManager != null && _enemyManager.HasTarget) return false;
        if (_waypointTarget == null || _assignedPathway == null || _assignedPathway.waypoints == null) return false;

        bool isLastWaypoint = _pathIndex >= _assignedPathway.waypoints.Length - 1;
        if (!isLastWaypoint) return false;

        return !LevelManager.Instance.IsPointOnPath(_waypointTarget.position);
    }

    // --- CÁC HÀM TIỆN ÍCH DÀNH CHO ENEMY MANAGER GỌI ---

    public void UpdateSpeed(float newSpeed)
    {
        _moveSpeed = newSpeed;
    }

    public void ResetSpeed()
    {
        _moveSpeed = _baseSpeed;
    }

    // Manager gọi hàm này để đuổi lính
    public void SetMoveTarget(Transform target)
    {
        _moveTarget = target;
    }

    // Xóa mục tiêu đuổi (khi lính ra khỏi tầm phát hiện)
    public void ClearMoveTarget()
    {
        _moveTarget = null;
    }

    // Hàm để set direction (dùng cho animation khi Idle)
    public void SetDirection(Vector2 direction)
    {
        _currentDirection = direction;
    }

    public Vector2 GetDirection()
    {
        // Bây giờ chỉ việc trả về cái hướng mà quái đang thực sự đi!
        return _currentDirection;
    }

}
