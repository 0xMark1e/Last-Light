using UnityEngine;

// Stands still and harmless by day. At night walks straight at the player, groans, and bites the player
// or anything the player built that it touches. Zombies left far behind are removed.
// ponytail: no pathfinding, zombies slide along whatever is in the way; add it if they get stuck behind buildings.
public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int biteDamage = 1;
    public float secondsBetweenBites = 1f;
    public float groansPerSecond = 0.05f;
    public float hearingDistance = 15f; // groans fade out with distance and are silent beyond this
    public float forgetDistance = 50f;  // zombies this far from the player vanish
    public SpriteRenderer sprite;       // faces the camera, flips to look left or right
    public Decal bloodPrefab;

    Rigidbody2D body;
    Transform player;
    GameClock clock;
    Sound sound;
    float nextBite, walkTime;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        clock = FindAnyObjectByType<GameClock>();
        sound = FindAnyObjectByType<Sound>();
        var hud = FindAnyObjectByType<Hud>();
        var health = GetComponent<Health>();
        health.Hurt += () => sound.Play(sound.zombieHit, 0.6f);
        health.Died += () =>
        {
            sound.Play(sound.zombieDies);
            hud.Kills++;
            Instantiate(bloodPrefab, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * 90));
            Destroy(gameObject);
        };
        walkTime = Random.value * 10; // so a crowd doesn't bob in step
    }

    void FixedUpdate()
    {
        Vector2 toPlayer = (Vector2)player.position - body.position;
        if (transform.parent == null && toPlayer.sqrMagnitude > forgetDistance * forgetDistance)
        {
            Destroy(gameObject);
            return;
        }
        if (!clock.IsNight)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        if (transform.parent) transform.SetParent(null); // awake now: no longer belongs to the block it slept in

        Vector2 dir = toPlayer.normalized;
        body.linearVelocity = dir * speed;
        sprite.flipX = dir.x < 0;
        walkTime += Time.fixedDeltaTime;
        sprite.transform.localPosition = new Vector3(0, Mathf.Abs(Mathf.Sin(walkTime * 9f)) * 0.05f, 0);
        if (Random.value < groansPerSecond * Time.fixedDeltaTime)
            sound.Play(sound.zombieGroan, 0.5f * Mathf.Clamp01(1 - toPlayer.magnitude / hearingDistance));
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (!clock.IsNight || Time.time < nextBite) return;
        if (!hit.collider.CompareTag("Player") && !hit.collider.GetComponent<Buildable>()) return;
        nextBite = Time.time + secondsBetweenBites;
        hit.collider.GetComponent<Health>().Damage(biteDamage);
    }
}
