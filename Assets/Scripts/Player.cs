using UnityEngine;
using UnityEngine.InputSystem;

// Moves with WASD, aims with the mouse.
// Stairs lead up onto walls. On top of a wall zombies can't reach you, walls stop blocking you, and you can only walk
// along walls and stairs. Walk back down the stairs to leave. If the wall under you breaks, you fall and get hurt.
public class Player : MonoBehaviour
{
    public float speed = 5f;
    public Transform aim;             // turns toward the mouse; holds the gun
    public SpriteRenderer sprite;     // faces the camera, flips to look left or right
    public SpriteRenderer gunSprite;
    public int wood;
    public int maxWood = 20;
    public float climbHeight = 0.4f;  // how far up you are drawn when standing on a wall
    public float secondsPerStep = 0.3f;

    public bool Elevated { get; private set; } // standing on a wall
    public bool OnStairs { get; private set; }

    Rigidbody2D body;
    InputAction move;
    Health health;
    Builder builder;
    Sound sound;
    CameraShake shake;
    Vector3 aimRest;
    int playerLayer, buildLayer, zombieLayer;
    float walkTime, nextStep;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        // Keyboard and mouse only. A connected gamepad whose stick rests off-centre (or a misread Bluetooth pad)
        // otherwise wins the Move action over WASD and the player can't be steered.
        InputSystem.actions.bindingMask = InputBinding.MaskByGroup("Keyboard&Mouse");
        move = InputSystem.actions.FindAction("Move");
        health = GetComponent<Health>();
        builder = GetComponent<Builder>();
        sound = FindAnyObjectByType<Sound>();
        shake = Camera.main.GetComponent<CameraShake>();
        aimRest = aim.localPosition;
        playerLayer = gameObject.layer;
        buildLayer = LayerMask.NameToLayer("Build");
        zombieLayer = LayerMask.NameToLayer("Zombie");
        Physics2D.IgnoreLayerCollision(playerLayer, LayerMask.NameToLayer("Passable"), true); // stairs and gates
        SetLevel(false, false);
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
        builder.enabled = false;
        body.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouse - (Vector2)aim.position;
        aim.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        sprite.flipX = dir.x < 0;
        aim.localScale = new Vector3(1, dir.x < 0 ? -1 : 1, 1); // mirror gun, muzzle and flash so the gun stays upright and in the lower hand
        gunSprite.sortingOrder = sprite.sortingOrder + (dir.y > Mathf.Abs(dir.x) * 0.6f ? -1 : 1); // aiming up, the gun is behind you

        float height = Elevated ? climbHeight : OnStairs ? climbHeight / 2 : 0;
        float bob = walkTime > 0 ? Mathf.Abs(Mathf.Sin(walkTime * 14f)) * 0.06f : 0;
        sprite.transform.localPosition = new Vector3(0, height + bob, 0);
        aim.localPosition = aimRest + new Vector3(0, height, 0);
    }

    void FixedUpdate()
    {
        var piece = builder.PieceAt(body.position);
        bool onWall = piece && piece.kind == Buildable.Kind.Wall;
        bool onStairs = piece && piece.kind == Buildable.Kind.Stairs;
        if (Elevated && !onWall && !onStairs)
        {
            health.Damage(1); // the wall under you broke
            if (!enabled) return;
        }
        if (onWall != Elevated || onStairs != OnStairs) SetLevel(onWall, onStairs);

        Vector2 velocity = move.ReadValue<Vector2>() * speed;
        if (Elevated)
        {
            // Up on the walls you can only step onto more wall or stairs
            const float edge = 0.3f;
            Vector2 at = body.position;
            float dt = Time.fixedDeltaTime;
            if (velocity.x != 0 && !CanStand(at + new Vector2(velocity.x * dt + Mathf.Sign(velocity.x) * edge, 0))) velocity.x = 0;
            if (velocity.y != 0 && !CanStand(at + new Vector2(0, velocity.y * dt + Mathf.Sign(velocity.y) * edge))) velocity.y = 0;
        }
        body.linearVelocity = velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            walkTime += Time.fixedDeltaTime;
            if (Time.time >= nextStep)
            {
                nextStep = Time.time + secondsPerStep;
                sound.Play(Elevated || OnStairs ? sound.woodSteps : sound.footsteps, 0.2f);
            }
        }
        else walkTime = 0;
    }

    bool CanStand(Vector2 position)
    {
        var piece = builder.PieceAt(position);
        return piece && (piece.kind == Buildable.Kind.Wall || piece.kind == Buildable.Kind.Stairs);
    }

    void SetLevel(bool elevated, bool stairs)
    {
        Elevated = elevated;
        OnStairs = stairs;
        Physics2D.IgnoreLayerCollision(playerLayer, buildLayer, elevated || stairs); // climb onto and walk along walls
        Physics2D.IgnoreLayerCollision(playerLayer, zombieLayer, elevated);         // up there zombies can't touch you
        sprite.sortingOrder = elevated ? 7 : 2;
    }
}
