using UnityEngine;

public class AmbientAudioController : MonoBehaviour
{
    public AudioClip ambientClip;
    public float volume = 0.6f;
    public bool loop = true;
    public AudioMixerGroup mixerGroup;

    private AudioSource src;

    void Awake()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.clip = ambientClip;
        src.loop = loop;
        src.spatialBlend = 0f; // 2D ambient (global)
        src.playOnAwake = false;
        src.volume = volume;
        if (mixerGroup != null) src.outputAudioMixerGroup = mixerGroup;
    }

    void Start() { if (ambientClip != null) src.Play(); }
}