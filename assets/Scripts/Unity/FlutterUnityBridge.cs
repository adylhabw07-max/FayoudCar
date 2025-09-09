using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class FlutterUnityBridge : MonoBehaviour
{
    [Header("Bridge Settings")]
    public bool enableDebugLogs = true;
    
    // Singleton instance
    public static FlutterUnityBridge Instance { get; private set; }
    
    // Events for Unity components to subscribe to
    public static event Action<CarData> OnCarSelected;
    public static event Action<CustomizationData> OnCarCustomization;
    public static event Action OnGameStart;
    public static event Action OnGamePause;
    public static event Action OnGameResume;
    public static event Action OnGameExit;
    public static event Action<GraphicsSettings> OnGraphicsSettings;
    public static event Action<AudioSettings> OnAudioSettings;
    public static event Action<ControlSettings> OnControlSettings;
    public static event Action<WeatherData> OnWeatherChange;
    public static event Action<TimeData> OnTimeChange;
    public static event Action<MissionData> OnMissionStart;
    public static event Action<string> OnDebugMessage;
    
    // Game state
    private GameState currentGameState = GameState.Menu;
    private float currentScore = 0f;
    private float gameTime = 0f;
    private bool isGameRunning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeBridge();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeBridge()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[FlutterUnityBridge] Bridge initialized");
        }
        
        // Subscribe to game events
        SubscribeToGameEvents();
    }

    void SubscribeToGameEvents()
    {
        // Subscribe to car damage events
        CarDamageSystem.OnHealthChanged += HandleCarHealthChanged;
        
        // Subscribe to mission events
        MissionManager.OnMissionCompleted += HandleMissionCompleted;
        
        // Subscribe to achievement events
        AchievementManager.OnAchievementUnlocked += HandleAchievementUnlocked;
    }

    #region Flutter Message Handlers

    // Called from Flutter via Unity Widget
    public void OnCarSelected(string carDataJson)
    {
        try
        {
            var carData = JsonConvert.DeserializeObject<CarData>(carDataJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Car selected: {carData.name}");
            }
            OnCarSelected?.Invoke(carData);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing car data: {e.Message}");
        }
    }

    public void OnCarCustomization(string customizationJson)
    {
        try
        {
            var customization = JsonConvert.DeserializeObject<CustomizationData>(customizationJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Car customization received");
            }
            OnCarCustomization?.Invoke(customization);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing customization data: {e.Message}");
        }
    }

    public void StartGame()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[FlutterUnityBridge] Starting game");
        }
        
        currentGameState = GameState.Playing;
        isGameRunning = true;
        gameTime = 0f;
        
        OnGameStart?.Invoke();
        SendMessageToFlutter("game_started", new { timestamp = Time.time });
    }

    public void PauseGame()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[FlutterUnityBridge] Pausing game");
        }
        
        currentGameState = GameState.Paused;
        Time.timeScale = 0f;
        
        OnGamePause?.Invoke();
        SendMessageToFlutter("game_paused", new { timestamp = Time.time });
    }

    public void ResumeGame()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[FlutterUnityBridge] Resuming game");
        }
        
        currentGameState = GameState.Playing;
        Time.timeScale = 1f;
        
        OnGameResume?.Invoke();
        SendMessageToFlutter("game_resumed", new { timestamp = Time.time });
    }

    public void ExitGame()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[FlutterUnityBridge] Exiting game");
        }
        
        currentGameState = GameState.Menu;
        isGameRunning = false;
        Time.timeScale = 1f;
        
        OnGameExit?.Invoke();
        SendMessageToFlutter("game_ended", new { 
            score = currentScore, 
            time = gameTime 
        });
    }

    public void OnGraphicsSettings(string settingsJson)
    {
        try
        {
            var settings = JsonConvert.DeserializeObject<GraphicsSettings>(settingsJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Graphics settings: {settings.quality}");
            }
            OnGraphicsSettings?.Invoke(settings);
            ApplyGraphicsSettings(settings);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing graphics settings: {e.Message}");
        }
    }

    public void OnAudioSettings(string settingsJson)
    {
        try
        {
            var settings = JsonConvert.DeserializeObject<AudioSettings>(settingsJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Audio settings: Sound={settings.soundVolume}, Music={settings.musicVolume}");
            }
            OnAudioSettings?.Invoke(settings);
            ApplyAudioSettings(settings);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing audio settings: {e.Message}");
        }
    }

    public void OnControlSettings(string settingsJson)
    {
        try
        {
            var settings = JsonConvert.DeserializeObject<ControlSettings>(settingsJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Control settings received");
            }
            OnControlSettings?.Invoke(settings);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing control settings: {e.Message}");
        }
    }

    public void OnWeatherChange(string weatherJson)
    {
        try
        {
            var weather = JsonConvert.DeserializeObject<WeatherData>(weatherJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Weather change: {weather.type}");
            }
            OnWeatherChange?.Invoke(weather);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing weather data: {e.Message}");
        }
    }

    public void OnTimeChange(string timeJson)
    {
        try
        {
            var timeData = JsonConvert.DeserializeObject<TimeData>(timeJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Time change: {timeData.time}");
            }
            OnTimeChange?.Invoke(timeData);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing time data: {e.Message}");
        }
    }

    public void OnMissionStart(string missionJson)
    {
        try
        {
            var mission = JsonConvert.DeserializeObject<MissionData>(missionJson);
            if (enableDebugLogs)
            {
                Debug.Log($"[FlutterUnityBridge] Mission start: {mission.missionId}");
            }
            OnMissionStart?.Invoke(mission);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error parsing mission data: {e.Message}");
        }
    }

    public void OnDebugMessage(string message)
    {
        if (enableDebugLogs)
        {
            Debug.Log($"[FlutterUnityBridge] Debug from Flutter: {message}");
        }
        OnDebugMessage?.Invoke(message);
    }

    public void GetGameState()
    {
        var gameState = new
        {
            state = currentGameState.ToString(),
            score = currentScore,
            time = gameTime,
            isRunning = isGameRunning
        };
        
        SendMessageToFlutter("game_state", gameState);
    }

    #endregion

    #region Unity to Flutter Communication

    void SendMessageToFlutter(string type, object data)
    {
        try
        {
            var message = new
            {
                type = type,
                data = data
            };
            
            string json = JsonConvert.SerializeObject(message);
            
            // Send to Flutter via Unity Widget
            #if UNITY_ANDROID && !UNITY_EDITOR
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    // This would be handled by the Flutter Unity Widget
                    Debug.Log($"[FlutterUnityBridge] Sending to Flutter: {json}");
                }));
            }
            #else
            Debug.Log($"[FlutterUnityBridge] Would send to Flutter: {json}");
            #endif
        }
        catch (Exception e)
        {
            Debug.LogError($"[FlutterUnityBridge] Error sending message to Flutter: {e.Message}");
        }
    }

    #endregion

    #region Game Event Handlers

    void HandleCarHealthChanged(float health)
    {
        SendMessageToFlutter("car_damaged", new { health = health });
    }

    void HandleMissionCompleted(string missionId, int reward)
    {
        SendMessageToFlutter("mission_completed", new { 
            missionId = missionId, 
            reward = reward 
        });
    }

    void HandleAchievementUnlocked(string achievementId)
    {
        SendMessageToFlutter("achievement_unlocked", new { 
            achievementId = achievementId 
        });
    }

    #endregion

    #region Settings Application

    void ApplyGraphicsSettings(GraphicsSettings settings)
    {
        switch (settings.quality.ToLower())
        {
            case "low":
                QualitySettings.SetQualityLevel(0);
                break;
            case "medium":
                QualitySettings.SetQualityLevel(1);
                break;
            case "high":
                QualitySettings.SetQualityLevel(2);
                break;
            case "ultra":
                QualitySettings.SetQualityLevel(3);
                break;
        }
    }

    void ApplyAudioSettings(AudioSettings settings)
    {
        AudioListener.volume = settings.soundVolume;
        
        // Apply to specific audio sources if needed
        SoundManager soundManager = FindObjectOfType<SoundManager>();
        if (soundManager != null)
        {
            soundManager.SetMasterVolume(settings.soundVolume);
            soundManager.SetMusicVolume(settings.musicVolume);
        }
    }

    #endregion

    #region Public Methods

    public void UpdateScore(float score)
    {
        currentScore = score;
        SendMessageToFlutter("score_updated", new { score = score });
    }

    public void UpdateGameTime(float time)
    {
        gameTime = time;
    }

    public GameState GetCurrentGameState()
    {
        return currentGameState;
    }

    public bool IsGameRunning()
    {
        return isGameRunning;
    }

    #endregion

    void Update()
    {
        if (isGameRunning)
        {
            gameTime += Time.deltaTime;
        }
    }

    void OnDestroy()
    {
        // Unsubscribe from events
        if (CarDamageSystem.OnHealthChanged != null)
            CarDamageSystem.OnHealthChanged -= HandleCarHealthChanged;
    }

    #region Data Classes

    [Serializable]
    public class CarData
    {
        public string id;
        public string name;
        public string modelPath;
        public CarStats stats;
    }

    [Serializable]
    public class CarStats
    {
        public float speed;
        public float acceleration;
        public float handling;
        public float braking;
    }

    [Serializable]
    public class CustomizationData
    {
        public string paintColor;
        public string rimType;
        public string spoilerType;
        public Dictionary<string, object> additionalOptions;
    }

    [Serializable]
    public class GraphicsSettings
    {
        public string quality;
    }

    [Serializable]
    public class AudioSettings
    {
        public float soundVolume;
        public float musicVolume;
    }

    [Serializable]
    public class ControlSettings
    {
        public Dictionary<string, string> keyBindings;
        public float sensitivity;
    }

    [Serializable]
    public class WeatherData
    {
        public string type;
    }

    [Serializable]
    public class TimeData
    {
        public float time;
    }

    [Serializable]
    public class MissionData
    {
        public string missionId;
    }

    public enum GameState
    {
        Menu,
        Loading,
        Playing,
        Paused,
        GameOver
    }

    #endregion
}

