using UnityEngine;

[CreateAssetMenu(fileName = "MapConfig", menuName = "FayoudCar/MapConfig", order = 100)]
public class MapConfig : ScriptableObject
{
    [Header("Chunk Settings")]
    public float chunkLength = 500f; // طول كل قطعة طريق بالمتر
    public int preloadChunks = 2;     // عدد القطع المحملة قبل الموضع الحالي
    public int postloadChunks = 3;    // عدد القطع التي تحمل بعد الموضع الحالي

    [Header("Traffic")]
    public int maxTrafficPerChunk = 12;
    public float trafficSpawnInterval = 4f;

    [Header("General")]
    public string mapName = "Cairo-Alex Road";
}