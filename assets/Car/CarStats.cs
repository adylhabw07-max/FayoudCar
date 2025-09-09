using UnityEngine;

[CreateAssetMenu(fileName = "CarStats", menuName = "FayoudCar/CarStats", order = 1)]
public class CarStats : ScriptableObject
{
    [Header("Identity")]
    public string carId = "car_01";
    public string displayName = "Car Name";
    public string brand = "Brand";

    [Header("Physical")]
    public float mass = 1850f;      // kg
    public float drag = 0.02f;

    [Header("Performance")]
    public float maxSpeedKPH = 320f;
    public float motorTorque = 2200f;
    public float brakeTorque = 5000f;
    public float handbrakeTorque = 8000f;

    [Header("Steering")]
    public float maxSteerAngle = 28f;
    public float steerResponsiveness = 1.0f;

    [Header("Aerodynamics")]
    public float downforce = 120f;

    [Header("Engine")]
    public float maxEngineRPM = 7000f;
    public int gears = 6;
    public float[] gearRatios = new float[] { 3.6f, 2.19f, 1.41f, 1.0f, 0.83f, 0.67f };

    [Header("Drive Type")]
    public bool rearWheelDrive = true;
    public bool frontWheelDrive = false;

    [Header("Visual wheels")]
    public float wheelSpinMultiplier = 1f;
}