using System.Collections.Generic;
using UnityEngine;

// Walking routes over the town's tile grid, so zombies go around houses, cars and trees instead of pushing into them.
// A breadth-first search spreads out from the target cells over the cells around the player, counting steps, and a
// zombie walks to whichever neighbouring cell is the fewest steps from a target. Anything the player built counts as
// open ground: zombies walk up to it and chew through. One field is shared by every zombie and rebuilt every so often.
public class FlowField
{
    public const int Radius = 40; // cells each way from the centre that the routes cover
    const int Side = Radius * 2 + 1, Unreached = int.MaxValue;
    static readonly Vector2Int[] Sides = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

    readonly int[] steps = new int[Side * Side];
    readonly Queue<Vector2Int> open = new();
    Vector2Int corner; // world cell of steps[0]
    float builtAt = float.MinValue;

    public bool Stale(float seconds) => Time.time - builtAt > seconds || Time.time < builtAt; // also stale after a restart

    public void Build(Vector2Int centre, IEnumerable<Vector2Int> targets, System.Func<Vector2Int, bool> blocked)
    {
        builtAt = Time.time;
        corner = centre - new Vector2Int(Radius, Radius);
        System.Array.Fill(steps, Unreached);
        open.Clear();
        foreach (var target in targets)
            if (Index(target, out int i))
            {
                steps[i] = 0;
                open.Enqueue(target);
            }
        while (open.Count > 0)
        {
            var cell = open.Dequeue();
            Index(cell, out int from);
            foreach (var side in Sides)
            {
                var next = cell + side;
                if (!Index(next, out int i) || steps[i] != Unreached || blocked(next)) continue;
                steps[i] = steps[from] + 1;
                open.Enqueue(next);
            }
        }
    }

    // The middle of the next cell on the way from here. False when there's no known route, or the target is the next
    // cell or this one: then the zombie goes straight at it.
    public bool Way(Vector2 from, out Vector2 next)
    {
        next = default;
        var here = Builder.Cell(from);
        int best = Steps(here);
        if (best == 0) return false;
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var cell = here + new Vector2Int(dx, dy);
                int s = Steps(cell);
                // Diagonal only past two open sides, so zombies don't snag on corners
                if (s >= best || (dx != 0 && dy != 0 && (Steps(here + new Vector2Int(dx, 0)) == Unreached || Steps(here + new Vector2Int(0, dy)) == Unreached)))
                    continue;
                best = s;
                next = cell;
            }
        return best > 0 && best != Unreached;
    }

    int Steps(Vector2Int cell) => Index(cell, out int i) ? steps[i] : Unreached;

    bool Index(Vector2Int cell, out int i)
    {
        int x = cell.x - corner.x, y = cell.y - corner.y;
        i = x + y * Side;
        return x >= 0 && y >= 0 && x < Side && y < Side;
    }
}
