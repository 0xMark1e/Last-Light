using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public Transform aim; // turns toward the mouse; holds the gun
    public SpriteRenderer sprite; // faces the camera, flips to look left or right
    public int wood;
    public int maxWood = 20;

    Rigidbody2D body;
    InputAction move;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        move = InputSystem.actions.FindAction("Move");
        var sound = FindAnyObjectByType<Sound>();
        var shake = Camera.main.GetComponent<CameraShake>();
        var health = GetComponent<Health>();
        health.Hurt += () =>
        {
            sound.Play(sound.playerHurt);
            shake.Shake(0.3f, 0.25f);
        };
        health.Died += Die;
    }

    void Die()
    {
        enabled = false;
        GetComponentInChildren<Gun>().enabled = false;
        GetComponent<BarricadeBuilder>().enabled = false;
        body.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouse - (Vector2)aim.position;
        aim.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        sprite.flipX = dir.x < 0;
    }

    void FixedUpdate() => body.linearVelocity = move.ReadValue<Vector2>() * speed;
}
