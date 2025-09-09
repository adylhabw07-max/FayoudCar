using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollisionSoundHandler : MonoBehaviour
{
    public SoundProfile profile;
    public float smallThreshold = 2f;
    public float largeThreshold = 8f;

    void OnCollisionEnter(Collision collision)
    {
        float impulse = collision.impulse.magnitude / Time.fixedDeltaTime; // rough force
        Vector3 pos = collision.contacts.Length > 0 ? collision.contacts[0].point : transform.position;

        if (profile == null) return;
        if (impulse < smallThreshold)
        {
            if (profile.collisionSmall != null) AudioPool.Instance.PlayOneShotAt(profile.collisionSmall, pos, Mathf.Clamp01(impulse / smallThreshold));
        }
        else if (impulse < largeThreshold)
        {
            if (profile.collisionLarge != null) AudioPool.Instance.PlayOneShotAt(profile.collisionLarge, pos, Mathf.Clamp01((impulse - smallThreshold) / (largeThreshold - smallThreshold)));
        }
        else
        {
            // big crash: use larger sound + possible UI alert
            if (profile.collisionLarge != null) AudioPool.Instance.PlayOneShotAt(profile.collisionLarge, pos, 1f);
        }
    }
}