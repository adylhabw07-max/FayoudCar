using UnityEngine;

[CreateAssetMenu(fileName = "SoundProfile", menuName = "FayoudCar/SoundProfile", order = 30)]
public class SoundProfile : ScriptableObject
{
    [Header("Engine layers (low -> high)")]
    public AudioClip[] engineRpmLayers; // ordered low..high

    [Header("Engine parameters")]
    public float basePitch = 0.95f;
    public float pitchRange = 1.6f;
    public float maxEngineRPM = 7000f;

    [Header("Tire & Surface SFX")]
    public AudioClip tireRoll;
    public AudioClip tireSkidAsphalt;
    public AudioClip tireSkidGravel;

    [Header("FX")]
    public AudioClip collisionSmall;
    public AudioClip collisionLarge;
    public AudioClip horn;

    [Header("Mix groups names (for inspector help)")]
    public string engineMixerGroup = "SFX/Engine";
    public string tireMixerGroup = "SFX/Tires";
    public string fxMixerGroup = "SFX/FX";
}