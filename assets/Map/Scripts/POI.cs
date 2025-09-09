using UnityEngine;

public enum POIType { GasStation, Bridge, Sign, Landmark }

public class POI : MonoBehaviour
{
    public POIType type;
    public string title;
    public string description;

    public void Interact()
    {
        // logic when player approaches (e.g., open UI, buy fuel, see landmark info)
        Debug.Log($"POI Interact: {type} - {title}");
    }
}