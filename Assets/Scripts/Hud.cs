using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Health, ammo and wood bars in the top left with the gun and build piece, the clock at the top,
// short messages at the bottom, the win/lose screen, and the pause screen
// (Esc to pause or resume, Q while paused to quit to the title screen).
public class Hud : MonoBehaviour
{
    public Image healthBar, ammoBar, woodBar;
    public Text healthText, ammoText, woodText, weaponText, buildText, clockText, toastText;
    public GameObject endScreen, pauseScreen;
    public Text endTitle, endDetail;
    public float secondsBeforeRestartAllowed = 1f; // so a held fire button doesn't skip the screen
    public float toastSeconds = 2f;

    public int Kills { get; set; }

    Player player;
    Health health;
    Gun gun;
    Builder builder;
    GameClock clock;
    Sound sound;
    float endedAt = -1, toastUntil;
    int warnedNight;

    void Start()
    {
        sound = FindAnyObjectByType<Sound>();
        player = FindAnyObjectByType<Player>();
        health = player.GetComponent<Health>();
        gun = player.GetComponentInChildren<Gun>();
        builder = player.GetComponent<Builder>();
        clock = FindAnyObjectByType<GameClock>();
        toastText.text = "";
    }

    public void Toast(string message)
    {
        toastText.text = message;
        toastUntil = Time.time + toastSeconds;
    }

    void Update()
    {
        Show(healthBar, healthText, health.Current, health.max);
        Show(ammoBar, ammoText, gun.ammo, gun.maxAmmo);
        Show(woodBar, woodText, player.wood, player.maxWood);
        weaponText.text = gun.Current.name.ToUpper();
        buildText.text = builder.Building ? $"BUILDING {builder.Current.name.ToUpper()} ({builder.Current.cost} WOOD)  B STOP" : "B  BUILD";
        int seconds = Mathf.CeilToInt(clock.TimeLeft);
        clockText.text = clock.Won ? "SUNRISE" : $"{(clock.IsNight ? "NIGHT" : "DAY")} {clock.Night}   {seconds / 60}:{seconds % 60:00}";

        if (!clock.IsNight && !clock.Won && clock.TimeLeft < clock.fadeLength && warnedNight != clock.Night)
        {
            warnedNight = clock.Night;
            Toast("NIGHT IS FALLING");
        }
        float toastLeft = toastUntil - Time.time;
        toastText.color = new Color(1, 1, 1, Mathf.Clamp01(toastLeft / 0.5f));

        bool dead = health.Current <= 0;
        if (endedAt < 0 && (dead || clock.Won))
        {
            endedAt = Time.time;
            endScreen.SetActive(true);
            endTitle.text = dead ? "YOU DIED" : "YOU SURVIVED";
            endTitle.color = dead ? new Color(0.8f, 0.15f, 0.15f) : new Color(1f, 0.8f, 0.3f);
            endDetail.text = (dead
                ? $"The dead got you on {(clock.IsNight ? "night" : "day")} {clock.Night} of {clock.nights}"
                : $"You held out for all {clock.nights} nights") + $"\n{Kills} zombies put down";
            sound.Play(dead ? sound.lose : sound.win);
        }
        bool restart = Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
        if (endedAt >= 0 && Time.time > endedAt + secondsBeforeRestartAllowed && restart)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (endedAt < 0 && Keyboard.current.escapeKey.wasPressedThisFrame) SetPaused(!pauseScreen.activeSelf);
        if (pauseScreen.activeSelf && Keyboard.current.qKey.wasPressedThisFrame)
        {
            SetPaused(false);
            SceneManager.LoadScene("Menu");
        }
    }

    void SetPaused(bool paused)
    {
        pauseScreen.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
        AudioListener.pause = paused;
    }

    static void Show(Image bar, Text text, int value, int max)
    {
        bar.fillAmount = (float)value / max;
        text.text = Mathf.Max(value, 0).ToString();
    }
}
