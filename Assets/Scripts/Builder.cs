using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// B turns build mode on and off. While it is on, the gun holds fire and the chosen piece shows on the grid cell under
// the mouse: green if it is within reach, empty, and you have the wood, red if not. A click builds it there.
// Stairs turn so they lead up from the side the player builds them from; everything else looks the same from all sides.
// Mouse wheel (or Q / E) chooses the piece while building: wall, stairs, gate, spikes, fire barrel.
// Also keeps track of what is built where, so the player can tell when they stand on a wall or stairs.
public class Builder : MonoBehaviour
{
    [System.Serializable]
    public class Piece
    {
        public string name;
        public Buildable prefab;
        public int cost = 1;
    }

    public Piece[] pieces;
    public float reach = 3f;
    public SpriteRenderer ghost; // shows the piece where it would go: green if you can build there, red if something is in the way
    public Color canBuild = new(0.3f, 1f, 0.3f, 0.5f);
    public Color blocked = new(1f, 0.3f, 0.3f, 0.5f);

    public Piece Current => pieces[current];
    public bool Building { get; private set; }

    readonly Dictionary<Vector2Int, Buildable> built = new();
    Player player;
    Hud hud;
    Sound sound;
    int current;

    public static Vector2Int Cell(Vector2 position) => new(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
    public Buildable PieceAt(Vector2 position) => built.TryGetValue(Cell(position), out var piece) ? piece : null;
    public void Add(Buildable piece) => built[Cell(piece.transform.position)] = piece;

    // Every wall, stairs and gate: what runners go for
    public IEnumerable<Vector2Int> Barricades()
    {
        foreach (var (cell, piece) in built)
            if (piece.kind is Buildable.Kind.Wall or Buildable.Kind.Stairs or Buildable.Kind.Gate) yield return cell;
    }

    public bool NearestBarricade(Vector2 from, out Vector2 at)
    {
        at = default;
        float best = float.MaxValue;
        foreach (var cell in Barricades())
            if ((cell - from).sqrMagnitude < best)
            {
                best = (cell - from).sqrMagnitude;
                at = cell;
            }
        return best < float.MaxValue;
    }

    public void Remove(Buildable piece)
    {
        var cell = Cell(piece.transform.position);
        if (built.TryGetValue(cell, out var there) && there == piece) built.Remove(cell);
    }

    void Awake()
    {
        player = GetComponent<Player>();
        sound = FindAnyObjectByType<Sound>();
        hud = FindAnyObjectByType<Hud>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // paused
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            Building = !Building;
            sound.Play(sound.switchGun, 0.5f);
        }
        ghost.enabled = false;
        if (!Building) return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        int step = scroll > 0 || Keyboard.current.eKey.wasPressedThisFrame ? 1
            : scroll < 0 || Keyboard.current.qKey.wasPressedThisFrame ? -1 : 0;
        if (step != 0)
        {
            current = (current + step + pieces.Length) % pieces.Length;
            sound.Play(sound.switchGun, 0.5f);
        }

        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 cell = Cell(mouse);
        bool enoughWood = player.wood >= Current.cost;
        bool ok = enoughWood && Vector2.Distance(cell, transform.position) <= reach && !Physics2D.OverlapBox(cell, Vector2.one * 0.9f, 0);
        ghost.enabled = true;
        ghost.sprite = Current.prefab.GetComponent<SpriteRenderer>().sprite;
        ghost.transform.SetPositionAndRotation(cell, Facing(cell));
        ghost.color = ok ? canBuild : blocked;
        if (!Mouse.current.leftButton.wasPressedThisFrame && !Mouse.current.rightButton.wasPressedThisFrame) return;
        if (!enoughWood) hud.Toast("NOT ENOUGH WOOD");
        if (ok)
        {
            player.wood -= Current.cost;
            Instantiate(Current.prefab, cell, Facing(cell));
            sound.Play(sound.build);
        }
    }

    // Stairs take quarter turns so the bottom of the sprite points at the player
    Quaternion Facing(Vector2 cell)
    {
        if (Current.prefab.kind != Buildable.Kind.Stairs) return Quaternion.identity;
        Vector2 toPlayer = (Vector2)transform.position - cell;
        float angle = Mathf.Abs(toPlayer.x) > Mathf.Abs(toPlayer.y) ? Mathf.Sign(toPlayer.x) * 90 : toPlayer.y > 0 ? 180 : 0;
        return Quaternion.Euler(0, 0, angle);
    }

    void OnDisable()
    {
        Building = false;
        if (ghost) ghost.enabled = false;
    }
}
