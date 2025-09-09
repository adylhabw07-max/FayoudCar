using UnityEngine;

public class MapStreaming : MonoBehaviour
{
    public Transform player;
    public MapManager mapManager;
    public float checkInterval = 0.5f;
    private float timer = 0f;

    void Update()
    {
        if (player == null || mapManager == null) return;
        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;
        mapManager.Update(); // call update logic (or make UpdateChunks public and call it)
    }
}