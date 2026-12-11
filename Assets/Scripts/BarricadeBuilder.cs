using UnityEngine;
using UnityEngine.InputSystem;

// Right-click builds a barricade on the grid cell under the mouse, if it is within reach, empty, and you have the wood.
public class BarricadeBuilder : MonoBehaviour
{
    public Barricade barricadePrefab;
    public int woodCost = 2;
    public float reach = 3f;
    public SpriteRenderer ghost; // shows where it would go: green if you can build there, red if something is in the way
    public Color canBuild = new(0.3f, 1f, 0.3f, 0.4f);
    public Color blocked = new(1f, 0.3f, 0.3f, 0.4f);

    Player player;
    Sound sound;

    void Awake()
    {
        player = GetComponent<Player>();
        sound = FindAnyObjectByType<Sound>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // paused
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 cell = new(Mathf.Round(mouse.x), Mathf.Round(mouse.y));
        ghost.enabled = player.wood >= woodCost && Vector2.Distance(cell, transform.position) <= reach;
        if (!ghost.enabled) return;

        ghost.transform.position = cell;
        bool free = !Physics2D.OverlapBox(cell, Vector2.one * 0.9f, 0);
        ghost.color = free ? canBuild : blocked;
        if (free && Mouse.current.rightButton.wasPressedThisFrame)
        {
            player.wood -= woodCost;
            Instantiate(barricadePrefab, cell, Quaternion.identity);
            sound.Play(sound.build);
        }
    }

    void OnDisable()
    {
        if (ghost) ghost.enabled = false;
    }
}
