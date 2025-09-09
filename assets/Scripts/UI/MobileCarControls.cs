using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileCarControls : MonoBehaviour
{
    [Header("Control Buttons")]
    public Button accelerateButton;
    public Button brakeButton;
    public Button leftButton;
    public Button rightButton;
    public Button nitroButton;
    public Button handbrakeButton;
    
    [Header("Control Settings")]
    public float accelerateForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 30f;
    public float nitroMultiplier = 2f;
    public bool useSteeringWheel = false;
    
    [Header("Visual Feedback")]
    public Image accelerateButtonImage;
    public Image brakeButtonImage;
    public Image leftButtonImage;
    public Image rightButtonImage;
    public Image nitroButtonImage;
    
    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color pressedColor = Color.yellow;
    public Color nitroColor = Color.cyan;
    
    // Input states
    private bool isAccelerating = false;
    private bool isBraking = false;
    private bool isTurningLeft = false;
    private bool isTurningRight = false;
    private bool isNitroActive = false;
    private bool isHandbrakeActive = false;
    
    // Car controller reference
    private AdvancedCarController carController;
    
    // Touch tracking
    private int accelerateTouch = -1;
    private int brakeTouch = -1;
    private int leftTouch = -1;
    private int rightTouch = -1;
    
    void Start()
    {
        InitializeControls();
        FindCarController();
    }
    
    void InitializeControls()
    {
        // Setup accelerate button
        if (accelerateButton != null)
        {
            var accelerateHold = accelerateButton.gameObject.AddComponent<HoldButton>();
            accelerateHold.onPointerDown.AddListener(OnAccelerateDown);
            accelerateHold.onPointerUp.AddListener(OnAccelerateUp);
        }
        
        // Setup brake button
        if (brakeButton != null)
        {
            var brakeHold = brakeButton.gameObject.AddComponent<HoldButton>();
            brakeHold.onPointerDown.AddListener(OnBrakeDown);
            brakeHold.onPointerUp.AddListener(OnBrakeUp);
        }
        
        // Setup left button
        if (leftButton != null)
        {
            var leftHold = leftButton.gameObject.AddComponent<HoldButton>();
            leftHold.onPointerDown.AddListener(OnLeftDown);
            leftHold.onPointerUp.AddListener(OnLeftUp);
        }
        
        // Setup right button
        if (rightButton != null)
        {
            var rightHold = rightButton.gameObject.AddComponent<HoldButton>();
            rightHold.onPointerDown.AddListener(OnRightDown);
            rightHold.onPointerUp.AddListener(OnRightUp);
        }
        
        // Setup nitro button
        if (nitroButton != null)
        {
            var nitroHold = nitroButton.gameObject.AddComponent<HoldButton>();
            nitroHold.onPointerDown.AddListener(OnNitroDown);
            nitroHold.onPointerUp.AddListener(OnNitroUp);
        }
        
        // Setup handbrake button
        if (handbrakeButton != null)
        {
            var handbrakeHold = handbrakeButton.gameObject.AddComponent<HoldButton>();
            handbrakeHold.onPointerDown.AddListener(OnHandbrakeDown);
            handbrakeHold.onPointerUp.AddListener(OnHandbrakeUp);
        }
    }
    
    void FindCarController()
    {
        carController = FindObjectOfType<AdvancedCarController>();
        if (carController == null)
        {
            Debug.LogWarning("[MobileCarControls] No AdvancedCarController found in scene!");
        }
    }
    
    void Update()
    {
        UpdateCarController();
        UpdateVisualFeedback();
    }
    
    void UpdateCarController()
    {
        if (carController == null) return;
        
        // Calculate motor input
        float motor = 0f;
        if (isAccelerating)
        {
            motor = accelerateForce;
            if (isNitroActive)
                motor *= nitroMultiplier;
        }
        else if (isBraking)
        {
            motor = -brakeForce;
        }
        
        // Calculate steering input
        float steering = 0f;
        if (isTurningLeft)
            steering = -maxSteerAngle;
        else if (isTurningRight)
            steering = maxSteerAngle;
        
        // Apply inputs to car controller
        carController.SetMotorInput(motor);
        carController.SetSteeringInput(steering);
        carController.SetHandbrake(isHandbrakeActive);
    }
    
    void UpdateVisualFeedback()
    {
        // Update button colors based on state
        if (accelerateButtonImage != null)
        {
            accelerateButtonImage.color = isAccelerating ? 
                (isNitroActive ? nitroColor : pressedColor) : normalColor;
        }
        
        if (brakeButtonImage != null)
        {
            brakeButtonImage.color = isBraking ? pressedColor : normalColor;
        }
        
        if (leftButtonImage != null)
        {
            leftButtonImage.color = isTurningLeft ? pressedColor : normalColor;
        }
        
        if (rightButtonImage != null)
        {
            rightButtonImage.color = isTurningRight ? pressedColor : normalColor;
        }
        
        if (nitroButtonImage != null)
        {
            nitroButtonImage.color = isNitroActive ? nitroColor : normalColor;
        }
    }
    
    // Accelerate controls
    public void OnAccelerateDown()
    {
        isAccelerating = true;
        PlayButtonSound("accelerate");
        AddHapticFeedback();
    }
    
    public void OnAccelerateUp()
    {
        isAccelerating = false;
    }
    
    // Brake controls
    public void OnBrakeDown()
    {
        isBraking = true;
        PlayButtonSound("brake");
        AddHapticFeedback();
    }
    
    public void OnBrakeUp()
    {
        isBraking = false;
    }
    
    // Steering controls
    public void OnLeftDown()
    {
        isTurningLeft = true;
        PlayButtonSound("steer");
        AddHapticFeedback();
    }
    
    public void OnLeftUp()
    {
        isTurningLeft = false;
    }
    
    public void OnRightDown()
    {
        isTurningRight = true;
        PlayButtonSound("steer");
        AddHapticFeedback();
    }
    
    public void OnRightUp()
    {
        isTurningRight = false;
    }
    
    // Nitro controls
    public void OnNitroDown()
    {
        if (CanUseNitro())
        {
            isNitroActive = true;
            PlayButtonSound("nitro");
            AddHapticFeedback();
        }
    }
    
    public void OnNitroUp()
    {
        isNitroActive = false;
    }
    
    // Handbrake controls
    public void OnHandbrakeDown()
    {
        isHandbrakeActive = true;
        PlayButtonSound("handbrake");
        AddHapticFeedback();
    }
    
    public void OnHandbrakeUp()
    {
        isHandbrakeActive = false;
    }
    
    bool CanUseNitro()
    {
        // Check if player has nitro available
        // This would connect to a nitro system
        return true; // For now, always allow nitro
    }
    
    void PlayButtonSound(string buttonType)
    {
        // Play appropriate sound effect
        SoundManager soundManager = FindObjectOfType<SoundManager>();
        if (soundManager != null)
        {
            switch (buttonType)
            {
                case "accelerate":
                    soundManager.PlaySound("button_accelerate");
                    break;
                case "brake":
                    soundManager.PlaySound("button_brake");
                    break;
                case "steer":
                    soundManager.PlaySound("button_steer");
                    break;
                case "nitro":
                    soundManager.PlaySound("button_nitro");
                    break;
                case "handbrake":
                    soundManager.PlaySound("button_handbrake");
                    break;
            }
        }
    }
    
    void AddHapticFeedback()
    {
        // Add haptic feedback for mobile devices
        #if UNITY_ANDROID && !UNITY_EDITOR
        Handheld.Vibrate();
        #endif
    }
    
    // Public methods for external control
    public void SetControlsEnabled(bool enabled)
    {
        if (accelerateButton != null) accelerateButton.interactable = enabled;
        if (brakeButton != null) brakeButton.interactable = enabled;
        if (leftButton != null) leftButton.interactable = enabled;
        if (rightButton != null) rightButton.interactable = enabled;
        if (nitroButton != null) nitroButton.interactable = enabled;
        if (handbrakeButton != null) handbrakeButton.interactable = enabled;
    }
    
    public void ResetControls()
    {
        isAccelerating = false;
        isBraking = false;
        isTurningLeft = false;
        isTurningRight = false;
        isNitroActive = false;
        isHandbrakeActive = false;
    }
    
    // Getters for current input state
    public bool IsAccelerating => isAccelerating;
    public bool IsBraking => isBraking;
    public bool IsTurningLeft => isTurningLeft;
    public bool IsTurningRight => isTurningRight;
    public bool IsNitroActive => isNitroActive;
    public bool IsHandbrakeActive => isHandbrakeActive;
    
    public float GetMotorInput()
    {
        if (isAccelerating)
            return isNitroActive ? accelerateForce * nitroMultiplier : accelerateForce;
        else if (isBraking)
            return -brakeForce;
        return 0f;
    }
    
    public float GetSteeringInput()
    {
        if (isTurningLeft)
            return -maxSteerAngle;
        else if (isTurningRight)
            return maxSteerAngle;
        return 0f;
    }
}

// Helper class for hold button functionality
[System.Serializable]
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [System.Serializable]
    public class ButtonEvent : UnityEngine.Events.UnityEvent { }
    
    public ButtonEvent onPointerDown = new ButtonEvent();
    public ButtonEvent onPointerUp = new ButtonEvent();
    
    private bool isPressed = false;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        onPointerDown.Invoke();
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        onPointerUp.Invoke();
    }
    
    public bool IsPressed => isPressed;
}

