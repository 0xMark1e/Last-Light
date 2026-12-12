using UnityEngine;
using UnityEngine.InputSystem;

// Moves with WASD and turns to face the mouse, gun in both hands. Hold F next to a tree to chop it for wood.
// Stairs lead up onto walls. On top of a wall zombies can't reach you, walls stop blocking you, and you can only walk
// along walls and stairs. Walk back down the stairs to leave. If the wall under you breaks, you fall and get hurt.
public class Player : MonoBehaviour
{
    public float speed = 3.75f;
    public Transform aim;             // turns toward the mouse; holds the gun
    public SpriteRenderer sprite;     // the survivor seen from above, turned with the aim
    public SpriteRenderer gunSprite;
    public int wood;
    public int maxWood = 20;
    public float climbHeight = 0.4f;  // how far up you are drawn when standing on a wall
    public float secondsPerStep = 0.3f;
    public float chopReach = 1.6f;
    public float secondsPerChop = 0.4f;

    public bool Elevated { get; private set; } // standing on a wall
    public bool OnStairs { get; private set; }

    Rigidbody2D body;
    Health health;
    Builder builder;
    Sound sound;
    CameraShake shake;
    WorldGen world;
    Hud hud;
    Gun gun;
    Vector3 aimRest;
    int playerLayer, buildLayer, zombieLayer;
    float walkTime, nextStep, nextChop;
    bool toldAboutChopping;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        builder = GetComponent<Builder>();
        sound = FindAnyObjectByType<Sound>();
        shake = Camera.main.GetComponent<CameraShake>();
        world = FindAnyObjectByType<WorldGen>();
        hud = FindAnyObjectByType<Hud>();
        gun = GetComponentInChildren<Gun>();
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
        gun.enabled = false;
        builder.enabled = false;
        body.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouse - (Vector2)aim.position;
        aim.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        aim.localScale = new Vector3(1, dir.x < 0 ? -1 : 1, 1); // aiming left, mirror so the side-on gun stays upright
        sprite.transform.localRotation = aim.localRotation; // the body turns with the gun
        sprite.transform.localScale = aim.localScale;
        gunSprite.sortingOrder = sprite.sortingOrder - 1; // under the hands, so it is always held

        float height = Elevated ? climbHeight : OnStairs ? climbHeight / 2 : 0;
        float bob = walkTime > 0 ? Mathf.Abs(Mathf.Sin(walkTime * 14f)) * 0.06f : 0;
        sprite.transform.localPosition = new Vector3(0, height + bob, 0);
        aim.localPosition = aimRest + new Vector3(0, height + bob, 0);

        Chop();
    }

    // Hold F next to a tree: a piece of wood per chop, and after a few chops the tree falls
    void Chop()
    {
        bool holding = Keyboard.current.fKey.isPressed;
        if ((!holding && toldAboutChopping) || !world.FindTree(body.position, chopReach, out var tree)) return;
        if (!toldAboutChopping)
        {
            toldAboutChopping = true;
            hud.Toast("HOLD F TO CHOP TREES FOR WOOD");
        }
        if (!holding || Time.time < nextChop) return;
        nextChop = Time.time + secondsPerChop;
        if (wood >= maxWood)
        {
            hud.Toast("CAN'T CARRY MORE WOOD");
            return;
        }
        wood++;
        sound.Play(sound.barricadeHit, 0.6f);
        shake.Shake(0.05f, 0.08f);
        bool fell = world.Chop(tree);
        hud.Toast(fell ? "TIMBER!  +1 WOOD" : "+1 WOOD");
        Vector2 away = ((Vector2)tree - body.position).normalized;
        for (int i = 0; i < (fell ? 10 : 4); i++)
        {
            Vector2 velocity = Quaternion.Euler(0, 0, Random.Range(-80f, 80f)) * (fell ? Random.insideUnitCircle.normalized : -away) * Random.Range(1.5f, 4f);
            Color colour = fell && i % 2 == 0 ? new Color(0.48f, 0.68f, 0.17f) : new Color(0.77f, 0.56f, 0.36f); // leaves, wood chips
            Debris.Spawn(gun.Speck, sprite.sharedMaterial, 0, tree, velocity, colour, Vector2.one * 0.0625f, 1.2f, 8f);
        }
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

        Vector2 velocity = MoveKeys() * speed;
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

    // WASD or the arrow keys, read straight from the keyboard like every other key in the game
    static Vector2 MoveKeys()
    {
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
        float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
        return new Vector2(x, y).normalized;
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
