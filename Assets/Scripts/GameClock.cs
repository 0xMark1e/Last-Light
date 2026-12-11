using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Runs day 1, night 1, day 2, ... night 5. Seeing the sunrise after the last night wins.
public class GameClock : MonoBehaviour
{
    public float dayLength = 120f;
    public float nightLength = 120f;
    public float fadeLength = 10f; // how long dusk and dawn take, at the end of each day and night
    public int nights = 5;
    public float secondsBeforeRestartAfterWin = 5f;

    public Light2D sun;
    public float dayBrightness = 1f;
    public float nightBrightness = 0.3f;
    public Color nightColor = new(0.45f, 0.55f, 1f);

    public int Night { get; private set; } = 1;
    public bool IsNight { get; private set; }
    public bool Won { get; private set; }

    float timeLeft;
    Color dayColor;

    void Awake()
    {
        timeLeft = dayLength;
        dayColor = sun.color;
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
    }

    void NextPhase()
    {
        if (!IsNight)
        {
            IsNight = true;
            timeLeft = nightLength;
        }
        else if (Night == nights)
        {
            IsNight = false;
            Won = true;
            Invoke(nameof(Restart), secondsBeforeRestartAfterWin);
        }
        else
        {
            IsNight = false;
            Night++;
            timeLeft = dayLength;
        }
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    // ponytail: placeholder readout, replaced by the real HUD in step 4
    void OnGUI()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        var text = Won ? $"You survived {nights} nights!" : $"{(IsNight ? "Night" : "Day")} {Night}   {seconds / 60}:{seconds % 60:00}";
        GUI.Label(new Rect(10, 30, 300, 30), text);
    }
}
