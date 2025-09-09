using UnityEngine;

[RequireComponent(typeof(AdvancedCarController))]
public class TireAudioController : MonoBehaviour
{
    public SoundProfile profile;
    public AudioMixerGroup tireMixerGroup;

    [Header("Skid params")]
    public float skidThreshold = 0.4f; // lateral slip threshold to start skid
    public float skidVolumeMax = 1.0f;

    private AdvancedCarController car;
    private AudioSource skidSource;

    void Awake()
    {
        car = GetComponent<AdvancedCarController>();
        var go = new GameObject("SkidSource");
        go.transform.parent = transform;
        skidSource = go.AddComponent<AudioSource>();
        skidSource.loop = true;
        skidSource.playOnAwake = false;
        skidSource.spatialBlend = 1f;
        skidSource.dopplerLevel = 0.5f;
        if (tireMixerGroup != null) skidSource.outputAudioMixerGroup = tireMixerGroup;
        if (profile != null && profile.tireSkidAsphalt != null) skidSource.clip = profile.tireSkidAsphalt;
    }

    void Start() { skidSource.Play(); }

    void Update()
    {
        // naive approach: use wheelCollider side slip if available. We'll check RL wheel example.
        float estimatedSlip = 0f;
        if (car != null && car.stats != null)
        {
            // if WheelCollider data available: use wc.GetGroundHit to access sidewaysSlip
            // fallback: measure sharp braking / throttle changes
            // For demo keep idle small value
            estimatedSlip = Mathf.Abs(car.GetEngineRPM() / car.stats.maxEngineRPM - 0.5f);
        }

        float t = Mathf.InverseLerp(skidThreshold, 1.0f, estimatedSlip);
        skidSource.volume = Mathf.Clamp01(t * skidVolumeMax);
        skidSource.pitch = 0.9f + t * 0.6f;
    }
}