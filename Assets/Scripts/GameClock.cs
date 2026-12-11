using UnityEngine;
using UnityEngine.Rendering.Universal;

// Runs day 1, night 1, day 2, ... night 5. Seeing the sunrise after the last night wins.
// Every new morning, all the loot that was picked up is back in its place.
public class GameClock : MonoBehaviour
{
    public float dayLength = 120f;
    public float nightLength = 120f;
    public float fadeLength = 10f; // how long dusk and dawn take, at the end of each day and night
    public int nights = 5;

    public Light2D sun;
    public float dayBrightness = 1f;
    public float nightBrightness = 0.15f;
    public Color nightColor = new(0.45f, 0.55f, 1f);
    public Light2D lamp; // the small light around the player, fades in as it gets dark
    public float lampBrightness = 0.8f;

    public int Night { get; private set; } = 1;
    public bool IsNight { get; private set; }
    public bool Won { get; private set; }
    public float TimeLeft => timeLeft;

    float timeLeft;
    Color dayColor;
    Sound sound;

    void Awake()
    {
        timeLeft = dayLength;
        dayColor = sun.color;
        sound = FindAnyObjectByType<Sound>();
        UpdateLight();
    }

    void Update()
    {
        if (Won) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0) NextPhase();
        else UpdateLight();
    }

    void UpdateLight()
    {
        float fade = Mathf.Clamp01(1 - timeLeft / fadeLength); // 0 until the last fadeLength seconds, then rises to 1
        float darkness = IsNight ? 1 - fade : fade;
        sun.intensity = Mathf.Lerp(dayBrightness, nightBrightness, darkness);
        sun.color = Color.Lerp(dayColor, nightColor, darkness);
        lamp.intensity = darkness * lampBrightness;
    }

    void NextPhase()
    {
        if (!IsNight)
        {
            IsNight = true;
            timeLeft = nightLength;
            sound.Play(sound.nightFalls);
        }
        else if (Night == nights)
        {
            IsNight = false;
            Won = true;
        }
        else
        {
            IsNight = false;
            Night++;
            timeLeft = dayLength;
            sound.Play(sound.dayBreaks);
            foreach (var pickup in FindObjectsByType<Pickup>(FindObjectsInactive.Include))
                pickup.gameObject.SetActive(true);
        }
    }
}
