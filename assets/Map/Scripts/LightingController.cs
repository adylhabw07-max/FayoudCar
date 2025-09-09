using UnityEngine;

public class LightingController : MonoBehaviour
{
    public Light sun;
    public float dayLength = 120f; // مدة اليوم بالثواني
    private float time;

    void Update()
    {
        time += Time.deltaTime / dayLength;
        float angle = time * 360f;
        sun.transform.rotation = Quaternion.Euler(angle, 0, 0);
    }
}