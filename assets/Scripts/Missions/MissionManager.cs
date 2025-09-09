using System;
using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Header("Mission Settings")]
    public List<Mission> availableMissions = new List<Mission>();
    public Mission currentMission;
    public bool autoStartNextMission = true;
    
    [Header("UI References")]
    public GameObject missionUIPanel;
    public TMPro.TextMeshProUGUI missionTitleText;
    public TMPro.TextMeshProUGUI missionDescriptionText;
    public TMPro.TextMeshProUGUI missionProgressText;
    
    // Events
    public static event Action<Mission> OnMissionStarted;
    public static event Action<Mission, int> OnMissionCompleted;
    public static event Action<Mission> OnMissionFailed;
    public static event Action<Mission, float> OnMissionProgressUpdated;
    
    // Singleton
    public static MissionManager Instance { get; private set; }
    
    // Mission tracking
    private Dictionary<string, float> missionProgress = new Dictionary<string, float>();
    private List<Mission> completedMissions = new List<Mission>();
    private Queue<Mission> missionQueue = new Queue<Mission>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitializeMissions();
        
        if (availableMissions.Count > 0 && currentMission == null)
        {
            StartMission(availableMissions[0]);
        }
    }

    void InitializeMissions()
    {
        // Create default missions if none exist
        if (availableMissions.Count == 0)
        {
            CreateDefaultMissions();
        }
        
        // Initialize mission progress tracking
        foreach (Mission mission in availableMissions)
        {
            missionProgress[mission.id] = 0f;
        }
    }

    void CreateDefaultMissions()
    {
        // Tutorial Mission
        var tutorialMission = ScriptableObject.CreateInstance<Mission>();
        tutorialMission.id = "tutorial_drive";
        tutorialMission.title = "تعلم القيادة";
        tutorialMission.description = "قد السيارة لمسافة 1 كيلومتر";
        tutorialMission.type = MissionType.Drive;
        tutorialMission.targetValue = 1000f; // 1km in meters
        tutorialMission.reward = 100;
        tutorialMission.isCompleted = false;
        availableMissions.Add(tutorialMission);
        
        // Speed Mission
        var speedMission = ScriptableObject.CreateInstance<Mission>();
        speedMission.id = "speed_demon";
        speedMission.title = "شيطان السرعة";
        speedMission.description = "اوصل لسرعة 120 كم/س";
        speedMission.type = MissionType.Speed;
        speedMission.targetValue = 120f;
        speedMission.reward = 200;
        speedMission.isCompleted = false;
        availableMissions.Add(speedMission);
        
        // Collection Mission
        var collectMission = ScriptableObject.CreateInstance<Mission>();
        collectMission.id = "coin_collector";
        collectMission.title = "جامع العملات";
        collectMission.description = "اجمع 50 عملة ذهبية";
        collectMission.type = MissionType.Collect;
        collectMission.targetValue = 50f;
        collectMission.reward = 300;
        collectMission.isCompleted = false;
        availableMissions.Add(collectMission);
        
        // Time Mission
        var timeMission = ScriptableObject.CreateInstance<Mission>();
        timeMission.id = "time_trial";
        timeMission.title = "سباق الوقت";
        timeMission.description = "أكمل الحلبة في أقل من 2 دقيقة";
        timeMission.type = MissionType.Time;
        timeMission.targetValue = 120f; // 2 minutes
        timeMission.reward = 500;
        timeMission.isCompleted = false;
        availableMissions.Add(timeMission);
        
        // Survival Mission
        var survivalMission = ScriptableObject.CreateInstance<Mission>();
        survivalMission.id = "survivor";
        survivalMission.title = "الناجي";
        survivalMission.description = "قد لمدة 5 دقائق بدون حوادث";
        survivalMission.type = MissionType.Survival;
        survivalMission.targetValue = 300f; // 5 minutes
        survivalMission.reward = 400;
        survivalMission.isCompleted = false;
        availableMissions.Add(survivalMission);
    }

    public void StartMission(Mission mission)
    {
        if (mission == null || mission.isCompleted) return;
        
        currentMission = mission;
        missionProgress[mission.id] = 0f;
        
        UpdateMissionUI();
        OnMissionStarted?.Invoke(mission);
        
        Debug.Log($"[MissionManager] Started mission: {mission.title}");
    }

    public void UpdateMissionProgress(MissionType type, float value)
    {
        if (currentMission == null || currentMission.type != type) return;
        
        float previousProgress = missionProgress[currentMission.id];
        
        switch (type)
        {
            case MissionType.Drive:
            case MissionType.Collect:
            case MissionType.Survival:
                missionProgress[currentMission.id] += value;
                break;
                
            case MissionType.Speed:
            case MissionType.Time:
                missionProgress[currentMission.id] = Mathf.Max(missionProgress[currentMission.id], value);
                break;
        }
        
        float currentProgress = missionProgress[currentMission.id];
        float progressPercent = Mathf.Clamp01(currentProgress / currentMission.targetValue);
        
        OnMissionProgressUpdated?.Invoke(currentMission, progressPercent);
        
        // Check if mission is completed
        if (IsMissionCompleted(currentMission))
        {
            CompleteMission(currentMission);
        }
        else
        {
            UpdateMissionUI();
        }
    }

    bool IsMissionCompleted(Mission mission)
    {
        float progress = missionProgress[mission.id];
        
        switch (mission.type)
        {
            case MissionType.Drive:
            case MissionType.Collect:
            case MissionType.Speed:
            case MissionType.Survival:
                return progress >= mission.targetValue;
                
            case MissionType.Time:
                return progress <= mission.targetValue && progress > 0;
                
            default:
                return false;
        }
    }

    void CompleteMission(Mission mission)
    {
        mission.isCompleted = true;
        completedMissions.Add(mission);
        
        OnMissionCompleted?.Invoke(mission, mission.reward);
        
        Debug.Log($"[MissionManager] Completed mission: {mission.title} - Reward: {mission.reward}");
        
        // Start next mission if auto-start is enabled
        if (autoStartNextMission)
        {
            Mission nextMission = GetNextMission();
            if (nextMission != null)
            {
                StartMission(nextMission);
            }
            else
            {
                currentMission = null;
                HideMissionUI();
            }
        }
    }

    public void FailMission(Mission mission)
    {
        OnMissionFailed?.Invoke(mission);
        
        Debug.Log($"[MissionManager] Failed mission: {mission.title}");
        
        // Reset mission progress
        missionProgress[mission.id] = 0f;
        
        // Optionally restart the mission or move to next
        if (autoStartNextMission)
        {
            Mission nextMission = GetNextMission();
            if (nextMission != null)
            {
                StartMission(nextMission);
            }
        }
    }

    Mission GetNextMission()
    {
        foreach (Mission mission in availableMissions)
        {
            if (!mission.isCompleted)
            {
                return mission;
            }
        }
        return null;
    }

    void UpdateMissionUI()
    {
        if (currentMission == null)
        {
            HideMissionUI();
            return;
        }
        
        if (missionUIPanel != null)
        {
            missionUIPanel.SetActive(true);
        }
        
        if (missionTitleText != null)
        {
            missionTitleText.text = currentMission.title;
        }
        
        if (missionDescriptionText != null)
        {
            missionDescriptionText.text = currentMission.description;
        }
        
        if (missionProgressText != null)
        {
            float progress = missionProgress[currentMission.id];
            float progressPercent = (progress / currentMission.targetValue) * 100f;
            
            string progressText = "";
            switch (currentMission.type)
            {
                case MissionType.Drive:
                    progressText = $"{progress:F0}m / {currentMission.targetValue:F0}m";
                    break;
                case MissionType.Speed:
                    progressText = $"{progress:F0} km/h / {currentMission.targetValue:F0} km/h";
                    break;
                case MissionType.Collect:
                    progressText = $"{progress:F0} / {currentMission.targetValue:F0}";
                    break;
                case MissionType.Time:
                    progressText = $"{progress:F1}s / {currentMission.targetValue:F1}s";
                    break;
                case MissionType.Survival:
                    progressText = $"{progress:F0}s / {currentMission.targetValue:F0}s";
                    break;
            }
            
            missionProgressText.text = $"{progressText} ({progressPercent:F0}%)";
        }
    }

    void HideMissionUI()
    {
        if (missionUIPanel != null)
        {
            missionUIPanel.SetActive(false);
        }
    }

    // Public methods for external systems
    public void AddMission(Mission mission)
    {
        if (!availableMissions.Contains(mission))
        {
            availableMissions.Add(mission);
            missionProgress[mission.id] = 0f;
        }
    }

    public void RemoveMission(Mission mission)
    {
        availableMissions.Remove(mission);
        if (missionProgress.ContainsKey(mission.id))
        {
            missionProgress.Remove(mission.id);
        }
    }

    public Mission GetMissionById(string id)
    {
        return availableMissions.Find(m => m.id == id);
    }

    public List<Mission> GetCompletedMissions()
    {
        return new List<Mission>(completedMissions);
    }

    public List<Mission> GetAvailableMissions()
    {
        return availableMissions.FindAll(m => !m.isCompleted);
    }

    public float GetMissionProgress(string missionId)
    {
        return missionProgress.ContainsKey(missionId) ? missionProgress[missionId] : 0f;
    }

    public float GetMissionProgressPercent(string missionId)
    {
        Mission mission = GetMissionById(missionId);
        if (mission == null) return 0f;
        
        float progress = GetMissionProgress(missionId);
        return Mathf.Clamp01(progress / mission.targetValue);
    }

    // Event handlers for game systems
    public void OnPlayerDrove(float distance)
    {
        UpdateMissionProgress(MissionType.Drive, distance);
    }

    public void OnPlayerReachedSpeed(float speed)
    {
        UpdateMissionProgress(MissionType.Speed, speed);
    }

    public void OnPlayerCollectedItem()
    {
        UpdateMissionProgress(MissionType.Collect, 1f);
    }

    public void OnPlayerSurvived(float time)
    {
        UpdateMissionProgress(MissionType.Survival, time);
    }

    public void OnPlayerCompletedLap(float time)
    {
        UpdateMissionProgress(MissionType.Time, time);
    }
}

[Serializable]
public enum MissionType
{
    Drive,      // Drive a certain distance
    Speed,      // Reach a certain speed
    Collect,    // Collect items
    Time,       // Complete in certain time
    Survival    // Survive for certain time
}

[CreateAssetMenu(fileName = "New Mission", menuName = "FayoudCar/Mission")]
public class Mission : ScriptableObject
{
    public string id;
    public string title;
    public string description;
    public MissionType type;
    public float targetValue;
    public int reward;
    public bool isCompleted = false;
    public Sprite icon;
}

