using UnityEngine;

// Stands still and harmless by day. At night walks at the player, around houses, cars and trees, groans, and bites
// the player or anything the player built that it touches. Runners go for the nearest wall, stairs or gate instead,
// if there is one. Sometimes drops ammo or wood when it dies. Zombies left far behind are removed.
// ponytail: routes reach FlowField.Radius cells around the player; zombies farther out walk straight until they're closer.
public class Zombie : MonoBehaviour
{
    public float speed = 3.75f;
    public int biteDamage = 1;
    public float secondsBetweenBites = 1f;
    public float groansPerSecond = 0.05f;
    public float hearingDistance = 15f; // groans fade out with distance and are silent beyond this
    public float forgetDistance = 50f;  // zombies this far from the player vanish
    public SpriteRenderer sprite;       // the zombie seen from above, turned to face where it walks
    public float sway = 10f;            // degrees it rocks from side to side as it shambles
    public Decal bloodPrefab;
    public bool goesForBuildings;       // runners: the nearest wall, stairs or gate first, the player only when there are none
    public Pickup ammoDrop, woodDrop;
    public float dropChance = 0.1f;     // for each, so now and then a zombie drops both

    Rigidbody2D body;
    Transform player;
    GameClock clock;
    Builder builder;
    WorldGen world;
    Sound sound;
    float nextBite, walkTime;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        clock = FindAnyObjectByType<GameClock>();
        builder = FindAnyObjectByType<Builder>();
        world = FindAnyObjectByType<WorldGen>();
        sound = FindAnyObjectByType<Sound>();
        var hud = FindAnyObjectByType<Hud>();
        var health = GetComponent<Health>();
        health.Hurt += () => sound.Play(sound.zombieHit, 0.6f);
        health.Died += () =>
        {
            sound.Play(sound.zombieDies);
            hud.Kills++;
            Instantiate(bloodPrefab, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * 90));
            if (Random.value < dropChance) Instantiate(ammoDrop, transform.position + new Vector3(-0.2f, 0), Quaternion.identity);
            if (Random.value < dropChance) Instantiate(woodDrop, transform.position + new Vector3(0.2f, 0), Quaternion.identity);
            Destroy(gameObject);
        };
        walkTime = Random.value * 10; // so a crowd doesn't bob in step
        sprite.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f)); // asleep, facing anywhere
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

        Vector2 dir = Heading();
        body.linearVelocity = dir * speed;
        walkTime += Time.fixedDeltaTime;
        float facing = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + Mathf.Sin(walkTime * 4.5f) * sway;
        sprite.transform.SetLocalPositionAndRotation(new Vector3(0, Mathf.Abs(Mathf.Sin(walkTime * 9f)) * 0.05f, 0), Quaternion.Euler(0, 0, facing));
        if (Random.value < groansPerSecond * Time.fixedDeltaTime)
            sound.Play(sound.zombieGroan, 0.5f * Mathf.Clamp01(1 - toPlayer.magnitude / hearingDistance));
    }

    // Runners head for the nearest wall, stairs or gate, everyone else for the player. Both follow the routes around the
    // town, and go straight at their target once it's in the next cell or there's no route.
    Vector2 Heading()
    {
        Vector2 target = player.position;
        bool barricade = goesForBuildings && builder.NearestBarricade(body.position, out target);
        if (!barricade) target = player.position;
        var routes = barricade ? world.toBarricades : world.toPlayer;
        var centre = Builder.Cell(player.position);
        if (routes.Stale(0.25f)) routes.Build(centre, barricade ? builder.Barricades() : new[] { centre }, world.Blocked);
        return ((routes.Way(body.position, out var next) ? next : target) - body.position).normalized;
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (!clock.IsNight || Time.time < nextBite) return;
        if (!hit.collider.CompareTag("Player") && !hit.collider.GetComponent<Buildable>()) return;
        nextBite = Time.time + secondsBetweenBites;
        hit.collider.GetComponent<Health>().Damage(biteDamage);
    }
}
