using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Builds an endless town around the player out of 24x24-tile city blocks, generated from the run's seed.
// Every block has a two-lane road along its bottom and left edge, so the roads form a grid, then sidewalks and a lot:
// houses, a park, a parking lot, a patch of forest or a plaza, with loot and sleeping zombies.
// Blocks far from the player are removed, and built again the same way if the player comes back.
public class WorldGen : MonoBehaviour
{
    public const int Size = 24;
    public GameObject chunkPrefab;  // a Grid with Ground, Solid (with collider) and Details tilemaps
    public TileBase[] tiles;        // city tiles, each named tile_0000 after its place in the Kenney sheet
    public Zombie zombiePrefab;
    public Pickup ammoPrefab, woodPrefab, shotgunPrefab, riflePrefab;
    public int seed;                // 0 = a new town every run
    public int loadRadius = 1;      // blocks kept around the player's block in each direction
    public float gunChance = 0.05f; // chance that a piece of loot is a gun
    public int chopsPerTree = 3;    // wood a tree gives before it falls

    public readonly FlowField toPlayer = new(), toBarricades = new(); // routes every zombie shares, see Zombie

    const int Grass = 888, Sidewalk = 741, Asphalt = 714, Dirt = 892, None = -1;
    const int LaneLineH = 750, LaneLineV = 787; // white dashes on the top / left edge of a tile, between the two lanes
    const int RoadWidth = 4, LotStart = 5, LotEnd = 22; // roads are two lanes of two tiles; sidewalks at 4 and 23
    readonly int[] trees = { 512, 513, 515, 516 };
    readonly int[] props = { 605, 606, 530, 531, 496, 497, 533, 680 };
    readonly int[] roofs = { 0, 8, 16, 24 };
    readonly int[] walls = { 185, 189, 193 };
    readonly int[] doors = { 982, 985, 988 };
    // Top-left tile of each car: side views are 3x2 tiles, views from above 2x2
    readonly int[] carsLeft = { 623, 771, 919 }, carsRight = { 626, 774, 922 };
    readonly int[] carsUp = { 697, 845, 993 }, carsDown = { 699, 847, 995 };

    readonly Dictionary<int, TileBase> byId = new();
    readonly Dictionary<Vector2Int, GameObject> chunks = new();
    readonly Dictionary<Vector2Int, Tilemap> solids = new(); // each block's Solid layer: houses, cars, trees
    readonly HashSet<string> taken = new(); // loot picked up today
    readonly HashSet<Vector2Int> felled = new(); // trees cut down, by world cell; they don't grow back
    readonly Dictionary<Vector2Int, int> chopped = new(); // chops taken by trees still standing
    readonly List<Vector2Int> far = new();
    Transform player;

    void Awake()
    {
        if (seed == 0) seed = Random.Range(1, int.MaxValue);
        foreach (var tile in tiles) byId[int.Parse(tile.name.Substring(5))] = tile;
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        var here = new Vector2Int(Mathf.FloorToInt(player.position.x / Size), Mathf.FloorToInt(player.position.y / Size));
        for (int dx = -loadRadius; dx <= loadRadius; dx++)
            for (int dy = -loadRadius; dy <= loadRadius; dy++)
            {
                var block = here + new Vector2Int(dx, dy);
                if (!chunks.ContainsKey(block)) chunks[block] = Build(block);
            }
        far.Clear();
        foreach (var block in chunks.Keys)
            if (Mathf.Abs(block.x - here.x) > loadRadius + 1 || Mathf.Abs(block.y - here.y) > loadRadius + 1) far.Add(block);
        foreach (var block in far)
        {
            Destroy(chunks[block]);
            chunks.Remove(block);
            solids.Remove(block);
        }
    }

    public void Take(string lootId) => taken.Add(lootId);

    // Something solid stands on this cell (a house, a car, a tree), so zombies have to walk around it
    public bool Blocked(Vector2Int cell) => SolidAt(cell, out var local) is { } solid && solid.HasTile(local);

    // The nearest tree within reach of a spot, by world cell
    public bool FindTree(Vector2 near, float reach, out Vector2Int tree)
    {
        tree = default;
        float best = reach;
        var centre = Builder.Cell(near);
        int r = Mathf.CeilToInt(reach);
        for (int dx = -r; dx <= r; dx++)
            for (int dy = -r; dy <= r; dy++)
            {
                var cell = centre + new Vector2Int(dx, dy);
                float distance = Vector2.Distance(cell, near);
                if (distance > best || !IsTree(SolidAt(cell, out var local), local)) continue;
                best = distance;
                tree = cell;
            }
        return best < reach;
    }

