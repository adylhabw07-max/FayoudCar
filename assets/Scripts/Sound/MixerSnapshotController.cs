using UnityEngine;
using UnityEngine.Audio;

public class MixerSnapshotController : MonoBehaviour
{
    public AudioMixer mixer;
    public string exteriorSnapshot = "Exterior";
    public string interiorSnapshot = "Interior";
    public string tunnelSnapshot = "Tunnel";

    public void ToInterior(float t = 0.3f)
    {
        var s = FindSnapshot(interiorSnapshot);
        if (s != null) s.TransitionTo(t);
    }
    public void ToExterior(float t = 0.3f) { var s = FindSnapshot(exteriorSnapshot); if (s != null) s.TransitionTo(t); }
    public void ToTunnel(float t = 0.3f) { var s = FindSnapshot(tunnelSnapshot); if (s != null) s.TransitionTo(t); }

    AudioMixerSnapshot FindSnapshot(string name)
    {
        if (mixer == null) return null;
        foreach (var s in mixer.snapshots)
            if (s.name == name) return s;
        return null;
    }
}