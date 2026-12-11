using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;
    public Sound sound; // set by the gun that fired it
    public Color sparkColor = new(1f, 0.9f, 0.5f);
    public Color bloodColor = new(0.55f, 0.05f, 0.05f);

    void OnTriggerEnter2D(Collider2D other)
    {
        // Fly over pickups, other bullets, anything you built, and you (aiming up, the muzzle is inside your own collider)
        if (other.isTrigger || other.GetComponent<Buildable>() || other.GetComponent<Player>()) return;
        var look = GetComponent<SpriteRenderer>();
        Vector2 forward = GetComponent<Rigidbody2D>().linearVelocity.normalized;
        if (other.TryGetComponent(out Health health))
        {
            health.Damage(damage);
            Burst(look, health.flash ? health.flash.sharedMaterial : look.sharedMaterial, bloodColor, 4, forward, 1, 1.5f);
        }
        else
        {
            sound.Play(sound.bulletHitsWall, 0.4f);
            Burst(look, look.sharedMaterial, sparkColor, 5, -forward, look.sortingOrder, 0.25f);
        }
        Destroy(gameObject);
    }

    void Burst(SpriteRenderer look, Material material, Color color, int count, Vector2 direction, int order, float life)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = Quaternion.Euler(0, 0, Random.Range(-60f, 60f)) * direction * Random.Range(2f, 6f);
            float size = Random.value < 0.5f ? 0.0625f : 0.125f; // one or two pixels
            Debris.Spawn(look.sprite, material, order, transform.position, velocity, color, Vector2.one * size, life, 10f);
        }
    }
}
