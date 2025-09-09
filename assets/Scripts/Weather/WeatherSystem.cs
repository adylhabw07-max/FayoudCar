using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class WeatherSystem : MonoBehaviour
{
    [Header("Weather Settings")]
    public WeatherType currentWeather = WeatherType.Clear;
    public float weatherTransitionTime = 5f;
    
    [Header("Rain Settings")]
    public ParticleSystem rainParticles;
    public AudioSource rainAudioSource;
    public float rainIntensity = 1f;
    
    [Header("Fog Settings")]
    public float fogDensity = 0.01f;
    public Color fogColor = Color.gray;
    
    [Header("Wind Settings")]
    public WindZone windZone;
    public float windStrength = 1f;
    
    [Header("Lighting")]
    public Light sunLight;
    public Gradient sunColorGradient;
    public AnimationCurve sunIntensityCurve;
    
    [Header("Skybox")]
    public Material clearSkybox;
    public Material cloudySkybox;
    public Material stormySkybox;
    
    private WeatherType targetWeather;
    private float weatherTransitionProgress = 1f;
    private Coroutine weatherTransitionCoroutine;
    
    public enum WeatherType
    {
        Clear,
        Cloudy,
        LightRain,
        HeavyRain,
        Storm,
        Fog
    }

    void Start()
    {
        InitializeWeather();
    }

    void InitializeWeather()
    {
        targetWeather = currentWeather;
        ApplyWeatherImmediate(currentWeather);
    }

    public void ChangeWeather(WeatherType newWeather)
    {
        if (newWeather == targetWeather) return;
        
        targetWeather = newWeather;
        
        if (weatherTransitionCoroutine != null)
        {
            StopCoroutine(weatherTransitionCoroutine);
        }
        
        weatherTransitionCoroutine = StartCoroutine(TransitionWeather());
    }

    IEnumerator TransitionWeather()
    {
        WeatherType startWeather = currentWeather;
        weatherTransitionProgress = 0f;
        
        while (weatherTransitionProgress < 1f)
        {
            weatherTransitionProgress += Time.deltaTime / weatherTransitionTime;
            weatherTransitionProgress = Mathf.Clamp01(weatherTransitionProgress);
            
            ApplyWeatherTransition(startWeather, targetWeather, weatherTransitionProgress);
            
            yield return null;
        }
        
        currentWeather = targetWeather;
        ApplyWeatherImmediate(currentWeather);
    }

    void ApplyWeatherImmediate(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.Clear:
                ApplyClearWeather();
                break;
            case WeatherType.Cloudy:
                ApplyCloudyWeather();
                break;
            case WeatherType.LightRain:
                ApplyLightRainWeather();
                break;
            case WeatherType.HeavyRain:
                ApplyHeavyRainWeather();
                break;
            case WeatherType.Storm:
                ApplyStormWeather();
                break;
            case WeatherType.Fog:
                ApplyFogWeather();
                break;
        }
    }

    void ApplyWeatherTransition(WeatherType from, WeatherType to, float progress)
    {
        // Interpolate between weather states
        if (rainParticles != null)
        {
            var emission = rainParticles.emission;
            float fromRainRate = GetRainRateForWeather(from);
            float toRainRate = GetRainRateForWeather(to);
            emission.rateOverTime = Mathf.Lerp(fromRainRate, toRainRate, progress);
        }
        
        if (rainAudioSource != null)
        {
            float fromVolume = GetRainVolumeForWeather(from);
            float toVolume = GetRainVolumeForWeather(to);
            rainAudioSource.volume = Mathf.Lerp(fromVolume, toVolume, progress);
        }
        
        // Fog transition
        float fromFog = GetFogDensityForWeather(from);
        float toFog = GetFogDensityForWeather(to);
        RenderSettings.fogDensity = Mathf.Lerp(fromFog, toFog, progress);
        
        // Wind transition
        if (windZone != null)
        {
            float fromWind = GetWindStrengthForWeather(from);
            float toWind = GetWindStrengthForWeather(to);
            windZone.windMain = Mathf.Lerp(fromWind, toWind, progress);
        }
        
        // Skybox transition
        Material fromSkybox = GetSkyboxForWeather(from);
        Material toSkybox = GetSkyboxForWeather(to);
        if (fromSkybox != toSkybox && progress > 0.5f)
        {
            RenderSettings.skybox = toSkybox;
        }
    }

    void ApplyClearWeather()
    {
        SetRainIntensity(0f);
        SetFogDensity(0f);
        SetWindStrength(0.2f);
        SetSkybox(clearSkybox);
        SetSunIntensity(1f);
    }

    void ApplyCloudyWeather()
    {
        SetRainIntensity(0f);
        SetFogDensity(0.005f);
        SetWindStrength(0.5f);
        SetSkybox(cloudySkybox);
        SetSunIntensity(0.7f);
    }

    void ApplyLightRainWeather()
    {
        SetRainIntensity(0.3f);
        SetFogDensity(0.01f);
        SetWindStrength(0.7f);
        SetSkybox(cloudySkybox);
        SetSunIntensity(0.5f);
    }

    void ApplyHeavyRainWeather()
    {
        SetRainIntensity(0.8f);
        SetFogDensity(0.02f);
        SetWindStrength(1.2f);
        SetSkybox(stormySkybox);
        SetSunIntensity(0.3f);
    }

    void ApplyStormWeather()
    {
        SetRainIntensity(1f);
        SetFogDensity(0.03f);
        SetWindStrength(2f);
        SetSkybox(stormySkybox);
        SetSunIntensity(0.2f);
        
        // Add lightning effects here
        StartCoroutine(LightningEffect());
    }

    void ApplyFogWeather()
    {
        SetRainIntensity(0f);
        SetFogDensity(0.05f);
        SetWindStrength(0.1f);
        SetSkybox(cloudySkybox);
        SetSunIntensity(0.4f);
    }

    void SetRainIntensity(float intensity)
    {
        if (rainParticles != null)
        {
            var emission = rainParticles.emission;
            emission.rateOverTime = intensity * 1000f;
            
            if (intensity > 0f && !rainParticles.isPlaying)
            {
                rainParticles.Play();
            }
            else if (intensity <= 0f && rainParticles.isPlaying)
            {
                rainParticles.Stop();
            }
        }
        
        if (rainAudioSource != null)
        {
            rainAudioSource.volume = intensity * 0.5f;
            
            if (intensity > 0f && !rainAudioSource.isPlaying)
            {
                rainAudioSource.Play();
            }
            else if (intensity <= 0f && rainAudioSource.isPlaying)
            {
                rainAudioSource.Stop();
            }
        }
    }

    void SetFogDensity(float density)
    {
        RenderSettings.fog = density > 0f;
        RenderSettings.fogDensity = density;
        RenderSettings.fogColor = fogColor;
    }

    void SetWindStrength(float strength)
    {
        if (windZone != null)
        {
            windZone.windMain = strength;
            windZone.windTurbulence = strength * 0.5f;
        }
    }

    void SetSkybox(Material skybox)
    {
        if (skybox != null)
        {
            RenderSettings.skybox = skybox;
        }
    }

    void SetSunIntensity(float intensity)
    {
        if (sunLight != null)
        {
            sunLight.intensity = intensity;
        }
    }

    IEnumerator LightningEffect()
    {
        while (currentWeather == WeatherType.Storm)
        {
            yield return new WaitForSeconds(Random.Range(3f, 8f));
            
            if (sunLight != null)
            {
                float originalIntensity = sunLight.intensity;
                sunLight.intensity = 2f;
                yield return new WaitForSeconds(0.1f);
                sunLight.intensity = originalIntensity;
                yield return new WaitForSeconds(0.05f);
                sunLight.intensity = 1.5f;
                yield return new WaitForSeconds(0.05f);
                sunLight.intensity = originalIntensity;
            }
        }
    }

    // Helper methods for weather transitions
    float GetRainRateForWeather(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.LightRain: return 300f;
            case WeatherType.HeavyRain: return 800f;
            case WeatherType.Storm: return 1000f;
            default: return 0f;
        }
    }

    float GetRainVolumeForWeather(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.LightRain: return 0.15f;
            case WeatherType.HeavyRain: return 0.4f;
            case WeatherType.Storm: return 0.5f;
            default: return 0f;
        }
    }

    float GetFogDensityForWeather(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.Cloudy: return 0.005f;
            case WeatherType.LightRain: return 0.01f;
            case WeatherType.HeavyRain: return 0.02f;
            case WeatherType.Storm: return 0.03f;
            case WeatherType.Fog: return 0.05f;
            default: return 0f;
        }
    }

    float GetWindStrengthForWeather(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.Clear: return 0.2f;
            case WeatherType.Cloudy: return 0.5f;
            case WeatherType.LightRain: return 0.7f;
            case WeatherType.HeavyRain: return 1.2f;
            case WeatherType.Storm: return 2f;
            case WeatherType.Fog: return 0.1f;
            default: return 0.2f;
        }
    }

    Material GetSkyboxForWeather(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.Clear: return clearSkybox;
            case WeatherType.Storm: return stormySkybox;
            default: return cloudySkybox;
        }
    }

    // Public methods for external control
    public void SetRandomWeather()
    {
        WeatherType[] weatherTypes = System.Enum.GetValues(typeof(WeatherType)) as WeatherType[];
        WeatherType randomWeather = weatherTypes[Random.Range(0, weatherTypes.Length)];
        ChangeWeather(randomWeather);
    }

    public float GetCurrentRainIntensity()
    {
        return GetRainVolumeForWeather(currentWeather);
    }

    public bool IsRaining()
    {
        return currentWeather == WeatherType.LightRain || 
               currentWeather == WeatherType.HeavyRain || 
               currentWeather == WeatherType.Storm;
    }
}

