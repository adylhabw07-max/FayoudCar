using UnityEngine;

public class GasStationManager : MonoBehaviour
{
    public GameObject gasStationPrefab; // assign prefab
    public Transform stationsParent;

    public void SpawnAt(Vector3 worldPos)
    {
        if (gasStationPrefab == null) return;
        Instantiate(gasStationPrefab, worldPos, Quaternion.identity, stationsParent);
    }

    // Example: spawn some stations along the way based on chunk positions
    public void SpawnAlongRoad(Transform roadParent, float gap=2000f)
    {
        if (roadParent == null) return;
        float z = 0f;
        foreach (Transform chunk in roadParent)
        {
            if (Random.value < 0.15f)
            {
                var pos = chunk.position + new Vector3(Random.Range(-20f, 20f), 0f, Random.Range(-chunk.localScale.z/2f, chunk.localScale.z/2f));
                SpawnAt(pos);
            }
            z += gap;
        }
    }
}