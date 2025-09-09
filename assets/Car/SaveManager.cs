using UnityEngine;

public static class SaveManager
{
    private const string COLOR_KEY = "fayoud_car_color";
    private const string SELECTED_CAR_KEY = "fayoud_selected_car";

    public static void SaveColor(string carId, Color color)
    {
        string hex = ColorUtility.ToHtmlStringRGBA(color);
        PlayerPrefs.SetString($"{COLOR_KEY}_{carId}", hex);
        PlayerPrefs.Save();
    }

    public static bool TryLoadColor(string carId, out Color color)
    {
        color = Color.white;
        string key = $"{COLOR_KEY}_{carId}";
        if (!PlayerPrefs.HasKey(key)) return false;
        string hex = PlayerPrefs.GetString(key);
        if (ColorUtility.TryParseHtmlString("#" + hex, out color)) return true;
        return false;
    }

    public static void SaveSelectedCar(string carId)
    {
        PlayerPrefs.SetString(SELECTED_CAR_KEY, carId);
        PlayerPrefs.Save();
    }

    public static string LoadSelectedCar()
    {
        return PlayerPrefs.GetString(SELECTED_CAR_KEY, "");
    }
}