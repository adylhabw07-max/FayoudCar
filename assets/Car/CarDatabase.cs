using UnityEngine;

[CreateAssetMenu(fileName = "CarDatabase", menuName = "FayoudCar/CarDatabase", order = 10)]
public class CarDatabase : ScriptableObject
{
    [System.Serializable]
    public class CarEntry
    {
        public string id;
        public string displayName;
        public string brand;
        public Sprite thumbnail;
        public GameObject prefab; // prefab with AdvancedCarController and required setup
        public AudioClip[] engineAudioLayers; // ordered low->high
    }

    public CarEntry[] cars;

    public CarEntry GetById(string id)
    {
        foreach (var c in cars) if (c.id == id) return c;
        return null;
    }
}