using System.Collections.Generic;
using UnityEngine;

// بسيط جدا — يحول مجموعة Waypoints (GameObjects) إلى mesh طريق أو spline
[RequireComponent(typeof(LineRenderer))]
public class RoadGenerator : MonoBehaviour
{
    public Transform waypointsParent; // parent holding WP_x transforms
    public float roadWidth = 8f;

    public void BuildRoadFromWaypoints()
    {
        if (waypointsParent == null) return;
        var points = new List<Vector3>();
        foreach (Transform t in waypointsParent)
        {
            points.Add(t.position);
        }
        var lr = GetComponent<LineRenderer>();
        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());
        lr.widthMultiplier = roadWidth;
        // For a production-ready road use third-party tools (EasyRoads, RoadArchitect) or custom mesh builder
    }
}