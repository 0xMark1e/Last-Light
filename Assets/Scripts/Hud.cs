using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Health, ammo and wood bars in the top left, the clock at the top, and the win/lose screen.
public class Hud : MonoBehaviour
{
    public Image healthBar, ammoBar, woodBar;
    public Text healthText, ammoText, woodText, weaponText, clockText;
    public GameObject endScreen;
    public Text endTitle, endDetail;
    public float secondsBeforeRestartAllowed = 1f; // so a held fire button doesn't skip the screen

    Player player;
    Health health;
    Gun gun;
    GameClock clock;
    float endedAt = -1;

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        health = player.GetComponent<Health>();
        gun = player.GetComponentInChildren<Gun>();
        clock = FindAnyObjectByType<GameClock>();
    }

    void Update()
    {
        Show(healthBar, healthText, health.Current, health.max);
        Show(ammoBar, ammoText, gun.ammo, gun.maxAmmo);
        Show(woodBar, woodText, player.wood, player.maxWood);
        weaponText.text = gun.Current.name.ToUpper();
        int seconds = Mathf.CeilToInt(clock.TimeLeft);
        clockText.text = clock.Won ? "SUNRISE" : $"{(clock.IsNight ? "NIGHT" : "DAY")} {clock.Night}   {seconds / 60}:{seconds % 60:00}";

        bool dead = health.Current <= 0;
        if (endedAt < 0 && (dead || clock.Won))
        {
            endedAt = Time.time;
            endScreen.SetActive(true);
            endTitle.text = dead ? "YOU DIED" : "YOU SURVIVED";
            endTitle.color = dead ? new Color(0.8f, 0.15f, 0.15f) : new Color(1f, 0.8f, 0.3f);
            endDetail.text = dead
                ? $"The dead got you on {(clock.IsNight ? "night" : "day")} {clock.Night} of {clock.nights}"
                : $"You held out for all {clock.nights} nights";
        }
        bool restart = Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
        if (endedAt >= 0 && Time.time > endedAt + secondsBeforeRestartAllowed && restart)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static void Show(Image bar, Text text, int value, int max)
    {
        bar.fillAmount = (float)value / max;
        text.text = Mathf.Max(value, 0).ToString();
    }
}
