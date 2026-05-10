using UnityEngine;
using System.Collections.Generic;

public class Pathway : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform startPoint;
    public Transform[] waypoints;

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
