using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public Transform aim; // turns toward the mouse; holds the body sprite and the gun
    public float secondsBeforeRestart = 2f;
    public int wood;
    public int maxWood = 20;

    Rigidbody2D body;
    InputAction move;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        GetComponent<Health>().Died += Die;
        move = InputSystem.actions.FindAction("Move");
    }

    void Die()
    {
        enabled = false;
        GetComponentInChildren<Gun>().enabled = false;
        GetComponent<BarricadeBuilder>().enabled = false;
        body.linearVelocity = Vector2.zero;
        Invoke(nameof(Restart), secondsBeforeRestart);
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouse - (Vector2)aim.position;
        aim.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    void FixedUpdate() => body.linearVelocity = move.ReadValue<Vector2>() * speed;
}
