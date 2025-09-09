using UnityEngine;

public class GasStationBuilder : MonoBehaviour
{
    public GameObject gasStationPrefab;

    public void CreateGasStation(Vector3 position)
    {
        Instantiate(gasStationPrefab, position, Quaternion.identity);
    }
}