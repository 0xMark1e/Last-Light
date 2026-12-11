using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A runner's swollen belly. It goes off when the runner dies (shot, spiked, or caught in another blast), when it runs
// into a wall, stairs or gate (which loses half of the health it has left), or when it reaches the player.
// The blast kills every zombie close by and costs the player half their health if they are close too.
public class Exploder : MonoBehaviour
{
    public float radius = 2.5f;
    public Light2D blastLight; // a switched-off child: the blast lights it and leaves it behind for a moment
    public float lightSeconds = 0.15f;
    public Sprite speck;       // fire and smoke bits
    public Material glow;      // unlit, so the fire shows at night
    public Color fire = new(1f, 0.6f, 0.15f), smoke = new(0.3f, 0.27f, 0.25f);

    Health health;
    GameClock clock;
    Sound sound;
    CameraShake shake;
    Transform player;

    void Awake()
    {
        health = GetComponent<Health>();
        clock = FindAnyObjectByType<GameClock>();
        sound = FindAnyObjectByType<Sound>();
        shake = Camera.main.GetComponent<CameraShake>();
        player = GameObject.FindWithTag("Player").transform;
        health.Died += Explode;
    }

    void OnCollisionEnter2D(Collision2D hit)
    {
        if (!clock.IsNight) return; // asleep
        if (hit.collider.TryGetComponent(out Buildable piece))
        {
            if (piece.kind is not (Buildable.Kind.Wall or Buildable.Kind.Stairs or Buildable.Kind.Gate)) return;
            var barricade = piece.GetComponent<Health>();
            barricade.Damage(Mathf.CeilToInt(barricade.Current / 2f));
        }
        else if (!hit.collider.CompareTag("Player")) return;
        health.Damage(health.Current); // dying sets off the blast
    }

    void Explode()
    {
        Vector2 at = transform.position;
        var caught = new HashSet<Health>();
        foreach (var other in Physics2D.OverlapCircleAll(at, radius))
            if (other.TryGetComponent(out Health target) && target != health && caught.Add(target))
            {
                if (other.GetComponent<Zombie>()) target.Damage(target.Current);
                else if (other.CompareTag("Player")) target.Damage(Mathf.CeilToInt(target.max / 2f));
            }

        float distance = Vector2.Distance(at, player.position);
        sound.Play(sound.explosion, Mathf.Clamp01(1.2f - distance / 25f));
        shake.Shake(0.4f * Mathf.Clamp01(1 - distance / 14f), 0.4f);
        for (int i = 0; i < 30; i++)
        {
            bool flame = i % 3 != 0;
            Debris.Spawn(speck, glow, 6, at + Random.insideUnitCircle * 0.3f,
                Random.insideUnitCircle.normalized * Random.Range(1.5f, flame ? 9f : 4f), flame ? fire : smoke,
                Vector2.one * Random.Range(0.0625f, 0.1875f), Random.Range(0.35f, flame ? 0.7f : 1.3f), 5f, 200f);
        }
        blastLight.transform.SetParent(null, true);
        blastLight.gameObject.SetActive(true);
        Destroy(blastLight.gameObject, lightSeconds);
    }
}
