using UnityEngine;
using UnityEngine.UI;

// Health, ammo and wood bars in the top left, the clock at the top.
public class Hud : MonoBehaviour
{
    public Image healthBar, ammoBar, woodBar;
    public Text healthText, ammoText, woodText, weaponText, clockText;

    Player player;
    Health health;
    Gun gun;
    GameClock clock;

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
        clockText.text = clock.Won
            ? $"YOU SURVIVED {clock.nights} NIGHTS!"
            : $"{(clock.IsNight ? "NIGHT" : "DAY")} {clock.Night}   {seconds / 60}:{seconds % 60:00}";
    }

    static void Show(Image bar, Text text, int value, int max)
    {
        bar.fillAmount = (float)value / max;
        text.text = Mathf.Max(value, 0).ToString();
    }
}
