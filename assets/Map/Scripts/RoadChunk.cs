using UnityEngine;

// RoadChunk is attached to chunkPrefab. It holds references for local POIs, traffic spawners, and any chunk-specific logic.
public class RoadChunk : MonoBehaviour
{
    public int chunkIndex;
    public MapConfig config;

    public Transform[] poiSpawners; // empty transforms in prefab where POIs (gas, signs) appear
    public TrafficSpawner trafficSpawner;

    public void Initialize(int index, MapConfig cfg)
    {
        chunkIndex = index;
        config = cfg;
        gameObject.SetActive(true);
        // initialize traffic spawner parameters
        if (trafficSpawner != null)
        {
            trafficSpawner.maxTraffic = cfg.maxTrafficPerChunk;
            trafficSpawner.spawnInterval = cfg.trafficSpawnInterval;
            trafficSpawner.StartSpawning();
        }
        // spawn POIs lazily if needed
        SpawnPOIs();
    }

    void SpawnPOIs()
    {
        if (poiSpawners == null) return;
        foreach (var sp in poiSpawners)
        {
            if (sp == null) continue;
            // simple example: spawn gas station prefab if random condition
            if (Random.value < 0.15f)
            {
                // NOTE: assign a GasStation prefab in inspector of chunk prefab
                var gm = GetComponent<RoadChunkPrefabDefaults>();
                if (gm != null && gm.gasStationPrefab != null)
                {
                    Instantiate(gm.gasStationPrefab, sp.position, sp.rotation, transform);
                }
            }
            // signs and other POIs similar
        }
    }
}