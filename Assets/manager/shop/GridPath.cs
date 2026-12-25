using System;
using System.Collections.Generic;
using UnityEngine;

// Finds the shortest way over the floor cells, up/down/left/right only.
public static class GridPath
{
    private static readonly Vector2Int[] Steps =
    {
        Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down
    };

    // The cells to walk after start, ending at the closest cell where isGoal is true.
    // Empty = already there, null = no way.
    public static List<Vector2Int> Find(Vector2Int start, Func<Vector2Int, bool> isGoal, Func<Vector2Int, bool> isWalkable)
    {
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int> { { start, start } };
        Queue<Vector2Int> open = new Queue<Vector2Int>();
        open.Enqueue(start);
        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();
            if (isGoal(cell))
            {
                List<Vector2Int> path = new List<Vector2Int>();
                for (; cell != start; cell = cameFrom[cell]) path.Add(cell);
                path.Reverse();
                return path;
            }
            foreach (Vector2Int step in Steps)
            {
                Vector2Int next = cell + step;
                if (cameFrom.ContainsKey(next) || !isWalkable(next)) continue;
                cameFrom.Add(next, cell);
                open.Enqueue(next);
            }
        }
        return null;
    }
}
