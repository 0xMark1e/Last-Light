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
    }

    public Weapon[] weapons =
    {
        new() { name = "Pistol", owned = true, shotsPerSecond = 4f, spread = 2f },
        new() { name = "Shotgun", shotsPerSecond = 1.2f, pellets = 6, spread = 25f },
        new() { name = "Rifle", automatic = true, shotsPerSecond = 8f, spread = 5f },
    };
    public Rigidbody2D bulletPrefab;
    public float bulletSpeed = 20f;
    public float bulletLifetime = 2f;
    public int ammo = 24;
    public int maxAmmo = 60;

    public Weapon Current => weapons[current];

    InputAction attack;
    int current;
    float nextShot;

    void Awake() => attack = InputSystem.actions.FindAction("Attack");

    public void Give(int slot)
    {
        weapons[slot].owned = true;
        current = slot;
    }

    void Update()
    {
        for (int i = 0; i < weapons.Length; i++)
            if (weapons[i].owned && Keyboard.current[Key.Digit1 + i].wasPressedThisFrame) current = i;

        bool trigger = Current.automatic ? attack.IsPressed() : attack.WasPressedThisFrame();
        if (!trigger || ammo <= 0 || Time.time < nextShot) return;
        nextShot = Time.time + 1f / Current.shotsPerSecond;
        ammo--;
        for (int i = 0; i < Current.pellets; i++)
        {
            var rotation = transform.rotation * Quaternion.Euler(0, 0, Random.Range(-Current.spread, Current.spread) / 2);
            var bullet = Instantiate(bulletPrefab, transform.position, rotation);
            bullet.linearVelocity = rotation * Vector3.right * bulletSpeed;
            bullet.GetComponent<Bullet>().damage = Current.damage;
            Destroy(bullet.gameObject, bulletLifetime);
        }
    }
}
