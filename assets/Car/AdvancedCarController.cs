using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AdvancedCarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider wheelFL;
    public WheelCollider wheelFR;
    public WheelCollider wheelRL;
    public WheelCollider wheelRR;

    [Header("Wheel Visuals")]
    public Transform meshFL;
    public Transform meshFR;
    public Transform meshRL;
    public Transform meshRR;

    [Header("Car Stats (SO)")]
    public CarStats stats;

    // inputs (set from InputHandler or UI)
    [HideInInspector] public float steerInput;
    [HideInInspector] public float throttleInput;
    [HideInInspector] public float brakeInput;
    [HideInInspector] public bool handbrake;

    // internals
    private Rigidbody rb;
    private float engineRPM = 0f;
    private int currentGear = 1;

    void Reset()
    {
        // helper: try auto-find colliders if structure matches
        wheelFL = transform.Find("WheelColliders/FL")?.GetComponent<WheelCollider>();
        wheelFR = transform.Find("WheelColliders/FR")?.GetComponent<WheelCollider>();
        wheelRL = transform.Find("WheelColliders/RL")?.GetComponent<WheelCollider>();
        wheelRR = transform.Find("WheelColliders/RR")?.GetComponent<WheelCollider>();
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (stats != null)
        {
            rb.mass = stats.mass;
            rb.drag = stats.drag;
        }
    }

    void FixedUpdate()
    {
        if (stats == null)
        {
            Debug.LogError("[AdvancedCarController] CarStats not assigned on " + gameObject.name);
            return;
        }
        UpdatePhysics();
        UpdateWheelVisuals();
    }

    void UpdatePhysics()
    {
        float speedKPH = rb.velocity.magnitude * 3.6f;

        // steering stabilization with speed
        float steerFactor = 1f - Mathf.Clamp01(speedKPH / (stats.maxSpeedKPH * 0.9f));
        float steerAngle = stats.maxSteerAngle * steerInput * Mathf.Lerp(0.5f, 1f, steerFactor) * stats.steerResponsiveness;
        if (wheelFL) wheelFL.steerAngle = steerAngle;
        if (wheelFR) wheelFR.steerAngle = steerAngle;

        // approximate wheel RPM average
        float wheelRPM = 0f;
        int count = 0;
        if (wheelFL) { wheelRPM += Mathf.Abs(wheelFL.rpm); count++; }
        if (wheelFR) { wheelRPM += Mathf.Abs(wheelFR.rpm); count++; }
        if (wheelRL) { wheelRPM += Mathf.Abs(wheelRL.rpm); count++; }
        if (wheelRR) { wheelRPM += Mathf.Abs(wheelRR.rpm); count++; }
        if (count > 0) wheelRPM /= count;

        // determine gear by normalized speed
        float normalizedSpeed = Mathf.Clamp01(speedKPH / stats.maxSpeedKPH);
        int targetGear = Mathf.Clamp(Mathf.CeilToInt(normalizedSpeed * stats.gears), 1, stats.gears);
        currentGear = targetGear;

        float gearRatio = (stats.gearRatios != null && stats.gearRatios.Length >= stats.gears) ? stats.gearRatios[Mathf.Clamp(currentGear - 1, 0, stats.gearRatios.Length - 1)] : stats.gearRatios[0];
        engineRPM = Mathf.Clamp(wheelRPM * gearRatio, 0f, stats.maxEngineRPM);

        // torque scaling with speed
        float speedFactor = Mathf.Clamp01(speedKPH / stats.maxSpeedKPH);
        float availableTorque = Mathf.Lerp(stats.motorTorque, 0f, speedFactor);
        float appliedTorque = availableTorque * throttleInput;

        // apply torque to drive wheels
        if (stats.rearWheelDrive)
        {
            if (wheelRL) wheelRL.motorTorque = appliedTorque;
            if (wheelRR) wheelRR.motorTorque = appliedTorque;
        }
        if (stats.frontWheelDrive)
        {
            if (wheelFL) wheelFL.motorTorque = appliedTorque;
            if (wheelFR) wheelFR.motorTorque = appliedTorque;
        }

        // brakes
        float appliedBrake = brakeInput * stats.brakeTorque;
        ApplyBrake(appliedBrake);

        // handbrake locks rear wheels
        if (handbrake)
        {
            if (wheelRL) wheelRL.brakeTorque = stats.handbrakeTorque;
            if (wheelRR) wheelRR.brakeTorque = stats.handbrakeTorque;
        }

        // downforce
        Vector3 down = transform.up * -stats.downforce * rb.velocity.magnitude;
        rb.AddForce(down, ForceMode.Force);
    }

    void ApplyBrake(float brake)
    {
        if (wheelFL) wheelFL.brakeTorque = brake;
        if (wheelFR) wheelFR.brakeTorque = brake;
        if (wheelRL) wheelRL.brakeTorque = brake;
        if (wheelRR) wheelRR.brakeTorque = brake;
    }

    void UpdateWheelVisuals()
    {
        UpdateWheelPose(wheelFL, meshFL, stats.wheelSpinMultiplier);
        UpdateWheelPose(wheelFR, meshFR, stats.wheelSpinMultiplier);
        UpdateWheelPose(wheelRL, meshRL, stats.wheelSpinMultiplier);
        UpdateWheelPose(wheelRR, meshRR, stats.wheelSpinMultiplier);
    }

    void UpdateWheelPose(WheelCollider wc, Transform mesh, float spinMul)
    {
        if (wc == null || mesh == null) return;
        Vector3 pos; Quaternion rot;
        wc.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
        // optional visual spin:
        mesh.Rotate(Vector3.right, wc.rpm * spinMul * Time.deltaTime);
    }

    // Public getters
    public float GetEngineRPM() => engineRPM;
    public int GetCurrentGear() => currentGear;
}