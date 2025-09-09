using UnityEngine;

public class TrafficSpawner : MonoBehaviour
{
    public GameObject[] cars;  // Prefabs للسيارات NPC
    public Transform[] lanes;  // مسارات الطريق
    public float spawnInterval = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnTraffic();
            timer = 0;
        }
    }

    void SpawnTraffic()
    {
        int laneIndex = Random.Range(0, lanes.Length);
        GameObject car = Instantiate(
            cars[Random.Range(0, cars.Length)],
            lanes[laneIndex].position + Vector3.forward * Random.Range(-50, 50),
            Quaternion.identity
        );
        car.AddComponent<Rigidbody>().velocity = Vector3.forward * Random.Range(20f, 40f);
    }
}