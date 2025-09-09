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

    [Header("Wheel meshes (visual)")]
    public Transform meshFL;
    public Transform meshFR;
    public Transform meshRL;
    public Transform meshRR;

    [Header("Stats")]
    public float mass = 1850f;
    public float drag = 0.02f;
    public float maxSpeedKPH = 320f;
    public float motorTorque = 2200f;
    public float brakeTorque = 5000f;
    public float handbrakeTorque = 8000f;
    public float maxSteerAngle = 28f;
    public float downforce = 120f;
    public float maxEngineRPM = 7000f;

    [Header("Gears")]
    public int gears = 6;
    public float[] gearRatios = new float[] { 3.6f, 2.19f, 1.41f, 1.0f, 0.83f, 0.67f };

    [Header("Drive type")]
    public bool rearWheelDrive = true;
    public bool frontWheelDrive = false;

    // inputs
    [HideInInspector] public float steerInput;
    [HideInInspector] public float throttleInput;
    [HideInInspector] public float brakeInput;
    [HideInInspector] public bool handbrake;

    // internal
    private Rigidbody rb;
    private int currentGear = 1;
    private float engineRPM = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = mass;
        rb.drag = drag;
    }

    void FixedUpdate()
    {
        UpdatePhysics();
        UpdateWheelVisuals();
    }

    void UpdatePhysics()
    {
        float speedKPH = rb.velocity.magnitude * 3.6f;

        // steering - reduce at high speed
        float steerFactor = 1f - Mathf.Clamp01(speedKPH / (maxSpeedKPH * 0.9f));
        float steerAngle = maxSteerAngle * steerInput * Mathf.Lerp(0.5f, 1f, steerFactor);
        if (wheelFL) wheelFL.steerAngle = steerAngle;
        if (wheelFR) wheelFR.steerAngle = steerAngle;

        // engine RPM approximation based on average wheel rpm and gear ratio
        float wheelRPM = 0f;
        int count = 0;
        if (wheelFL) { wheelRPM += Mathf.Abs(wheelFL.rpm); count++; }
        if (wheelFR) { wheelRPM += Mathf.Abs(wheelFR.rpm); count++; }
        if (wheelRL) { wheelRPM += Mathf.Abs(wheelRL.rpm); count++; }
        if (wheelRR) { wheelRPM += Mathf.Abs(wheelRR.rpm); count++; }
        if (count > 0) wheelRPM /= count;

        // compute gear from speed or wheelRPM
        float normalizedSpeed = Mathf.Clamp01(speedKPH / maxSpeedKPH);
        int targetGear = Mathf.Clamp(Mathf.CeilToInt(normalizedSpeed * gears), 1, gears);
        currentGear = targetGear;

        float gearRatio = (gearRatios != null && gearRatios.Length >= gears) ? gearRatios[Mathf.Clamp(currentGear - 1, 0, gearRatios.Length - 1)] : 3.6f;
        engineRPM = Mathf.Clamp(wheelRPM * gearRatio, 0f, maxEngineRPM);

        // torque falls off as approach max speed
        float speedFactor = Mathf.Clamp01(speedKPH / maxSpeedKPH);
        float availableTorque = Mathf.Lerp(motorTorque, 0f, speedFactor);
        float appliedTorque = availableTorque * throttleInput;

        if (rearWheelDrive)
        {
            if (wheelRL) wheelRL.motorTorque = appliedTorque;
            if (wheelRR) wheelRR.motorTorque = appliedTorque;
        }
        if (frontWheelDrive)
        {
            if (wheelFL) wheelFL.motorTorque = appliedTorque;
            if (wheelFR) wheelFR.motorTorque = appliedTorque;
        }

        // brakes
        float appliedBrake = brakeInput * brakeTorque;
        ApplyBrake(appliedBrake);

        // handbrake locks rear wheels
        if (handbrake)
        {
            if (wheelRL) wheelRL.brakeTorque = handbrakeTorque;
            if (wheelRR) wheelRR.brakeTorque = handbrakeTorque;
        }

        // downforce proportional to speed
        Vector3 down = transform.up * -downforce * rb.velocity.magnitude;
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
        UpdateWheelPose(wheelFL, meshFL);
        UpdateWheelPose(wheelFR, meshFR);
        UpdateWheelPose(wheelRL, meshRL);
        UpdateWheelPose(wheelRR, meshRR);
    }

    void UpdateWheelPose(WheelCollider wc, Transform mesh)
    {
        if (wc == null || mesh == null) return;
        Vector3 pos; Quaternion rot;
        wc.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    // public getters
    public float GetEngineRPM() => engineRPM;
    public int GetCurrentGear() => currentGear;
}