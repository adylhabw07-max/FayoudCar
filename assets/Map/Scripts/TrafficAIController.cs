using UnityEngine;

[RequireComponent(typeof(AdvancedCarController))]
public class TrafficAIController : MonoBehaviour
{
    public Transform[] waypoints;
    public float followSpeedKPH = 80f;
    public float reachThreshold = 3f;

    private int idx = 0;
    private AdvancedCarController car;

    void Awake() { car = GetComponent<AdvancedCarController>(); }

    public void SetWaypoints(Transform[] wps)
    {
        waypoints = wps;
        idx = 0;
    }

    public void StartDriving()
    {
        enabled = true;
    }

    void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        var target = waypoints[idx].position;
        Vector3 dir = (target - transform.position);
        float dist = dir.magnitude;
        Vector3 forward = transform.forward;
        float angle = Vector3.SignedAngle(forward, dir.normalized, Vector3.up);

        float steer = Mathf.Clamp(angle / 45f, -1f, 1f);
        car.steerInput = steer;

        float currentKPH = car.GetSpeedKPH();
        float throttle = 0f;
        if (currentKPH < followSpeedKPH) throttle = Mathf.Clamp01((followSpeedKPH - currentKPH) / 50f);
        car.throttleInput = throttle;
        car.brakeInput = 0f;

        if (dist < reachThreshold) idx = (idx + 1) % waypoints.Length;
    }
}