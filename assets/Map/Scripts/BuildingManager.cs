using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public GameObject[] buildingPrefabs; // assign modular building prefabs
    public Transform buildingsParent;

    public void LoadBuildingsAlong(Transform roadParent)
    {
        // simplistic: scatter buildings along road segments
        if (roadParent == null) return;
        foreach (Transform chunk in roadParent)
        {
            // place few buildings randomly on sides
            for (int i = 0; i < 3; i++)
            {
                if (Random.value < 0.5f) continue;
                var prefab = buildingPrefabs[Random.Range(0, buildingPrefabs.Length)];
                var pos = chunk.position + new Vector3(Random.Range(-40f, -10f), 0, Random.Range(-200f, 200f));
                var go = Instantiate(prefab, pos, Quaternion.Euler(0, Random.Range(0f,360f),0), buildingsParent);
                // minor random scale to add variety
                float s = Random.Range(0.9f, 1.2f);
                go.transform.localScale *= s;
            }
        }
    }
}