    // One chop at a tree. Returns true when it falls; then it's gone for the rest of the run.
    public bool Chop(Vector2Int tree)
    {
        chopped[tree] = chopped.GetValueOrDefault(tree) + 1;
        if (chopped[tree] < chopsPerTree) return false;
        chopped.Remove(tree);
        felled.Add(tree);
        SolidAt(tree, out var local).SetTile(local, null);
        return true;
    }

    Tilemap SolidAt(Vector2Int cell, out Vector3Int local)
    {
        var block = new Vector2Int(Mathf.FloorToInt((float)cell.x / Size), Mathf.FloorToInt((float)cell.y / Size));
        local = new Vector3Int(cell.x - block.x * Size, cell.y - block.y * Size, 0);
        return solids.GetValueOrDefault(block);
    }

    bool IsTree(Tilemap solid, Vector3Int local) =>
        solid && solid.GetTile(local) is { } tile && System.Array.IndexOf(trees, int.Parse(tile.name.Substring(5))) >= 0;

    // A new morning: every piece of loot is back
    public void NewDay()
    {
        taken.Clear();
        foreach (var chunk in chunks.Values)
            foreach (var pickup in chunk.GetComponentsInChildren<Pickup>(true))
                pickup.gameObject.SetActive(true);
    }

    // Everything one block needs, worked out before any tile or object is made
    class Plan
    {
        public readonly int[] ground = new int[Size * Size], solid = new int[Size * Size], detail = new int[Size * Size];
        public readonly bool[] used = new bool[Size * Size]; // cells already holding loot or a zombie
        public readonly List<(Vector2Int cell, char kind)> loot = new();
        public readonly List<Vector2Int> zombies = new();
        public readonly System.Random rnd;
        public readonly Vector2Int block;

        public Plan(int seed, Vector2Int block)
        {
            this.block = block;
            rnd = new System.Random(seed);
            System.Array.Fill(ground, None);
            System.Array.Fill(solid, None);
            System.Array.Fill(detail, None);
        }

        public int Range(int min, int max) => rnd.Next(min, max + 1);
        public int Pick(int[] options) => options[rnd.Next(options.Length)];
        public bool Chance(double p) => rnd.NextDouble() < p;
        public bool Open(int x, int y) => x >= 0 && y >= 0 && x < Size && y < Size && solid[x + y * Size] == None && !used[x + y * Size];
        public void Set(int[] layer, int x, int y, int id) => layer[x + y * Size] = id;
        public Vector2Int World(int x, int y) => new(block.x * Size + x, block.y * Size + y);
        public bool NearStart(int x, int y) => World(x, y).sqrMagnitude < 8 * 8;

        public bool AreaOpen(int x0, int y0, int w, int h)
        {
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                    if (!Open(x, y) || NearStart(x, y)) return false;
            return true;
        }

        public bool RandomOpenCell(out Vector2Int cell)
        {
            for (int tries = 0; tries < 40; tries++)
            {
                int x = Range(LotStart, LotEnd), y = Range(LotStart, LotEnd);
                if (Open(x, y)) { cell = new Vector2Int(x, y); return true; }
            }
            cell = default;
            return false;
        }

        // Wood is scarce: half the wood rolled never shows up. Ammo turns up half as often again, somewhere else in the lot.
        public void AddLoot(Vector2Int cell, char kind)
        {
            if (kind == 'w' && Chance(0.5)) return;
            loot.Add((cell, kind));
            used[cell.x + cell.y * Size] = true;
            if (kind == 'a' && Chance(0.5) && RandomOpenCell(out var extra))
            {
                loot.Add((extra, 'a'));
                used[extra.x + extra.y * Size] = true;
            }
        }
    }

