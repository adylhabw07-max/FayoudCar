using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class EngineAudioController : MonoBehaviour
{
    [Header("Profile")]
    public string carId;                  // id used to register/get profile
    public SoundProfile profile;          // optional: assign directly
    [Header("Runtime settings")]
    public float basePitch = 0.95f;
    public float pitchRange = 1.6f;
    [Range(1,6)] public int layerCount = 4;

    [Header("Mixer")]
    public AudioMixerGroup engineMixerGroup; // assign via Inspector or auto by SoundManager

    private AudioSource[] layerSources;
    private float[] layerVolumes;
    private float[] layerVel;
    private float maxRpm = 7000f;

    void Awake()
    {
        InitLayers();
    }

    void Start()
    {
        if (profile != null) RegisterProfile();
        else
        {
            var prof = SoundManager.Instance?.GetProfile(carId);
            if (prof != null) profile = prof;
        }
        if (profile != null) maxRpm = profile.maxEngineRPM;
        AssignMixerGroup();
        StartAll();
    }

    void InitLayers()
    {
        layerSources = new AudioSource[layerCount];
        layerVolumes = new float[layerCount];
        layerVel = new float[layerCount];
        for (int i = 0; i < layerCount; i++)
        {
            var go = new GameObject("EngineLayer_" + i);
            go.transform.parent = transform;
            var src = go.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 1f; // 3D
            src.dopplerLevel = 1f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = 1f;
            src.maxDistance = 80f;
            layerSources[i] = src;
        }
    }

    void StartAll()
    {
        if (profile == null || profile.engineRpmLayers == null || profile.engineRpmLayers.Length == 0)
        {
            // fallback: do nothing
            return;
        }

        int clips = profile.engineRpmLayers.Length;
        for (int i = 0; i < layerCount; i++)
        {
            int idx = Mathf.Clamp(i, 0, clips - 1);
            layerSources[i].clip = profile.engineRpmLayers[idx];
            layerSources[i].volume = 0f;
            layerSources[i].pitch = profile.basePitch;
            layerSources[i].Play();
        }
    }

    void AssignMixerGroup()
    {
        if (engineMixerGroup != null)
        {
            foreach (var s in layerSources) if (s != null) s.outputAudioMixerGroup = engineMixerGroup;
        }
        else if (!string.IsNullOrEmpty(profile?.engineMixerGroup))
        {
            var mg = SoundManager.Instance?.FindMixerGroup(profile.engineMixerGroup);
            if (mg != null) foreach (var s in layerSources) if (s != null) s.outputAudioMixerGroup = mg;
        }
    }

    // PUBLIC API: call every frame with engineRPM (from controller) and throttle/load (0..1)
    public void UpdateEngineAudio(float rpm, float throttle)
    {
        if (layerSources == null || layerSources.Length == 0) return;
        float norm = Mathf.Clamp01(rpm / maxRpm);
        int n = layerSources.Length;
        for (int i = 0; i < n; i++)
        {
            float center = (float)i / Mathf.Max(1, n - 1);
            float width = 1f / Mathf.Max(1, (n - 1)) * 1.1f;
            float weight = Mathf.Exp(-Mathf.Pow((norm - center) / width, 2f));
            float targetVol = Mathf.Clamp01(weight) * Mathf.Lerp(0.5f, 1.0f, throttle);
            layerVolumes[i] = Mathf.SmoothDamp(layerVolumes[i], targetVol, ref layerVel[i], 0.06f);
            layerSources[i].volume = layerVolumes[i];
            layerSources[i].pitch = (profile != null ? profile.basePitch : basePitch) + norm * (profile != null ? profile.pitchRange : pitchRange);
        }
    }

    public void RegisterProfile()
    {
        if (SoundManager.Instance != null && !string.IsNullOrEmpty(carId) && profile != null)
            SoundManager.Instance.RegisterProfile(carId, profile);
    }

    // apply occlusion lowpass by multiplier (0..1)
    public void SetOcclusionLowpass(float amount)
    {
        // add per-layer lowpass if needed with an AudioLowPassFilter; for demo we'll set pitch reduction as approximation
        for (int i = 0; i < layerSources.Length; i++)
            if (layerSources[i] != null) layerSources[i].pitch = Mathf.Clamp(layerSources[i].pitch * (1f - amount * 0.3f), 0.5f, 3f);
    }
}