using UnityEngine;

/// <summary>
/// Advanced engine audio: blends multiple audio layers (RPM bands) and supports throttle-based load.
/// Attach to car root and assign an array of looping AudioSources ordered low->mid->high.
/// Works without FMOD; for even better results integrate FMOD per docs.
/// </summary>
[RequireComponent(typeof(AdvancedCarController))]
public class EngineSoundAdvanced : MonoBehaviour
{
    public AudioSource[] rpmLayers; // assign N audio sources (low..high)
    public float basePitch = 0.9f;
    public float pitchRange = 1.6f;
    public float smoothTime = 0.08f;

    private AdvancedCarController car;
    private float[] layerVolumes;
    private float[] layerVel;

    void Start()
    {
        car = GetComponent<AdvancedCarController>();
        if (rpmLayers == null || rpmLayers.Length == 0)
        {
            Debug.LogWarning("[EngineSoundAdvanced] No rpmLayers assigned.");
            return;
        }
        layerVolumes = new float[rpmLayers.Length];
        layerVel = new float[rpmLayers.Length];
        foreach (var s in rpmLayers) { s.loop = true; s.playOnAwake = false; s.Play(); }
    }

    void Update()
    {
        if (car == null || rpmLayers == null || rpmLayers.Length == 0) return;
        float rpm = car.GetEngineRPM();
        float norm = Mathf.Clamp01(rpm / car.maxEngineRPM);

        // For each layer compute a gaussian-like weight centered across normalized bands
        int n = rpmLayers.Length;
        for (int i = 0; i < n; i++)
        {
            float center = (float)i / (n - 1);
            // width controls overlap
            float width = 1f / (n - 1) * 1.2f;
            float weight = Mathf.Exp(-Mathf.Pow((norm - center) / width, 2f));
            float targetVol = Mathf.Clamp01(weight);
            // smoothing
            layerVolumes[i] = Mathf.SmoothDamp(layerVolumes[i], targetVol, ref layerVel[i], smoothTime);
            rpmLayers[i].volume = layerVolumes[i];
            rpmLayers[i].pitch = basePitch + norm * pitchRange;
        }
    }
}