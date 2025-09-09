using System;
using UnityEngine;
using UnityEngine.Rendering;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    [Range(0f, 24f)]
    public float currentTime = 12f;
    public float dayDuration = 120f; // Duration of a full day in seconds
    public bool autoAdvanceTime = true;
    
    [Header("Sun Settings")]
    public Light sunLight;
    public Gradient sunColor;
    public AnimationCurve sunIntensityCurve;
    public AnimationCurve sunAngleCurve;
    
    [Header("Moon Settings")]
    public Light moonLight;
    public Gradient moonColor;
    public AnimationCurve moonIntensityCurve;
    
    [Header("Ambient Settings")]
    public Gradient ambientColor;
    public Gradient fogColor;
    public AnimationCurve fogDensityCurve;
    
    [Header("Skybox Settings")]
    public Material skyboxMaterial;
    [Range(0f, 8f)]
    public float skyboxExposure = 1f;
    public AnimationCurve skyboxExposureCurve;
    
    [Header("Street Lights")]
    public GameObject[] streetLights;
    public AnimationCurve streetLightIntensityCurve;
    
    [Header("Car Headlights")]
    public bool autoControlHeadlights = true;
    
    // Events
    public static event Action<float> OnTimeChanged;
    public static event Action OnSunrise;
    public static event Action OnSunset;
    public static event Action OnMidnight;
    public static event Action OnNoon;
    
    private float timeSpeed;
    private bool wasDaytime = true;
    private bool hasTriggeredSunrise = false;
    private bool hasTriggeredSunset = false;
    private bool hasTriggeredMidnight = false;
    private bool hasTriggeredNoon = false;

    void Start()
    {
        timeSpeed = 24f / dayDuration;
        UpdateLighting();
    }

    void Update()
    {
        if (autoAdvanceTime)
        {
            AdvanceTime();
        }
        
        UpdateLighting();
        CheckTimeEvents();
    }

    void AdvanceTime()
    {
        currentTime += timeSpeed * Time.deltaTime;
        
        if (currentTime >= 24f)
        {
            currentTime -= 24f;
            ResetDailyEvents();
        }
        
        OnTimeChanged?.Invoke(currentTime);
    }

    void UpdateLighting()
    {
        float normalizedTime = currentTime / 24f;
        
        UpdateSun(normalizedTime);
        UpdateMoon(normalizedTime);
        UpdateAmbient(normalizedTime);
        UpdateSkybox(normalizedTime);
        UpdateStreetLights(normalizedTime);
        
        if (autoControlHeadlights)
        {
            UpdateCarHeadlights(normalizedTime);
        }
    }

    void UpdateSun(float normalizedTime)
    {
        if (sunLight == null) return;
        
        // Sun rotation (sunrise at 6, sunset at 18)
        float sunAngle = sunAngleCurve.Evaluate(normalizedTime) * 360f - 90f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, 30f, 0f);
        
        // Sun intensity and color
        float sunIntensity = sunIntensityCurve.Evaluate(normalizedTime);
        sunLight.intensity = sunIntensity;
        sunLight.color = sunColor.Evaluate(normalizedTime);
        
        // Enable/disable sun based on intensity
        sunLight.enabled = sunIntensity > 0.01f;
    }

    void UpdateMoon(float normalizedTime)
    {
        if (moonLight == null) return;
        
        // Moon rotation (opposite to sun)
        float moonAngle = (normalizedTime + 0.5f) % 1f;
        moonAngle = moonAngle * 360f - 90f;
        moonLight.transform.rotation = Quaternion.Euler(moonAngle, 210f, 0f);
        
        // Moon intensity and color
        float moonIntensity = moonIntensityCurve.Evaluate(normalizedTime);
        moonLight.intensity = moonIntensity;
        moonLight.color = moonColor.Evaluate(normalizedTime);
        
        // Enable/disable moon based on intensity
        moonLight.enabled = moonIntensity > 0.01f;
    }

    void UpdateAmbient(float normalizedTime)
    {
        // Ambient lighting
        RenderSettings.ambientLight = ambientColor.Evaluate(normalizedTime);
        
        // Fog
        RenderSettings.fogColor = fogColor.Evaluate(normalizedTime);
        RenderSettings.fogDensity = fogDensityCurve.Evaluate(normalizedTime);
    }

    void UpdateSkybox(float normalizedTime)
    {
        if (skyboxMaterial == null) return;
        
        float exposure = skyboxExposureCurve.Evaluate(normalizedTime) * skyboxExposure;
        skyboxMaterial.SetFloat("_Exposure", exposure);
        
        // Update sun position in skybox if it has sun direction property
        if (skyboxMaterial.HasProperty("_SunDirection") && sunLight != null)
        {
            skyboxMaterial.SetVector("_SunDirection", -sunLight.transform.forward);
        }
    }

    void UpdateStreetLights(float normalizedTime)
    {
        if (streetLights == null || streetLights.Length == 0) return;
        
        float intensity = streetLightIntensityCurve.Evaluate(normalizedTime);
        bool shouldBeOn = intensity > 0.1f;
        
        foreach (GameObject streetLight in streetLights)
        {
            if (streetLight == null) continue;
            
            Light light = streetLight.GetComponent<Light>();
            if (light != null)
            {
                light.enabled = shouldBeOn;
                light.intensity = intensity;
            }
            
            // Enable/disable any emissive materials
            Renderer renderer = streetLight.GetComponent<Renderer>();
            if (renderer != null && renderer.material.HasProperty("_EmissionColor"))
            {
                Color emissionColor = shouldBeOn ? Color.white * intensity : Color.black;
                renderer.material.SetColor("_EmissionColor", emissionColor);
            }
        }
    }

    void UpdateCarHeadlights(float normalizedTime)
    {
        // Find all cars and update their headlights
        AdvancedCarController[] cars = FindObjectsOfType<AdvancedCarController>();
        bool shouldHeadlightsBeOn = IsNightTime();
        
        foreach (AdvancedCarController car in cars)
        {
            // This would require a headlight component on the car
            CarHeadlights headlights = car.GetComponent<CarHeadlights>();
            if (headlights != null)
            {
                headlights.SetHeadlights(shouldHeadlightsBeOn);
            }
        }
    }

    void CheckTimeEvents()
    {
        // Sunrise (6 AM)
        if (currentTime >= 6f && currentTime < 6.1f && !hasTriggeredSunrise)
        {
            OnSunrise?.Invoke();
            hasTriggeredSunrise = true;
        }
        
        // Noon (12 PM)
        if (currentTime >= 12f && currentTime < 12.1f && !hasTriggeredNoon)
        {
            OnNoon?.Invoke();
            hasTriggeredNoon = true;
        }
        
        // Sunset (6 PM)
        if (currentTime >= 18f && currentTime < 18.1f && !hasTriggeredSunset)
        {
            OnSunset?.Invoke();
            hasTriggeredSunset = true;
        }
        
        // Midnight (12 AM)
        if (currentTime >= 0f && currentTime < 0.1f && !hasTriggeredMidnight)
        {
            OnMidnight?.Invoke();
            hasTriggeredMidnight = true;
        }
    }

    void ResetDailyEvents()
    {
        hasTriggeredSunrise = false;
        hasTriggeredSunset = false;
        hasTriggeredMidnight = false;
        hasTriggeredNoon = false;
    }

    // Public methods
    public void SetTime(float time)
    {
        currentTime = Mathf.Clamp(time, 0f, 24f);
        UpdateLighting();
    }

    public void SetTimeOfDay(TimeOfDay timeOfDay)
    {
        switch (timeOfDay)
        {
            case TimeOfDay.Dawn:
                SetTime(6f);
                break;
            case TimeOfDay.Morning:
                SetTime(9f);
                break;
            case TimeOfDay.Noon:
                SetTime(12f);
                break;
            case TimeOfDay.Afternoon:
                SetTime(15f);
                break;
            case TimeOfDay.Sunset:
                SetTime(18f);
                break;
            case TimeOfDay.Night:
                SetTime(21f);
                break;
            case TimeOfDay.Midnight:
                SetTime(0f);
                break;
        }
    }

    public bool IsDaytime()
    {
        return currentTime >= 6f && currentTime < 18f;
    }

    public bool IsNightTime()
    {
        return !IsDaytime();
    }

    public string GetTimeString()
    {
        int hours = Mathf.FloorToInt(currentTime);
        int minutes = Mathf.FloorToInt((currentTime - hours) * 60f);
        return string.Format("{0:00}:{1:00}", hours, minutes);
    }

    public float GetNormalizedTime()
    {
        return currentTime / 24f;
    }

    public enum TimeOfDay
    {
        Dawn,
        Morning,
        Noon,
        Afternoon,
        Sunset,
        Night,
        Midnight
    }
}

