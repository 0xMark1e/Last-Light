using UnityEngine;

// A wall the player builds. Zombies chew through it; bullets fly over it.
public class Barricade : MonoBehaviour
{
    void Awake()
    {
        var sound = FindAnyObjectByType<Sound>();
        var health = GetComponent<Health>();
        health.Hurt += () => sound.Play(sound.barricadeHit, 0.5f);
        health.Died += () =>
        {
            sound.Play(sound.barricadeBreaks);
            Destroy(gameObject);
        };
    }
}