    GameObject Build(Vector2Int block)
    {
        int hash;
        unchecked { hash = (seed * 73856093) ^ (block.x * 19349663) ^ (block.y * 83492791); }
        var p = new Plan(hash, block);

        // Two-lane roads on the bottom and left four tiles, dashed between the lanes; sidewalks around the lot
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
            {
                bool roadX = x < RoadWidth, roadY = y < RoadWidth;
                int id = roadX && roadY ? Asphalt
                    : roadY ? (y == 1 ? LaneLineH : Asphalt)
                    : roadX ? (x == 2 ? LaneLineV : Asphalt)
                    : x == RoadWidth || y == RoadWidth || x == Size - 1 || y == Size - 1 ? Sidewalk
                    : Grass;
                p.Set(p.ground, x, y, id);
            }

        double kind = p.rnd.NextDouble();
        if (kind < 0.45) Houses(p);
        else if (kind < 0.6) Park(p);
        else if (kind < 0.72) Parking(p);
        else if (kind < 0.88) Forest(p);
        else Plaza(p);
        RoadClutter(p);

        int distance = Mathf.Max(Mathf.Abs(block.x), Mathf.Abs(block.y));
        int sleepers = p.Range(0, 2) + (distance > 2 ? 1 : 0);
        for (int i = 0; i < sleepers; i++)
            if (p.RandomOpenCell(out var cell) && !p.NearStart(cell.x, cell.y))
            {
                p.zombies.Add(cell);
                p.used[cell.x + cell.y * Size] = true;
            }

        for (int i = 0; i < p.solid.Length; i++)
            if (felled.Contains(p.World(i % Size, i / Size))) p.solid[i] = None;

        var chunk = Instantiate(chunkPrefab, new Vector3(block.x * Size - 0.5f, block.y * Size - 0.5f, 0), Quaternion.identity, transform);
        chunk.name = $"Block {block.x},{block.y}";
        Fill(chunk.transform.Find("Ground"), p.ground);
        Fill(chunk.transform.Find("Solid"), p.solid);
        solids[block] = chunk.transform.Find("Solid").GetComponent<Tilemap>();
        Fill(chunk.transform.Find("Details"), p.detail);

        for (int i = 0; i < p.loot.Count; i++)
        {
            var (cell, lootKind) = p.loot[i];
            Vector2 at = p.World(cell.x, cell.y);
            if (Physics2D.OverlapCircle(at, 0.3f)) continue; // something the player built is standing here
            var prefab = lootKind == 'a' ? ammoPrefab : lootKind == 'w' ? woodPrefab : lootKind == 's' ? shotgunPrefab : riflePrefab;
            var pickup = Instantiate(prefab, at, Quaternion.identity, chunk.transform);
            pickup.id = $"{block.x},{block.y},{i}";
            pickup.world = this;
            if (taken.Contains(pickup.id)) pickup.gameObject.SetActive(false);
        }
        foreach (var cell in p.zombies)
        {
            Vector2 at = p.World(cell.x, cell.y);
            if (!Physics2D.OverlapCircle(at, 0.4f)) Instantiate(zombiePrefab, at, Quaternion.identity, chunk.transform);
        }
        return chunk;
    }

    void Fill(Transform layer, int[] ids)
    {
        var block = new TileBase[ids.Length];
        for (int i = 0; i < ids.Length; i++)
            if (ids[i] != None) block[i] = byId[ids[i]];
        layer.GetComponent<Tilemap>().SetTilesBlock(new BoundsInt(0, 0, 0, Size, Size, 1), block);
    }

    // Loot rolls: mostly the usual kind for the place, sometimes a gun
    char Roll(Plan p, char usual, char other, double usualChance) =>
        p.Chance(gunChance) ? (p.Chance(0.5) ? 's' : 'r') : p.Chance(usualChance) ? usual : other;

    void Houses(Plan p)
    {
        int wanted = p.Range(1, 3);
        for (int built = 0, tries = 0; built < wanted && tries < 30; tries++)
        {
            int w = p.Range(6, 10), h = p.Range(5, 8);
            int x0 = p.Range(LotStart, LotEnd + 1 - w), y0 = p.Range(LotStart + 1, LotEnd + 1 - h); // keeps a row in front of the door
            if (!p.AreaOpen(x0 - 1, y0 - 1, w + 2, h + 2)) continue;
            Building(p, x0, y0, w, h);
            built++;
            if (p.Chance(0.7)) p.AddLoot(new Vector2Int(x0 + w / 2, y0 - 1), Roll(p, 'a', 'w', 0.55));
        }
        Scatter(p, trees, p.Range(1, 4));
        Scatter(p, props, p.Range(1, 3));
        for (int i = p.Range(0, 2); i > 0; i--)
            if (p.RandomOpenCell(out var cell)) p.AddLoot(cell, Roll(p, 'a', 'w', 0.5));
    }

    void Building(Plan p, int x0, int y0, int w, int h)
    {
        int roof = p.Pick(roofs), wall = p.Pick(walls), door = p.Pick(doors);
        int window = wall == 189 ? 728 : 617;
        for (int x = x0; x < x0 + w; x++)
            for (int y = y0; y < y0 + h; y++)
            {
                bool left = x == x0, right = x == x0 + w - 1;
                int column = left ? 1 : right ? 3 : 2;
                if (y == y0)
                {
                    p.Set(p.solid, x, y, wall + 111 + column);
                    if (x == x0 + w / 2) p.Set(p.detail, x, y, door);
                    else if (x == x0 + 1 || x == x0 + w - 2) p.Set(p.detail, x, y, window);
                }
                else if (y == y0 + 1)
                {
                    p.Set(p.solid, x, y, wall + 148 + column);
                    if (!left && !right && (x - x0) % 2 == 1) p.Set(p.detail, x, y, window);
                }
                else
                {
                    bool top = y == y0 + h - 1, bottom = y == y0 + 2;
                    int part = top ? (left ? 0 : right ? 1 : 2)
                        : bottom ? (left ? 37 : right ? 38 : 39)
                        : left ? 3 : right ? 40 : p.Chance(0.08) ? 43 : 6;
                    p.Set(p.solid, x, y, roof + part);
                }
            }
    }

