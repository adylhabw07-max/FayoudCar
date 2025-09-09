using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple traffic spawner that instantiates prefabs at waypoint positions and gives them a WaypointFollower.
/// Designed for prototyping traffic on the Cairo-Alex road.
/// </summary>
public class TrafficSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject[] trafficPrefabs;
    public float spawnInterval = 6f;
    public int maxTraffic = 20;

    private List<GameObject> live = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (live.Count < maxTraffic && spawnPoints.Length > 0 && trafficPrefabs.Length > 0)
            {
                var sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                var p = trafficPrefabs[Random.Range(0, trafficPrefabs.Length)];
                var go = Instantiate(p, sp.position, sp.rotation);
                live.Add(go);
                // destroy it after long time to avoid memory leak (or use pooling)
                Destroy(go, 300f);
            }
            // cleanup null entries
            live.RemoveAll(x => x == null);
        }
    }
}