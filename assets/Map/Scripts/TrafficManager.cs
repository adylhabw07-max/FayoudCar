using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    public Transform trafficParent;
    public GameObject[] trafficPrefabs; // assign car prefabs

    // spawn a traffic car at position with rotation and assign waypoint path
    public GameObject SpawnTrafficCar(Vector3 pos, Quaternion rot, Transform[] waypoints)
    {
        if (trafficPrefabs == null || trafficPrefabs.Length == 0) return null;
        var prefab = trafficPrefabs[Random.Range(0, trafficPrefabs.Length)];
        var go = Instantiate(prefab, pos, rot, trafficParent);
        var ai = go.GetComponent<TrafficAIController>();
        if (ai != null) ai.SetWaypoints(waypoints);
        return go;
    }
}