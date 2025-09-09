using System;
using System.Collections.Generic;
using UnityEngine;

public class ProgressionSystem : MonoBehaviour
{
    [Header("Player Level")]
    public int currentLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 1000;
    public float xpMultiplier = 1.5f;
    
    [Header("Currency")]
    public int coins = 10000;
    public int gems = 100;
    
    [Header("Unlockables")]
    public List<UnlockableItem> unlockableItems = new List<UnlockableItem>();
    public List<string> unlockedItems = new List<string>();
    
    [Header("Statistics")]
    public PlayerStats playerStats = new PlayerStats();
    
    // Events
    public static event Action<int> OnLevelUp;
    public static event Action<int> OnXPGained;
    public static event Action<int> OnCoinsChanged;
    public static event Action<int> OnGemsChanged;
    public static event Action<UnlockableItem> OnItemUnlocked;
    public static event Action<PlayerStats> OnStatsUpdated;
    
    // Singleton
    public static ProgressionSystem Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadProgress();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitializeUnlockables();
    }

    void InitializeUnlockables()
    {
        if (unlockableItems.Count == 0)
        {
            CreateDefaultUnlockables();
        }
        
        // Check which items should be unlocked based on level
        CheckLevelUnlocks();
    }

    void CreateDefaultUnlockables()
    {
        // Cars
        var bmwM3 = new UnlockableItem
        {
            id = "bmw_m3",
            name = "BMW M3",
            type = UnlockType.Car,
            unlockLevel = 1,
            unlockPrice = 0,
            isUnlocked = true
        };
        unlockableItems.Add(bmwM3);
        
        var mercedesS = new UnlockableItem
        {
            id = "mercedes_s_class",
            name = "Mercedes S-Class",
            type = UnlockType.Car,
            unlockLevel = 5,
            unlockPrice = 15000
        };
        unlockableItems.Add(mercedesS);
        
        var audiR8 = new UnlockableItem
        {
            id = "audi_r8",
            name = "Audi R8",
            type = UnlockType.Car,
            unlockLevel = 10,
            unlockPrice = 25000
        };
        unlockableItems.Add(audiR8);
        
        // Tracks
        var cityTrack = new UnlockableItem
        {
            id = "city_track",
            name = "مسار المدينة",
            type = UnlockType.Track,
            unlockLevel = 1,
            unlockPrice = 0,
            isUnlocked = true
        };
        unlockableItems.Add(cityTrack);
        
        var desertTrack = new UnlockableItem
        {
            id = "desert_track",
            name = "مسار الصحراء",
            type = UnlockType.Track,
            unlockLevel = 8,
            unlockPrice = 10000
        };
        unlockableItems.Add(desertTrack);
        
        var mountainTrack = new UnlockableItem
        {
            id = "mountain_track",
            name = "مسار الجبال",
            type = UnlockType.Track,
            unlockLevel = 15,
            unlockPrice = 20000
        };
        unlockableItems.Add(mountainTrack);
        
        // Customizations
        var redPaint = new UnlockableItem
        {
            id = "red_paint",
            name = "طلاء أحمر",
            type = UnlockType.Customization,
            unlockLevel = 3,
            unlockPrice = 2000
        };
        unlockableItems.Add(redPaint);
        
        var sportRims = new UnlockableItem
        {
            id = "sport_rims",
            name = "جنوط رياضية",
            type = UnlockType.Customization,
            unlockLevel = 6,
            unlockPrice = 5000
        };
        unlockableItems.Add(sportRims);
        
        var carbonSpoiler = new UnlockableItem
        {
            id = "carbon_spoiler",
            name = "جناح كربون",
            type = UnlockType.Customization,
            unlockLevel = 12,
            unlockPrice = 8000
        };
        unlockableItems.Add(carbonSpoiler);
    }

    public void GainXP(int amount)
    {
        currentXP += amount;
        OnXPGained?.Invoke(amount);
        
        // Check for level up
        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
        
        SaveProgress();
    }

    void LevelUp()
    {
        currentXP -= xpToNextLevel;
        currentLevel++;
        
        // Calculate next level XP requirement
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);
        
        // Give level up rewards
        int coinReward = currentLevel * 500;
        int gemReward = currentLevel / 5;
        
        AddCoins(coinReward);
        if (gemReward > 0)
        {
            AddGems(gemReward);
        }
        
        OnLevelUp?.Invoke(currentLevel);
        
        // Check for new unlocks
        CheckLevelUnlocks();
        
        Debug.Log($"[ProgressionSystem] Level up! New level: {currentLevel}");
    }

    void CheckLevelUnlocks()
    {
        foreach (var item in unlockableItems)
        {
            if (!item.isUnlocked && currentLevel >= item.unlockLevel)
            {
                if (item.unlockPrice == 0)
                {
                    UnlockItem(item);
                }
            }
        }
    }

    public bool CanUnlockItem(UnlockableItem item)
    {
        if (item.isUnlocked) return false;
        if (currentLevel < item.unlockLevel) return false;
        if (coins < item.unlockPrice) return false;
        
        return true;
    }

    public bool UnlockItem(UnlockableItem item)
    {
        if (!CanUnlockItem(item) && item.unlockPrice > 0) return false;
        
        if (item.unlockPrice > 0)
        {
            SpendCoins(item.unlockPrice);
        }
        
        item.isUnlocked = true;
        unlockedItems.Add(item.id);
        
        OnItemUnlocked?.Invoke(item);
        
        Debug.Log($"[ProgressionSystem] Unlocked: {item.name}");
        SaveProgress();
        
        return true;
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        OnCoinsChanged?.Invoke(coins);
        SaveProgress();
    }

    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            OnCoinsChanged?.Invoke(coins);
            SaveProgress();
            return true;
        }
        return false;
    }

    public void AddGems(int amount)
    {
        gems += amount;
        OnGemsChanged?.Invoke(gems);
        SaveProgress();
    }

    public bool SpendGems(int amount)
    {
        if (gems >= amount)
        {
            gems -= amount;
            OnGemsChanged?.Invoke(gems);
            SaveProgress();
            return true;
        }
        return false;
    }

    public void UpdateStats(string statName, float value)
    {
        switch (statName.ToLower())
        {
            case "distance":
                playerStats.totalDistance += value;
                break;
            case "time":
                playerStats.totalPlayTime += value;
                break;
            case "crashes":
                playerStats.totalCrashes += (int)value;
                break;
            case "missions":
                playerStats.missionsCompleted += (int)value;
                break;
            case "topspeed":
                if (value > playerStats.topSpeed)
                    playerStats.topSpeed = value;
                break;
        }
        
        OnStatsUpdated?.Invoke(playerStats);
        SaveProgress();
    }

    public UnlockableItem GetItemById(string id)
    {
        return unlockableItems.Find(item => item.id == id);
    }

    public List<UnlockableItem> GetItemsByType(UnlockType type)
    {
        return unlockableItems.FindAll(item => item.type == type);
    }

    public List<UnlockableItem> GetUnlockedItems()
    {
        return unlockableItems.FindAll(item => item.isUnlocked);
    }

    public List<UnlockableItem> GetAvailableItems()
    {
        return unlockableItems.FindAll(item => !item.isUnlocked && currentLevel >= item.unlockLevel);
    }

    public float GetLevelProgress()
    {
        return (float)currentXP / xpToNextLevel;
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        PlayerPrefs.SetInt("PlayerXP", currentXP);
        PlayerPrefs.SetInt("XPToNextLevel", xpToNextLevel);
        PlayerPrefs.SetInt("PlayerCoins", coins);
        PlayerPrefs.SetInt("PlayerGems", gems);
        
        // Save unlocked items
        string unlockedItemsString = string.Join(",", unlockedItems);
        PlayerPrefs.SetString("UnlockedItems", unlockedItemsString);
        
        // Save stats
        PlayerPrefs.SetFloat("TotalDistance", playerStats.totalDistance);
        PlayerPrefs.SetFloat("TotalPlayTime", playerStats.totalPlayTime);
        PlayerPrefs.SetInt("TotalCrashes", playerStats.totalCrashes);
        PlayerPrefs.SetInt("MissionsCompleted", playerStats.missionsCompleted);
        PlayerPrefs.SetFloat("TopSpeed", playerStats.topSpeed);
        
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        currentXP = PlayerPrefs.GetInt("PlayerXP", 0);
        xpToNextLevel = PlayerPrefs.GetInt("XPToNextLevel", 1000);
        coins = PlayerPrefs.GetInt("PlayerCoins", 10000);
        gems = PlayerPrefs.GetInt("PlayerGems", 100);
        
        // Load unlocked items
        string unlockedItemsString = PlayerPrefs.GetString("UnlockedItems", "");
        if (!string.IsNullOrEmpty(unlockedItemsString))
        {
            unlockedItems = new List<string>(unlockedItemsString.Split(','));
        }
        
        // Load stats
        playerStats.totalDistance = PlayerPrefs.GetFloat("TotalDistance", 0f);
        playerStats.totalPlayTime = PlayerPrefs.GetFloat("TotalPlayTime", 0f);
        playerStats.totalCrashes = PlayerPrefs.GetInt("TotalCrashes", 0);
        playerStats.missionsCompleted = PlayerPrefs.GetInt("MissionsCompleted", 0);
        playerStats.topSpeed = PlayerPrefs.GetFloat("TopSpeed", 0f);
    }

    public void ResetProgress()
    {
        currentLevel = 1;
        currentXP = 0;
        xpToNextLevel = 1000;
        coins = 10000;
        gems = 100;
        unlockedItems.Clear();
        playerStats = new PlayerStats();
        
        // Reset unlocked status for all items
        foreach (var item in unlockableItems)
        {
            item.isUnlocked = (item.unlockLevel == 1 && item.unlockPrice == 0);
        }
        
        SaveProgress();
    }
}

[Serializable]
public class UnlockableItem
{
    public string id;
    public string name;
    public UnlockType type;
    public int unlockLevel;
    public int unlockPrice;
    public bool isUnlocked = false;
    public Sprite icon;
    public string description;
}

[Serializable]
public enum UnlockType
{
    Car,
    Track,
    Customization,
    Feature
}

[Serializable]
public class PlayerStats
{
    public float totalDistance = 0f;
    public float totalPlayTime = 0f;
    public int totalCrashes = 0;
    public int missionsCompleted = 0;
    public float topSpeed = 0f;
    public int gamesPlayed = 0;
    public int achievementsUnlocked = 0;
}

