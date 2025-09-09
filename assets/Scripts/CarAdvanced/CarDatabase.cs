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
        public GameObject prefab; // assign the FBX/Prefab of the car
        public AudioClip[] engineAudioLayers; // low->high order
    }

    public CarEntry[] cars;

    public CarEntry GetById(string id)
    {
        foreach (var c in cars) if (c.id == id) return c;
        return null;
    }
}