using UnityEngine;

// Hurts a zombie standing on it every so often. Every hit wears the spikes down.
public class Spikes : MonoBehaviour
{
    public int damage = 1;
    public float secondsBetweenHits = 0.6f;
    public int wear = 2; // health the spikes lose per hit

    Health health;
    float nextHit;

    void Awake() => health = GetComponent<Health>();

    void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextHit || !other.TryGetComponent(out Zombie zombie)) return;
        nextHit = Time.time + secondsBetweenHits;
        zombie.GetComponent<Health>().Damage(damage);
        health.Damage(wear);
    }
}
