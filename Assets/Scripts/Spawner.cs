using UnityEngine;

// Each night sends a wave of zombies, more and faster every night. They appear on a ring around the player,
// just outside what the camera shows, wherever there is room to stand.
public class Spawner : MonoBehaviour
{
    public Zombie zombiePrefab;
    public int firstNightCount = 8;
    public int extraPerNight = 4;
    public float extraSpeedPerNight = 0.3f;
    public float spawnWindow = 0.75f; // the wave trickles in over this share of the night
    public float nearest = 14f, farthest = 18f;

    GameClock clock;
    Transform player;
    int waveNight, left;
    float interval, nextSpawn;

    void Awake()
    {
        clock = FindAnyObjectByType<GameClock>();
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (!clock.IsNight) return;
        if (clock.Night != waveNight)
        {
            waveNight = clock.Night;
            left = firstNightCount + extraPerNight * (waveNight - 1);
            interval = clock.nightLength * spawnWindow / left;
            nextSpawn = Time.time;
        }
        if (left == 0 || Time.time < nextSpawn) return;

        for (int tries = 0; tries < 12; tries++)
        {
            Vector2 at = (Vector2)player.position + Random.insideUnitCircle.normalized * Random.Range(nearest, farthest);
            if (Physics2D.OverlapCircle(at, 0.45f)) continue; // a building, tree, car or wall is in the way
            var zombie = Instantiate(zombiePrefab, at, Quaternion.identity);
            zombie.speed += extraSpeedPerNight * (waveNight - 1);
            left--;
            nextSpawn += interval;
            return;
        }
    }
}
