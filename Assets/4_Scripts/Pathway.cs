using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public class Pathway : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform startPoint;
    public Transform[] waypoints;

    private Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public bool IsPointOnPath(Vector2 point)
    {
        if (_collider == null)
            _collider = GetComponent<Collider2D>();

        if (_collider == null) return false;
        return _collider.OverlapPoint(point);
    }

    public Vector3 ClampPosition(Vector3 position)
    {
        if (_collider == null)
            _collider = GetComponent<Collider2D>();

        if (_collider == null) return position;

        Vector2 closest = _collider.ClosestPoint(position);
        return new Vector3(closest.x, closest.y, position.z);
    }

    public Vector2[] GetWaypoints()
    {
        List<Vector2> wpList = new List<Vector2>();
        if (startPoint != null) wpList.Add(startPoint.position);

        if (waypoints != null)
        {
            foreach (var wp in waypoints)
            {
                if (wp != null) wpList.Add(wp.position);
            }
        }
        return wpList.ToArray();
    }
}
