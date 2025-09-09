using UnityEngine;

/// <summary>
/// Toggle interior/exterior meshes and cameras.
/// Assign cockpitCamera and chaseCamera (or more) and interior mesh group.
/// </summary>
public class InteriorSwitch : MonoBehaviour
{
    public Camera cockpitCamera;
    public Camera chaseCamera;
    public GameObject interiorRoot; // contains interior meshes (dashboard, steering wheel visible)
    public GameObject exteriorRoot; // optional (body mesh group)

    public void SwitchToCockpit()
    {
        if (cockpitCamera) cockpitCamera.enabled = true;
        if (chaseCamera) chaseCamera.enabled = false;
        if (interiorRoot) interiorRoot.SetActive(true);
        if (exteriorRoot) exteriorRoot.SetActive(false);
    }

    public void SwitchToChase()
    {
        if (cockpitCamera) cockpitCamera.enabled = false;
        if (chaseCamera) chaseCamera.enabled = true;
        if (interiorRoot) interiorRoot.SetActive(false);
        if (exteriorRoot) exteriorRoot.SetActive(true);
    }

    public void ToggleLights(GameObject[] lights, bool on)
    {
        foreach (var l in lights) if (l) l.SetActive(on);
    }
}