using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Mixer")]
    public AudioMixer mainMixer; // assign FayoudMixer in inspector

    [Header("Snapshots")]
    public AudioMixerSnapshot snapshotExterior;
    public AudioMixerSnapshot snapshotInterior;
    public AudioMixerSnapshot snapshotTunnel;

    [Header("Global volumes (0..1)")]
    [Range(0f,1f)] public float masterVolume = 1f;
    [Range(0f,1f)] public float musicVolume = 0.6f;
    [Range(0f,1f)] public float sfxVolume = 1f;

    private Dictionary<string, SoundProfile> profiles = new Dictionary<string, SoundProfile>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    void Start()
    {
        ApplyVolumes();
    }

    public void ApplyVolumes()
    {
        if (mainMixer != null)
        {
            mainMixer.SetFloat("MasterVolume", LinearToDecibel(masterVolume));
            mainMixer.SetFloat("MusicVolume", LinearToDecibel(musicVolume));
            mainMixer.SetFloat("SFXVolume", LinearToDecibel(sfxVolume));
        }
    }

    float LinearToDecibel(float lin)
    {
        lin = Mathf.Clamp01(lin);
        if (lin <= 0.0001f) return -80f;
        return 20f * Mathf.Log10(lin);
    }

    public void RegisterProfile(string id, SoundProfile profile)
    {
        if (string.IsNullOrEmpty(id) || profile == null) return;
        profiles[id] = profile;
    }

    public SoundProfile GetProfile(string id)
    {
        if (profiles.ContainsKey(id)) return profiles[id];
        return null;
    }

    public void TransitionToInterior(float time = 0.3f)
    {
        if (snapshotInterior != null) snapshotInterior.TransitionTo(time);
    }
    public void TransitionToExterior(float time = 0.3f)
    {
        if (snapshotExterior != null) snapshotExterior.TransitionTo(time);
    }
    public void TransitionToTunnel(float time = 0.3f)
    {
        if (snapshotTunnel != null) snapshotTunnel.TransitionTo(time);
    }

    // helper to assign AudioSource to mixer group by path (SFX/Engine etc.)
    public AudioMixerGroup FindMixerGroup(string path)
    {
        if (mainMixer == null) return null;
        var groups = mainMixer.FindMatchingGroups(path);
        if (groups != null && groups.Length > 0) return groups[0];
        return null;
    }
}