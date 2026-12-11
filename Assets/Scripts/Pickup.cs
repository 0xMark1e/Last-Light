using UnityEngine;

// Something to scavenge: walk over it to take it. Anything above the carry limit is lost. It comes back each morning.
public class Pickup : MonoBehaviour
{
    public enum Kind { Ammo, Wood, Gun }

    public Kind kind;
    public int amount = 10; // ammo or wood; a gun comes with this much ammo
    public int gunSlot;     // Gun only: 1 = shotgun, 2 = rifle (0 is the pistol you start with)

    Sound sound;

    void Awake() => sound = FindAnyObjectByType<Sound>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<Player>();
        var gun = other.GetComponentInChildren<Gun>();
        if (kind == Kind.Wood) player.wood = Mathf.Min(player.wood + amount, player.maxWood);
        else gun.ammo = Mathf.Min(gun.ammo + amount, gun.maxAmmo);
        if (kind == Kind.Gun) gun.Give(gunSlot);
        sound.Play(kind == Kind.Wood ? sound.pickupWood : sound.pickupAmmo);
        gameObject.SetActive(false); // the clock brings it back next morning
    }
}
