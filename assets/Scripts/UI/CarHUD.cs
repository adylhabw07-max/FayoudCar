using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CarHUD : MonoBehaviour
{
    [Header("Speed Display")]
    public TextMeshProUGUI speedText;
    public Image speedometerNeedle;
    public float maxSpeed = 200f;
    public float needleRotationRange = 270f;
    
    [Header("RPM Display")]
    public TextMeshProUGUI rpmText;
    public Image rpmNeedle;
    public float maxRPM = 8000f;
    public float rpmNeedleRotationRange = 270f;
    
    [Header("Gear Display")]
    public TextMeshProUGUI gearText;
    public Image gearBackground;
    public Color[] gearColors;
    
    [Header("Health/Damage")]
    public Slider healthBar;
    public Image healthBarFill;
    public Color healthyColor = Color.green;
    public Color damagedColor = Color.red;
    
    [Header("Nitro")]
    public Slider nitroBar;
    public Image nitroBarFill;
    public Color nitroColor = Color.cyan;
    public ParticleSystem nitroEffect;
    
    [Header("Mini Map")]
    public RawImage miniMapImage;
    public Transform miniMapCamera;
    public float miniMapZoom = 50f;
    
    [Header("Race Info")]
    public TextMeshProUGUI lapTimeText;
    public TextMeshProUGUI bestTimeText;
    public TextMeshProUGUI positionText;
    public TextMeshProUGUI checkpointText;
    
    [Header("Warnings")]
    public GameObject wrongWayWarning;
    public GameObject lowHealthWarning;
    public GameObject speedLimitWarning;
    public Image warningFlash;
    
    [Header("Mission Info")]
    public GameObject missionPanel;
    public TextMeshProUGUI missionTitleText;
    public TextMeshProUGUI missionDescriptionText;
    public Slider missionProgressBar;
    
    // References
    private AdvancedCarController carController;
    private CarDamageSystem damageSystem;
    private MissionManager missionManager;
    
    // Internal variables
    private float currentSpeed;
    private float currentRPM;
    private int currentGear;
    private float currentHealth;
    private float currentNitro;
    private bool isNitroActive;
    
    // Animation
    private float speedNeedleTarget;
    private float rpmNeedleTarget;
    private float warningFlashTimer;
    
    void Start()
    {
        InitializeHUD();
        FindReferences();
    }
    
    void InitializeHUD()
    {
        // Initialize UI elements
        if (healthBar != null)
        {
            healthBar.value = 1f;
            healthBarFill.color = healthyColor;
        }
        
        if (nitroBar != null)
        {
            nitroBar.value = 1f;
            nitroBarFill.color = nitroColor;
        }
        
        if (missionProgressBar != null)
        {
            missionProgressBar.value = 0f;
        }
        
        // Hide warnings initially
        if (wrongWayWarning != null) wrongWayWarning.SetActive(false);
        if (lowHealthWarning != null) lowHealthWarning.SetActive(false);
        if (speedLimitWarning != null) speedLimitWarning.SetActive(false);
    }
    
    void FindReferences()
    {
        carController = FindObjectOfType<AdvancedCarController>();
        damageSystem = FindObjectOfType<CarDamageSystem>();
        missionManager = FindObjectOfType<MissionManager>();
        
        if (carController == null)
        {
            Debug.LogWarning("[CarHUD] No AdvancedCarController found!");
        }
    }
    
    void Update()
    {
        UpdateCarData();
        UpdateSpeedometer();
        UpdateRPMGauge();
        UpdateGearDisplay();
        UpdateHealthBar();
        UpdateNitroBar();
        UpdateMiniMap();
        UpdateRaceInfo();
        UpdateWarnings();
        UpdateMissionInfo();
        UpdateAnimations();
    }
    
    void UpdateCarData()
    {
        if (carController != null)
        {
            currentSpeed = carController.GetSpeed();
            currentRPM = carController.GetRPM();
            currentGear = carController.GetCurrentGear();
            isNitroActive = carController.IsNitroActive();
        }
        
        if (damageSystem != null)
        {
            currentHealth = damageSystem.GetHealthPercentage();
        }
        
        // Update nitro (this would come from a nitro system)
        currentNitro = Mathf.Clamp01(currentNitro); // Placeholder
    }
    
    void UpdateSpeedometer()
    {
        if (speedText != null)
        {
            speedText.text = Mathf.RoundToInt(currentSpeed).ToString();
        }
        
        if (speedometerNeedle != null)
        {
            float speedPercent = Mathf.Clamp01(currentSpeed / maxSpeed);
            speedNeedleTarget = speedPercent * needleRotationRange - (needleRotationRange / 2);
            
            // Smooth needle movement
            float currentRotation = speedometerNeedle.transform.eulerAngles.z;
            if (currentRotation > 180) currentRotation -= 360;
            
            float newRotation = Mathf.LerpAngle(currentRotation, speedNeedleTarget, Time.deltaTime * 5f);
            speedometerNeedle.transform.rotation = Quaternion.Euler(0, 0, newRotation);
        }
    }
    
    void UpdateRPMGauge()
    {
        if (rpmText != null)
        {
            rpmText.text = Mathf.RoundToInt(currentRPM).ToString();
        }
        
        if (rpmNeedle != null)
        {
            float rpmPercent = Mathf.Clamp01(currentRPM / maxRPM);
            rpmNeedleTarget = rpmPercent * rpmNeedleRotationRange - (rpmNeedleRotationRange / 2);
            
            // Smooth needle movement
            float currentRotation = rpmNeedle.transform.eulerAngles.z;
            if (currentRotation > 180) currentRotation -= 360;
            
            float newRotation = Mathf.LerpAngle(currentRotation, rpmNeedleTarget, Time.deltaTime * 8f);
            rpmNeedle.transform.rotation = Quaternion.Euler(0, 0, newRotation);
        }
    }
    
    void UpdateGearDisplay()
    {
        if (gearText != null)
        {
            if (currentGear == 0)
                gearText.text = "R";
            else if (currentGear == -1)
                gearText.text = "N";
            else
                gearText.text = currentGear.ToString();
        }
        
        if (gearBackground != null && gearColors.Length > 0)
        {
            int colorIndex = Mathf.Clamp(currentGear, 0, gearColors.Length - 1);
            gearBackground.color = gearColors[colorIndex];
        }
    }
    
    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
            
            if (healthBarFill != null)
            {
                healthBarFill.color = Color.Lerp(damagedColor, healthyColor, currentHealth);
            }
        }
    }
    
    void UpdateNitroBar()
    {
        if (nitroBar != null)
        {
            nitroBar.value = currentNitro;
        }
        
        if (nitroEffect != null)
        {
            if (isNitroActive && !nitroEffect.isPlaying)
                nitroEffect.Play();
            else if (!isNitroActive && nitroEffect.isPlaying)
                nitroEffect.Stop();
        }
    }
    
    void UpdateMiniMap()
    {
        if (miniMapCamera != null && carController != null)
        {
            // Position mini map camera above car
            Vector3 carPosition = carController.transform.position;
            miniMapCamera.position = new Vector3(carPosition.x, carPosition.y + miniMapZoom, carPosition.z);
            
            // Rotate to match car direction
            Vector3 carForward = carController.transform.forward;
            miniMapCamera.rotation = Quaternion.LookRotation(Vector3.down, carForward);
        }
    }
    
    void UpdateRaceInfo()
    {
        // This would be connected to a race manager
        if (lapTimeText != null)
        {
            float lapTime = Time.time; // Placeholder
            lapTimeText.text = FormatTime(lapTime);
        }
        
        if (bestTimeText != null)
        {
            float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
            bestTimeText.text = bestTime > 0 ? FormatTime(bestTime) : "--:--";
        }
        
        if (positionText != null)
        {
            positionText.text = "1st"; // Placeholder
        }
    }
    
    void UpdateWarnings()
    {
        // Wrong way warning
        if (wrongWayWarning != null)
        {
            bool isWrongWay = false; // This would come from a track system
            wrongWayWarning.SetActive(isWrongWay);
        }
        
        // Low health warning
        if (lowHealthWarning != null)
        {
            bool isLowHealth = currentHealth < 0.3f;
            lowHealthWarning.SetActive(isLowHealth);
        }
        
        // Speed limit warning
        if (speedLimitWarning != null)
        {
            bool isOverSpeedLimit = currentSpeed > 120f; // Placeholder
            speedLimitWarning.SetActive(isOverSpeedLimit);
        }
        
        // Warning flash effect
        if (warningFlash != null)
        {
            bool shouldFlash = currentHealth < 0.2f || currentSpeed > 150f;
            if (shouldFlash)
            {
                warningFlashTimer += Time.deltaTime;
                float alpha = Mathf.Sin(warningFlashTimer * 10f) * 0.5f + 0.5f;
                Color flashColor = warningFlash.color;
                flashColor.a = alpha * 0.3f;
                warningFlash.color = flashColor;
                warningFlash.gameObject.SetActive(true);
            }
            else
            {
                warningFlash.gameObject.SetActive(false);
            }
        }
    }
    
    void UpdateMissionInfo()
    {
        if (missionManager != null && missionManager.currentMission != null)
        {
            if (missionPanel != null) missionPanel.SetActive(true);
            
            if (missionTitleText != null)
                missionTitleText.text = missionManager.currentMission.title;
            
            if (missionDescriptionText != null)
                missionDescriptionText.text = missionManager.currentMission.description;
            
            if (missionProgressBar != null)
            {
                float progress = missionManager.GetMissionProgressPercent(missionManager.currentMission.id);
                missionProgressBar.value = progress;
            }
        }
        else
        {
            if (missionPanel != null) missionPanel.SetActive(false);
        }
    }
    
    void UpdateAnimations()
    {
        // Add any additional animations here
    }
    
    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 100f) % 100f);
        
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
    
    // Public methods for external control
    public void ShowMission(string title, string description)
    {
        if (missionTitleText != null) missionTitleText.text = title;
        if (missionDescriptionText != null) missionDescriptionText.text = description;
        if (missionPanel != null) missionPanel.SetActive(true);
    }
    
    public void HideMission()
    {
        if (missionPanel != null) missionPanel.SetActive(false);
    }
    
    public void SetNitroAmount(float amount)
    {
        currentNitro = Mathf.Clamp01(amount);
    }
    
    public void FlashWarning(string warningType, float duration)
    {
        // Flash specific warning for duration
        StartCoroutine(FlashWarningCoroutine(warningType, duration));
    }
    
    private System.Collections.IEnumerator FlashWarningCoroutine(string warningType, float duration)
    {
        GameObject warning = null;
        
        switch (warningType.ToLower())
        {
            case "wrongway":
                warning = wrongWayWarning;
                break;
            case "lowhealth":
                warning = lowHealthWarning;
                break;
            case "speedlimit":
                warning = speedLimitWarning;
                break;
        }
        
        if (warning != null)
        {
            float timer = 0f;
            while (timer < duration)
            {
                warning.SetActive(!warning.activeInHierarchy);
                yield return new WaitForSeconds(0.2f);
                timer += 0.2f;
            }
            warning.SetActive(false);
        }
    }
}

