using UnityEngine;
using UnityEngine.InputSystem;

// Sits on the muzzle; fires along the muzzle's right (red) axis while the attack button is held.
public class Gun : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public float bulletSpeed = 20f;
    public float shotsPerSecond = 6f;
    public float bulletLifetime = 2f;

    InputAction attack;
    float nextShot;

    void Awake() => attack = InputSystem.actions.FindAction("Attack");

    void Update()
    {
        if (!attack.IsPressed() || Time.time < nextShot) return;
        nextShot = Time.time + 1f / shotsPerSecond;
        var bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.linearVelocity = transform.right * bulletSpeed;
        Destroy(bullet.gameObject, bulletLifetime);
    }
}
