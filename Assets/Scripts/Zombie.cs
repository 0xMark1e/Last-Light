using UnityEngine;

// Stands still and harmless by day. At night walks straight at the player, groans, and bites the player or any barricade it touches.
// ponytail: no pathfinding, zombies slide along whatever is in the way; add it if they get stuck in the town.
public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int biteDamage = 1;
    public float secondsBetweenBites = 1f;
    public float groansPerSecond = 0.05f;
    public float hearingDistance = 15f; // groans fade out with distance and are silent beyond this
    public SpriteRenderer sprite; // faces the camera, flips to look left or right

    Rigidbody2D body;
    Transform player;
    GameClock clock;
    Sound sound;
    float nextBite;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        clock = FindAnyObjectByType<GameClock>();
        sound = FindAnyObjectByType<Sound>();
        var health = GetComponent<Health>();
        health.Hurt += () => sound.Play(sound.zombieHit, 0.6f);
        health.Died += () =>
        {
            sound.Play(sound.zombieDies);
            Destroy(gameObject);
        };
    }

    void FixedUpdate()
    {
        if (!clock.IsNight)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 toPlayer = (Vector2)player.position - body.position;
        Vector2 dir = toPlayer.normalized;
        body.linearVelocity = dir * speed;
        sprite.flipX = dir.x < 0;
        if (Random.value < groansPerSecond * Time.fixedDeltaTime)
            sound.Play(sound.zombieGroan, 0.5f * Mathf.Clamp01(1 - toPlayer.magnitude / hearingDistance));
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (!clock.IsNight || Time.time < nextBite) return;
        if (!hit.collider.CompareTag("Player") && !hit.collider.GetComponent<Barricade>()) return;
        nextBite = Time.time + secondsBetweenBites;
        hit.collider.GetComponent<Health>().Damage(biteDamage);
    }
}
