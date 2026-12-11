using UnityEngine;

// Walks straight at the player and bites while touching them.
// ponytail: no pathfinding, zombies slide along whatever is in the way; add it if they get stuck in the real town.
public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int biteDamage = 1;
    public float secondsBetweenBites = 1f;

    Rigidbody2D body;
    Transform player;
    float nextBite;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        GetComponent<Health>().Died += () => Destroy(gameObject);
    }

    void FixedUpdate()
    {
        Vector2 dir = ((Vector2)player.position - body.position).normalized;
        body.linearVelocity = dir * speed;
        body.rotation = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        if (Time.time < nextBite || !hit.collider.CompareTag("Player")) return;
        nextBite = Time.time + secondsBetweenBites;
        hit.collider.GetComponent<Health>().Damage(biteDamage);
    }
}
