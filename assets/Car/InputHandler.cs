using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance { get; private set; }

    [HideInInspector] public float steer;   // -1..1
    [HideInInspector] public float throttle; // 0..1
    [HideInInspector] public float brake;    // 0..1
    [HideInInspector] public bool handbrake;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    void Update()
    {
        // Keyboard fallback for development
        steer = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");
        throttle = Mathf.Clamp01(vert > 0 ? vert : 0);
        brake = Mathf.Clamp01(vert < 0 ? -vert : 0);
        handbrake = Input.GetKey(KeyCode.Space);
    }

    // Call these from UI onPointerDown / Up for mobile controls
    public void SetSteer(float value) => steer = Mathf.Clamp(value, -1f, 1f);
    public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
    public void SetBrake(float value) => brake = Mathf.Clamp01(value);
    public void SetHandbrake(bool value) => handbrake = value;
}