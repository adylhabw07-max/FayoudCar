using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ReverbZone : MonoBehaviour
{
    public AudioMixerSnapshot reverbSnapshot;
    public float transitionTime = 0.3f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // tag player car as "Player"
        {
            if (reverbSnapshot != null) reverbSnapshot.TransitionTo(transitionTime);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // go back to exterior
            SoundManager.Instance?.TransitionToExterior(transitionTime);
        }
    }
}