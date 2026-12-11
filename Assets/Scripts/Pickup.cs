using UnityEngine;

// Something to scavenge: walk over it to take it. Anything above the carry limit is lost.
// The town generator gives each piece an id, so loot taken today stays gone until the next morning.
// Loot a zombie drops has no id and is gone for good once taken.
public class Pickup : MonoBehaviour
{
    public enum Kind { Ammo, Wood, Gun }

    public Kind kind;
    public int amount = 10; // ammo or wood; a gun comes with this much ammo
    public int gunSlot;     // Gun only: 1 = shotgun, 2 = rifle (0 is the pistol you start with)
    [HideInInspector] public string id;
    [HideInInspector] public WorldGen world;

    Sound sound;
    Hud hud;

    void Awake()
    {
        sound = FindAnyObjectByType<Sound>();
        hud = FindAnyObjectByType<Hud>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<Player>();
        var gun = other.GetComponentInChildren<Gun>();
        if (kind == Kind.Wood) player.wood = Mathf.Min(player.wood + amount, player.maxWood);
        else gun.ammo = Mathf.Min(gun.ammo + amount, gun.maxAmmo);
        if (kind == Kind.Gun) gun.Give(gunSlot);
        sound.Play(kind == Kind.Wood ? sound.pickupWood : sound.pickupAmmo);
        hud.Toast(kind == Kind.Wood ? $"+{amount} WOOD" : kind == Kind.Ammo ? $"+{amount} AMMO" : $"{gun.weapons[gunSlot].name.ToUpper()}  +{amount} AMMO");
        if (world) world.Take(id);
        else Destroy(gameObject);
        gameObject.SetActive(false); // town loot is back next morning
    }
}
