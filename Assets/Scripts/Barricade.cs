using UnityEngine;

// A wall the player builds. Zombies chew through it; bullets fly over it.
public class Barricade : MonoBehaviour
{
    void Awake() => GetComponent<Health>().Died += () => Destroy(gameObject);
}
