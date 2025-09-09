using System.Collections.Generic;
using UnityEngine;

public class AudioPool : MonoBehaviour
{
    public static AudioPool Instance { get; private set; }

    [Header("Pool settings")]
    public AudioSource prefab; // small AudioSource prefab (no playOnAwake)
    public int initialSize = 20;

    private readonly Queue<AudioSource> pool = new Queue<AudioSource>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        for (int i = 0; i < initialSize; i++) CreateOne();
    }

    AudioSource CreateOne()
    {
        var go = Instantiate(prefab, transform);
        go.gameObject.SetActive(false);
        pool.Enqueue(go);
        return go;
    }

    public AudioSource Get()
    {
        if (pool.Count == 0) CreateOne();
        var s = pool.Dequeue();
        s.gameObject.SetActive(true);
        return s;
    }

    public void Return(AudioSource s)
    {
        s.Stop();
        s.clip = null;
        s.gameObject.SetActive(false);
        pool.Enqueue(s);
    }

    // Play one-shot at position with 3D settings
    public AudioSource PlayOneShotAt(AudioClip clip, Vector3 pos, float volume = 1f, float pitch = 1f, int priority = 128)
    {
        var s = Get();
        s.transform.position = pos;
        s.clip = clip;
        s.volume = volume;
        s.pitch = pitch;
        s.priority = priority;
        s.spatialBlend = 1.0f; // 3D
        s.Play();
        StartCoroutine(ReturnAfter(s, clip.length + 0.1f));
        return s;
    }

    System.Collections.IEnumerator ReturnAfter(AudioSource s, float t)
    {
        yield return new WaitForSeconds(t);
        Return(s);
    }
}