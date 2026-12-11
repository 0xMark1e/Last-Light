using UnityEngine;

// Something the player builds with wood. Zombies chew through it; bullets fly over it.
//   Wall   - blocks zombies and you; climb on top from stairs
//   Stairs - you walk through and up onto walls, zombies can't
//   Gate   - you walk through, zombies can't
//   Spikes - hurt zombies that step on them (see Spikes)
//   Fire   - a burning barrel that lights up the night
public class Buildable : MonoBehaviour
{
    public enum Kind { Wall, Stairs, Gate, Spikes, Fire }

    public Kind kind;

    Builder builder;

    void Awake()
    {
        builder = FindAnyObjectByType<Builder>();
        builder.Add(this);
        var sound = FindAnyObjectByType<Sound>();
        var health = GetComponent<Health>();
        health.Hurt += () => sound.Play(sound.barricadeHit, 0.4f);
        health.Died += () =>
        {
            sound.Play(sound.barricadeBreaks);
            Destroy(gameObject);
        };
    }

    void OnDestroy()
    {
        if (builder) builder.Remove(this);
    }
}
