using UnityEngine;

public class SignBuilder : MonoBehaviour
{
    public GameObject signPrefab;

    public void CreateSign(Vector3 position, string text)
    {
        GameObject sign = Instantiate(signPrefab, position, Quaternion.identity);
        sign.GetComponentInChildren<TextMesh>().text = text;
    }
}