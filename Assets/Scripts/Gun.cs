using UnityEngine;
using UnityEngine.InputSystem;

// Sits on the muzzle; fires along the muzzle's right (red) axis. Keys 1-3 switch between the guns you own.
// All guns share one ammo pool, one ammo per shot.
public class Gun : MonoBehaviour
{
    [System.Serializable]
    public class Weapon
    {
        public string name;
        public bool owned;
        public bool automatic;          // hold to fire; otherwise one shot per click
        public float shotsPerSecond = 4f;
        public int pellets = 1;
        public float spread = 2f;       // degrees, the whole cone
        public int damage = 1;
        public float shake = 0.08f;     // camera shake per shot
        public AudioClip[] sound;
        public Sprite sprite;           // shown in the player's hand
    }

    public Weapon[] weapons =
    {
        new() { name = "Pistol", owned = true, shotsPerSecond = 4f, spread = 2f, shake = 0.08f },
        new() { name = "Shotgun", shotsPerSecond = 1.2f, pellets = 6, spread = 25f, shake = 0.2f },
        new() { name = "Rifle", automatic = true, shotsPerSecond = 8f, spread = 5f, shake = 0.07f },
    };
    public Rigidbody2D bulletPrefab;
    public float bulletSpeed = 20f;
    public float bulletLifetime = 2f;
    public int ammo = 24;
    public int maxAmmo = 250;
    public GameObject flash; // muzzle flash sprite and light, shown for a moment per shot
    public SpriteRenderer held; // the gun in the player's hand
    public float flashSeconds = 0.05f;
    public float recoil = 0.6f;       // how far the gun kicks back per shot, times the gun's shake
    public float recoilRecovery = 10f; // per second
    public Color casingColor = new(0.85f, 0.65f, 0.25f);

    public Weapon Current => weapons[current];

    Sound sound;
    CameraShake shake;
    Builder builder;
    SpriteRenderer flashSprite;
    public Sprite Speck { get; private set; } // a plain square, for sparks, casings and chips
    Vector3 heldRest;
    int current;
    float nextShot, kick;

    void Start() => held.sprite = Current.sprite;

    void Awake()
    {
        sound = FindAnyObjectByType<Sound>();
        shake = Camera.main.GetComponent<CameraShake>();
        builder = GetComponentInParent<Builder>();
        flashSprite = flash.GetComponentInChildren<SpriteRenderer>(true);
        Speck = bulletPrefab.GetComponent<SpriteRenderer>().sprite;
        heldRest = held.transform.localPosition;
    }

    public void Give(int slot)
    {
        weapons[slot].owned = true;
        current = slot;
        held.sprite = Current.sprite;
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // paused
        kick = Mathf.MoveTowards(kick, 0, recoilRecovery * Time.deltaTime);
        held.transform.SetLocalPositionAndRotation(heldRest + Vector3.left * kick * Current.shake * recoil,
            Quaternion.Euler(0, 0, kick * 10f)); // back and muzzle up
        for (int i = 0; i < weapons.Length; i++)
            if (weapons[i].owned && i != current && Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
            {
                current = i;
                held.sprite = Current.sprite;
                sound.Play(sound.switchGun);
            }

        if (builder.Building) return; // clicks build instead
        var fire = Mouse.current.leftButton;
        bool trigger = Current.automatic ? fire.isPressed : fire.wasPressedThisFrame;
        if (!trigger || Time.time < nextShot) return;
        nextShot = Time.time + 1f / Current.shotsPerSecond;
        if (ammo <= 0)
        {
            sound.Play(sound.empty);
            return;
        }
        ammo--;
        sound.Play(Current.sound, 0.7f);
        shake.Shake(Current.shake, 0.12f);
        kick = 1;
        flash.transform.localScale = Vector3.one * Random.Range(0.75f, 1.25f);
        flashSprite.sortingOrder = held.sortingOrder + 2; // over the hands too
        flash.SetActive(true);
        CancelInvoke(nameof(HideFlash));
        Invoke(nameof(HideFlash), flashSeconds);

        // Spent casing flicks out of the underside of the gun and lands clear of your body
        var gun = held.transform;
        Vector2 eject = (gun.TransformVector(Vector3.down) + gun.TransformVector(Vector3.left) * 0.4f).normalized; // TransformVector follows the mirrored aim
        Debris.Spawn(Speck, held.sharedMaterial, 0, gun.position, eject * Random.Range(3f, 4.5f), casingColor,
            new Vector2(0.125f, 0.0625f), 4f, 7f, 400f);
        for (int i = 0; i < Current.pellets; i++)
        {
            var rotation = transform.rotation * Quaternion.Euler(0, 0, Random.Range(-Current.spread, Current.spread) / 2);
            var bullet = Instantiate(bulletPrefab, transform.position, rotation);
            bullet.linearVelocity = rotation * Vector3.right * bulletSpeed;
            var b = bullet.GetComponent<Bullet>();
            b.damage = Current.damage;
            b.sound = sound;
            Destroy(bullet.gameObject, bulletLifetime);
        }
    }

    void HideFlash() => flash.SetActive(false);
}
