using UnityEngine;

/// <summary>
/// Multi-layer RPM-based engine audio (Unity-only solution).
/// Assign several AudioSources (looping) ordered low->high. Layers crossfade by gaussian weight.
/// For maximum realism use FMOD/Wwise with real engine samples.
/// </summary>
[RequireComponent(typeof(AdvancedCarController))]
public class EngineSoundAdvanced : MonoBehaviour
{
    [Tooltip("Assign AudioSources in order low..high (each with a looping clip)")]
    public AudioSource[] rpmLayers;

    [Tooltip("Base pitch applied")]
    public float basePitch = 0.9f;
    [Tooltip("Pitch range added with RPM")]
    public float pitchRange = 1.6f;
    [Tooltip("Smoothing time for volume transitions")]
    public float smoothTime = 0.08f;

    private AdvancedCarController car;
    private float[] layerVolumes;
    private float[] layerVel;

    void Start()
    {
        car = GetComponent<AdvancedCarController>();
        if (rpmLayers == null || rpmLayers.Length == 0)
        {
            Debug.LogWarning("[EngineSoundAdvanced] rpmLayers not assigned on " + gameObject.name);
            return;
        }
        layerVolumes = new float[rpmLayers.Length];
        layerVel = new float[rpmLayers.Length];
        foreach (var s in rpmLayers)
        {
            if (s == null) continue;
            s.loop = true;
            s.playOnAwake = false;
            s.volume = 0f;
            s.Play();
        }
    }

    void Update()
    {
        if (car == null || rpmLayers == null || rpmLayers.Length == 0) return;
        float rpm = car.GetEngineRPM();
        float norm = Mathf.Clamp01(rpm / car.stats.maxEngineRPM);

        int n = rpmLayers.Length;
        for (int i = 0; i < n; i++)
        {
            float center = (float)i / Mathf.Max(1, n - 1);
            float width = 1f / Mathf.Max(1, (n - 1)) * 1.2f;
            float weight = Mathf.Exp(-Mathf.Pow((norm - center) / width, 2f));
            float targetVol = Mathf.Clamp01(weight);
            layerVolumes[i] = Mathf.SmoothDamp(layerVolumes[i], targetVol, ref layerVel[i], smoothTime);
            if (rpmLayers[i] != null)
            {
                rpmLayers[i].volume = layerVolumes[i];
                rpmLayers[i].pitch = basePitch + norm * pitchRange;
            }
        }
    }
}