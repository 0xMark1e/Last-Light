using UnityEngine;

// Stands still and harmless by day. At night walks straight at the player and bites the player or any barricade it touches.
// ponytail: no pathfinding, zombies slide along whatever is in the way; add it if they get stuck in the real town.
public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int biteDamage = 1;
    public float secondsBetweenBites = 1f;
    public SpriteRenderer sprite; // faces the camera, flips to look left or right

    Rigidbody2D body;
    Transform player;
    GameClock clock;
    float nextBite;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        clock = FindAnyObjectByType<GameClock>();
        GetComponent<Health>().Died += () => Destroy(gameObject);
    }

    void FixedUpdate()
    {
        if (!clock.IsNight)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 dir = ((Vector2)player.position - body.position).normalized;
        body.linearVelocity = dir * speed;
        sprite.flipX = dir.x < 0;
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (!clock.IsNight || Time.time < nextBite) return;
        if (!hit.collider.CompareTag("Player") && !hit.collider.GetComponent<Barricade>()) return;
        nextBite = Time.time + secondsBetweenBites;
        hit.collider.GetComponent<Health>().Damage(biteDamage);
    }
}
