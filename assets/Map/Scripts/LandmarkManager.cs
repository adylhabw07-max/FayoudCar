using UnityEngine;

public class LandmarkManager : MonoBehaviour
{
    public GameObject gasStationPrefab;
    public GameObject signPrefab;
    public GameObject buildingPrefab;

    public float spawnDistance = 1000f;
    private float lastSpawnZ = 0f;

    void Update()
    {
        if (Camera.main.transform.position.z > lastSpawnZ + spawnDistance)
        {
            SpawnLandmarks(Camera.main.transform.position.z + 500);
            lastSpawnZ = Camera.main.transform.position.z;
        }
    }

    void SpawnLandmarks(float zPos)
    {
        // محطة بنزين
        Instantiate(gasStationPrefab, new Vector3(50, 0, zPos), Quaternion.identity);

        // لافتة
        Instantiate(signPrefab, new Vector3(-40, 0, zPos + 200), Quaternion.Euler(0, 180, 0));

        // عمارة
        Instantiate(buildingPrefab, new Vector3(100, 0, zPos + 300), Quaternion.identity);
    }
}