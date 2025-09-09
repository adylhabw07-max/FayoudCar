using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioOcclusion : MonoBehaviour
{
    public Transform listener; // usually Camera.main.transform
    public LayerMask occlusionMask;
    public float maxDistance = 80f;
    public float occlusionAttack = 0.1f;

    private AudioSource src;
    private float occlusion = 0f;
    private float velocity = 0f;

    void Awake() { src = GetComponent<AudioSource>(); if (listener == null && Camera.main != null) listener = Camera.main.transform; }

    void Update()
    {
        if (listener == null || src == null) return;
        float dist = Vector3.Distance(transform.position, listener.position);
        if (dist > maxDistance) { SetOcclusion(1f); return; } // far -> soft
        Vector3 dir = (listener.position - transform.position).normalized;
        if (Physics.Raycast(transform.position, dir, out RaycastHit hit, dist, occlusionMask))
        {
            SetOcclusion(1f);
        }
        else SetOcclusion(0f);
    }

    void SetOcclusion(float target)
    {
        occlusion = Mathf.SmoothDamp(occlusion, target, ref velocity, occlusionAttack);
        // apply lowpass via mixer/exposed parameter or reduce volume/pitch
        src.volume = Mathf.Clamp01(1f - occlusion * 0.6f);
        // if you have an AudioLowPassFilter component, adjust its cutoff:
        var lpf = GetComponent<AudioLowPassFilter>();
        if (lpf != null) lpf.cutoffFrequency = Mathf.Lerp(22000f, 3000f, occlusion);
    }
}