    void Park(Plan p)
    {
        for (int i = LotStart; i <= LotEnd; i++)
        {
            p.Set(p.ground, 13, i, Dirt);
            p.Set(p.ground, i, 13, Dirt);
        }
        for (int n = p.Range(10, 16), tries = 0; n > 0 && tries < 60; tries++)
            if (p.RandomOpenCell(out var cell) && cell.x != 13 && cell.y != 13)
            {
                p.Set(p.solid, cell.x, cell.y, p.Pick(trees));
                n--;
            }
        for (int i = p.Range(1, 2); i > 0; i--)
            if (p.RandomOpenCell(out var cell)) p.AddLoot(cell, Roll(p, 'w', 'a', 0.7));
    }

    void Parking(Plan p)
    {
        for (int x = LotStart; x <= LotEnd; x++)
            for (int y = LotStart; y <= LotEnd; y++)
                p.Set(p.ground, x, y, Asphalt);
        for (int y = 7; y <= 19; y += 4)
            for (int x = 6; x <= 18; x += 4)
                if (p.Chance(0.5) && p.AreaOpen(x, y, 3, 2)) Car(p, x, y, p.Chance(0.5) ? carsLeft : carsRight, 3);
        for (int i = p.Range(1, 3); i > 0; i--)
            if (p.RandomOpenCell(out var cell)) p.AddLoot(cell, Roll(p, 'a', 'w', 0.7));
    }

    void Forest(Plan p)
    {
        for (int x = LotStart; x <= LotEnd; x++)
            for (int y = LotStart; y <= LotEnd; y++)
                if (Mathf.Abs(x - 13) + Mathf.Abs(y - 13) > 3 && p.Chance(0.4)) p.Set(p.solid, x, y, p.Pick(trees));
        for (int i = 0; i < 2; i++)
            if (p.RandomOpenCell(out var cell)) p.AddLoot(cell, Roll(p, 'w', 'a', 0.75));
    }

    void Plaza(Plan p)
    {
        for (int x = LotStart; x <= LotEnd; x++)
            for (int y = LotStart; y <= LotEnd; y++)
            {
                p.Set(p.ground, x, y, Sidewalk);
                if (x % 4 == 2 && y % 4 == 2 && (x != 14 || y != 14)) p.Set(p.solid, x, y, p.Pick(trees));
            }
        Scatter(p, props, p.Range(2, 4));
        for (int i = p.Range(1, 2); i > 0; i--)
            if (p.RandomOpenCell(out var cell)) p.AddLoot(cell, Roll(p, 'a', 'w', 0.7));
    }

    // Abandoned cars and the odd barrier on this block's roads, never right next to the start.
    // Each car stays in its lane and faces the way traffic drives on the right.
    void RoadClutter(Plan p)
    {
        for (int x = RoadWidth + 1; x <= Size - 4; x++)
        {
            bool eastbound = p.Chance(0.5); // bottom lane drives east, top lane west
            int y = eastbound ? 0 : 2;
            if (!p.Chance(0.06) || !p.AreaOpen(x, y, 3, 2)) continue;
            Car(p, x, y, eastbound ? carsRight : carsLeft, 3);
            x += 4;
        }
        for (int y = RoadWidth + 1; y <= Size - 3; y++)
        {
            bool northbound = p.Chance(0.5); // right lane drives north, left lane south
            int x = northbound ? 2 : 0;
            if (!p.Chance(0.06) || !p.AreaOpen(x, y, 2, 2)) continue;
            Car(p, x, y, northbound ? carsUp : carsDown, 2);
            y += 4;
        }
        if (p.Chance(0.3))
        {
            int x = p.Range(RoadWidth + 1, Size - 2), y = p.Range(0, RoadWidth - 1);
            if (p.AreaOpen(x, y, 1, 1)) p.Set(p.solid, x, y, 209);
        }
    }

    void Car(Plan p, int x, int y, int[] kinds, int width)
    {
        int top = p.Pick(kinds);
        for (int i = 0; i < width; i++)
        {
            p.Set(p.solid, x + i, y + 1, top + i);
            p.Set(p.solid, x + i, y, top + 37 + i);
        }
    }

    void Scatter(Plan p, int[] options, int count)
    {
        for (int i = 0; i < count; i++)
            if (p.RandomOpenCell(out var cell)) p.Set(p.solid, cell.x, cell.y, p.Pick(options));
    }
}
