using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public Transform aim; // turns toward the mouse; holds the body sprite and the gun
    public float secondsBeforeRestart = 2f;

    Rigidbody2D body;
    Health health;
    InputAction move;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        health.Died += Die;
        move = InputSystem.actions.FindAction("Move");
    }

    void Die()
    {
        enabled = false;
        GetComponentInChildren<Gun>().enabled = false;
        body.linearVelocity = Vector2.zero;
        Invoke(nameof(Restart), secondsBeforeRestart);
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    // ponytail: placeholder readout, replaced by the real HUD in step 4
    void OnGUI() => GUI.Label(new Rect(10, 10, 200, 30), $"Health: {health.Current}/{health.max}");

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouse - (Vector2)aim.position;
        aim.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    void FixedUpdate() => body.linearVelocity = move.ReadValue<Vector2>() * speed;
}
