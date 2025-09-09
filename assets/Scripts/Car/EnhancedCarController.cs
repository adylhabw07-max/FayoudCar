using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnhancedCarController : MonoBehaviour
{
    [Header("Car Settings")]
    public float motorForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 200f;
    
    [Header("Wheels")]
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider frontRightWheelCollider;
    public WheelCollider rearLeftWheelCollider;
    public WheelCollider rearRightWheelCollider;
    
    [Header("Wheel Meshes")]
    public Transform frontLeftWheelTransform;
    public Transform frontRightWheelTransform;
    public Transform rearLeftWheelTransform;
    public Transform rearRightWheelTransform;
    
    [Header("Car Physics")]
    public Transform centerOfMass;
    public float downForce = 100f;
    public float antiRoll = 5000f;
    
    [Header("Engine")]
    public AnimationCurve enginePowerCurve;
    public float maxEngineRPM = 7000f;
    public float engineBraking = 300f;
    public int numberOfGears = 6;
    public float[] gearRatios = { -2.9f, 0f, 2.9f, 1.9f, 1.3f, 1f, 0.7f };
    
    [Header("Nitro")]
    public bool hasNitro = true;
    public float nitroForce = 3000f;
    public float nitroConsumption = 0.1f;
    public float nitroRegenRate = 0.05f;
    public ParticleSystem nitroEffect;
    
    [Header("Audio")]
    public AudioSource engineAudioSource;
    public AudioClip engineIdleClip;
    public AudioClip engineRevClip;
    public AudioClip nitroClip;
    public AudioClip brakeClip;
    
    // Input variables
    private float motorInput;
    private float steerInput;
    private bool isBraking;
    private bool isHandbraking;
    private bool isNitroActive;
    
    // Car state
    private Rigidbody carRigidbody;
    private float currentSpeed;
    private float currentRPM;
    private int currentGear = 1;
    private float nitroAmount = 1f;
    private bool isGrounded;
    
    // Mobile controls reference
    private MobileCarControls mobileControls;
    
    void Start()
    {
        InitializeCar();
        FindMobileControls();
    }
    
    void InitializeCar()
    {
        carRigidbody = GetComponent<Rigidbody>();
        
        // Set center of mass
        if (centerOfMass != null)
        {
            carRigidbody.centerOfMass = centerOfMass.localPosition;
        }
        
        // Initialize audio
        if (engineAudioSource == null)
        {
            engineAudioSource = gameObject.AddComponent<AudioSource>();
        }
        
        engineAudioSource.clip = engineIdleClip;
        engineAudioSource.loop = true;
        engineAudioSource.Play();
    }
    
    void FindMobileControls()
    {
        mobileControls = FindObjectOfType<MobileCarControls>();
    }
    
    void Update()
    {
        GetInput();
        UpdateCarState();
        UpdateAudio();
        UpdateWheelMeshes();
        HandleNitro();
    }
    
    void FixedUpdate()
    {
        ApplyMotor();
        ApplySteering();
        ApplyBraking();
        ApplyDownforce();
        ApplyAntiRoll();
        CheckGrounded();
    }
    
    void GetInput()
    {
        if (mobileControls != null)
        {
            // Get input from mobile controls
            motorInput = 0f;
            if (mobileControls.IsAccelerating)
                motorInput = 1f;
            else if (mobileControls.IsBraking)
                motorInput = -1f;
            
            steerInput = 0f;
            if (mobileControls.IsTurningLeft)
                steerInput = -1f;
            else if (mobileControls.IsTurningRight)
                steerInput = 1f;
            
            isBraking = mobileControls.IsBraking;
            isHandbraking = mobileControls.IsHandbrakeActive;
            isNitroActive = mobileControls.IsNitroActive && nitroAmount > 0f;
        }
        else
        {
            // Fallback to keyboard input
            motorInput = Input.GetAxis("Vertical");
            steerInput = Input.GetAxis("Horizontal");
            isBraking = Input.GetKey(KeyCode.Space);
            isHandbraking = Input.GetKey(KeyCode.LeftShift);
            isNitroActive = Input.GetKey(KeyCode.LeftControl) && nitroAmount > 0f;
        }
    }
    
    void UpdateCarState()
    {
        currentSpeed = carRigidbody.velocity.magnitude * 3.6f; // Convert to km/h
        
        // Calculate RPM based on speed and gear
        if (currentGear > 0 && gearRatios.Length > currentGear)
        {
            currentRPM = (currentSpeed / gearRatios[currentGear]) * 100f;
            currentRPM = Mathf.Clamp(currentRPM, 800f, maxEngineRPM);
        }
        else
        {
            currentRPM = Mathf.Lerp(currentRPM, 800f, Time.deltaTime * 3f);
        }
        
        // Auto gear shifting
        AutoShiftGears();
    }
    
    void AutoShiftGears()
    {
        if (currentRPM > maxEngineRPM * 0.9f && currentGear < numberOfGears)
        {
            currentGear++;
        }
        else if (currentRPM < maxEngineRPM * 0.3f && currentGear > 1)
        {
            currentGear--;
        }
    }
    
    void ApplyMotor()
    {
        float motor = motorInput * motorForce;
        
        // Apply engine power curve
        if (enginePowerCurve != null && enginePowerCurve.length > 0)
        {
            float rpmPercent = currentRPM / maxEngineRPM;
            motor *= enginePowerCurve.Evaluate(rpmPercent);
        }
        
        // Apply nitro boost
        if (isNitroActive)
        {
            motor += nitroForce;
        }
        
        // Limit max speed
        if (currentSpeed >= maxSpeed && motorInput > 0)
        {
            motor = 0f;
        }
        
        // Apply motor force to rear wheels
        rearLeftWheelCollider.motorTorque = motor;
        rearRightWheelCollider.motorTorque = motor;
        
        // Engine braking
        if (motorInput == 0 && currentSpeed > 5f)
        {
            rearLeftWheelCollider.brakeTorque = engineBraking;
            rearRightWheelCollider.brakeTorque = engineBraking;
        }
        else
        {
            rearLeftWheelCollider.brakeTorque = 0f;
            rearRightWheelCollider.brakeTorque = 0f;
        }
    }
    
    void ApplySteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        
        // Apply speed-based steering sensitivity
        float speedFactor = Mathf.Clamp01(currentSpeed / 50f);
        steerAngle *= (1f - speedFactor * 0.5f);
        
        frontLeftWheelCollider.steerAngle = steerAngle;
        frontRightWheelCollider.steerAngle = steerAngle;
    }
    
    void ApplyBraking()
    {
        float brake = isBraking ? brakeForce : 0f;
        
        if (isHandbraking)
        {
            // Handbrake only affects rear wheels
            rearLeftWheelCollider.brakeTorque = brakeForce * 2f;
            rearRightWheelCollider.brakeTorque = brakeForce * 2f;
        }
        else
        {
            // Normal braking affects all wheels
            frontLeftWheelCollider.brakeTorque = brake;
            frontRightWheelCollider.brakeTorque = brake;
            rearLeftWheelCollider.brakeTorque = brake;
            rearRightWheelCollider.brakeTorque = brake;
        }
    }
    
    void ApplyDownforce()
    {
        if (isGrounded)
        {
            carRigidbody.AddForce(-transform.up * downForce * carRigidbody.velocity.magnitude);
        }
    }
    
    void ApplyAntiRoll()
    {
        ApplyAntiRollBar(frontLeftWheelCollider, frontRightWheelCollider);
        ApplyAntiRollBar(rearLeftWheelCollider, rearRightWheelCollider);
    }
    
    void ApplyAntiRollBar(WheelCollider leftWheel, WheelCollider rightWheel)
    {
        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;
        
        bool groundedL = leftWheel.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-leftWheel.transform.InverseTransformPoint(hit.point).y - leftWheel.radius) / leftWheel.suspensionDistance;
        
        bool groundedR = rightWheel.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-rightWheel.transform.InverseTransformPoint(hit.point).y - rightWheel.radius) / rightWheel.suspensionDistance;
        
        float antiRollForce = (travelL - travelR) * antiRoll;
        
        if (groundedL)
            carRigidbody.AddForceAtPosition(leftWheel.transform.up * -antiRollForce, leftWheel.transform.position);
        if (groundedR)
            carRigidbody.AddForceAtPosition(rightWheel.transform.up * antiRollForce, rightWheel.transform.position);
    }
    
    void CheckGrounded()
    {
        isGrounded = frontLeftWheelCollider.isGrounded || frontRightWheelCollider.isGrounded ||
                    rearLeftWheelCollider.isGrounded || rearRightWheelCollider.isGrounded;
    }
    
    void UpdateWheelMeshes()
    {
        UpdateWheelMesh(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateWheelMesh(frontRightWheelCollider, frontRightWheelTransform);
        UpdateWheelMesh(rearLeftWheelCollider, rearLeftWheelTransform);
        UpdateWheelMesh(rearRightWheelCollider, rearRightWheelTransform);
    }
    
    void UpdateWheelMesh(WheelCollider wheelCollider, Transform wheelTransform)
    {
        if (wheelTransform == null) return;
        
        Vector3 position;
        Quaternion rotation;
        wheelCollider.GetWorldPose(out position, out rotation);
        
        wheelTransform.position = position;
        wheelTransform.rotation = rotation;
    }
    
    void HandleNitro()
    {
        if (isNitroActive && nitroAmount > 0f)
        {
            nitroAmount -= nitroConsumption * Time.deltaTime;
            nitroAmount = Mathf.Clamp01(nitroAmount);
            
            // Nitro effects
            if (nitroEffect != null && !nitroEffect.isPlaying)
            {
                nitroEffect.Play();
            }
        }
        else
        {
            // Regenerate nitro when not in use
            if (nitroAmount < 1f)
            {
                nitroAmount += nitroRegenRate * Time.deltaTime;
                nitroAmount = Mathf.Clamp01(nitroAmount);
            }
            
            if (nitroEffect != null && nitroEffect.isPlaying)
            {
                nitroEffect.Stop();
            }
        }
    }
    
    void UpdateAudio()
    {
        if (engineAudioSource != null)
        {
            // Engine pitch based on RPM
            float pitch = Mathf.Lerp(0.5f, 2f, currentRPM / maxEngineRPM);
            engineAudioSource.pitch = pitch;
            
            // Engine volume based on throttle
            float volume = Mathf.Lerp(0.3f, 1f, Mathf.Abs(motorInput));
            engineAudioSource.volume = volume;
        }
    }
    
    // Public getters for HUD and other systems
    public float GetSpeed() => currentSpeed;
    public float GetRPM() => currentRPM;
    public int GetCurrentGear() => currentGear;
    public bool IsNitroActive() => isNitroActive;
    public float GetNitroAmount() => nitroAmount;
    public bool IsGrounded() => isGrounded;
    
    // Public setters for mobile controls
    public void SetMotorInput(float input) => motorInput = input;
    public void SetSteeringInput(float input) => steerInput = input;
    public void SetBraking(bool braking) => isBraking = braking;
    public void SetHandbrake(bool handbrake) => isHandbraking = handbrake;
    public void SetNitro(bool nitro) => isNitroActive = nitro && nitroAmount > 0f;
}

