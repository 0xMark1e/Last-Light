using UnityEngine;

// Each night sends a wave of zombies in from the spawn points (this object's children): more and faster every night.
public class Spawner : MonoBehaviour
{
    public Zombie zombiePrefab;
    public int firstNightCount = 8;
    public int extraPerNight = 4;
    public float extraSpeedPerNight = 0.3f;
    public float spawnWindow = 0.75f; // the wave trickles in over this share of the night

    GameClock clock;
    int waveNight, left;
    float interval, nextSpawn;

    void Awake() => clock = FindAnyObjectByType<GameClock>();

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

        left--;
        nextSpawn += interval;
        var point = transform.GetChild(Random.Range(0, transform.childCount));
        var zombie = Instantiate(zombiePrefab, (Vector2)point.position + Random.insideUnitCircle * 0.5f, Quaternion.identity);
        zombie.speed += extraSpeedPerNight * (waveNight - 1);
    }
}
