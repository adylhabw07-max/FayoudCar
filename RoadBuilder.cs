using System.Collections.Generic;
using UnityEngine;

public class RoadBuilder : MonoBehaviour
{
    public Material roadMaterial;
    public float roadWidth = 10f;

    public void BuildRoad(List<Vector3> points)
    {
        GameObject road = new GameObject("Road");
        LineRenderer lr = road.AddComponent<LineRenderer>();
        lr.material = roadMaterial;
        lr.widthMultiplier = roadWidth;
        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());
    }
}