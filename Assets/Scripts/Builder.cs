using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Right-click builds the chosen piece on the grid cell under the mouse, if it is within reach, empty, and you have the wood.
// Mouse wheel (or Q / E) chooses the piece: wall, stairs, gate, spikes, fire barrel.
// Also keeps track of what is built where, so the player can tell when they stand on a wall or stairs.
public class Builder : MonoBehaviour
{
    [System.Serializable]
    public class Piece
    {
        public string name;
        public Buildable prefab;
        public int cost = 2;
    }

    public Piece[] pieces;
    public float reach = 3f;
    public SpriteRenderer ghost; // shows the piece where it would go: green if you can build there, red if something is in the way
    public Color canBuild = new(0.3f, 1f, 0.3f, 0.5f);
    public Color blocked = new(1f, 0.3f, 0.3f, 0.5f);

    public Piece Current => pieces[current];

    readonly Dictionary<Vector2Int, Buildable> built = new();
    Player player;
    Sound sound;
    int current;

    public static Vector2Int Cell(Vector2 position) => new(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
    public Buildable PieceAt(Vector2 position) => built.TryGetValue(Cell(position), out var piece) ? piece : null;
    public void Add(Buildable piece) => built[Cell(piece.transform.position)] = piece;

    public void Remove(Buildable piece)
    {
        var cell = Cell(piece.transform.position);
        if (built.TryGetValue(cell, out var there) && there == piece) built.Remove(cell);
    }

    void Awake()
    {
        player = GetComponent<Player>();
        sound = FindAnyObjectByType<Sound>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // paused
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
        ghost.enabled = player.wood >= Current.cost && Vector2.Distance(cell, transform.position) <= reach;
        if (!ghost.enabled) return;

        ghost.sprite = Current.prefab.GetComponent<SpriteRenderer>().sprite;
        ghost.transform.position = cell;
        bool free = !Physics2D.OverlapBox(cell, Vector2.one * 0.9f, 0);
        ghost.color = free ? canBuild : blocked;
        if (free && Mouse.current.rightButton.wasPressedThisFrame)
        {
            player.wood -= Current.cost;
            Instantiate(Current.prefab, cell, Quaternion.identity);
            sound.Play(sound.build);
        }
    }

    void OnDisable()
    {
        if (ghost) ghost.enabled = false;
    }
}
