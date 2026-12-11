using UnityEngine;

// Shakes the camera for a moment, fading out. The camera rides on the player, so this only nudges its local offset.
// The pixel-perfect camera snaps to 1/16 of a tile, so shakes much smaller than 0.06 don't show.
public class CameraShake : MonoBehaviour
{
    Vector3 rest;
    float strength, duration, until;

    void Awake() => rest = transform.localPosition;

    public void Shake(float amount, float seconds)
    {
        if (Time.time < until && amount < strength) return; // a bigger shake is already running
        strength = amount;
        duration = seconds;
        until = Time.time + seconds;
    }

    void LateUpdate()
    {
        float left = until - Time.time;
        transform.localPosition = left > 0 ? rest + (Vector3)(Random.insideUnitCircle * strength * left / duration) : rest;
    }
}
