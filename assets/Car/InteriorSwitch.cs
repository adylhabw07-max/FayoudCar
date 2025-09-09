using UnityEngine;

public class InteriorSwitch : MonoBehaviour
{
    public Camera cockpitCamera;
    public Camera chaseCamera;
    public GameObject interiorRoot;
    public GameObject exteriorRoot;

    public GameObject[] headlights; // assign headlight gameobjects (enable/disable)
    public Light[] headlightsLights; // actual Light components to toggle intensity

    public void SwitchToCockpit()
    {
        if (cockpitCamera) cockpitCamera.enabled = true;
        if (chaseCamera) chaseCamera.enabled = false;
        if (interiorRoot) interiorRoot.SetActive(true);
        if (exteriorRoot) exteriorRoot.SetActive(true);
    }

    public void SwitchToChase()
    {
        if (cockpitCamera) cockpitCamera.enabled = false;
        if (chaseCamera) chaseCamera.enabled = true;
        if (interiorRoot) interiorRoot.SetActive(false);
        if (exteriorRoot) exteriorRoot.SetActive(true);
    }

    public void ToggleLights(bool on)
    {
        if (headlights != null)
        {
            foreach (var go in headlights) if (go) go.SetActive(on);
        }
        if (headlightsLights != null)
        {
            foreach (var l in headlightsLights) if (l) l.intensity = on ? 1f : 0f;
        }
    }
}