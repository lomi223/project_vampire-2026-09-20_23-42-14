using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Knows where people can walk: every cell with a floor tile and no furniture on it.
// Put it on the parent of all shelves, the counter and the entrance.
public class ShopMap : MonoBehaviour
{
    public Tilemap floor;

    public ShopObject[] Objects { get; private set; } = new ShopObject[0];
    private readonly HashSet<Vector2Int> blocked = new HashSet<Vector2Int>();

    // Call again after furniture is added or moved
    public void Refresh()
    {
        Objects = GetComponentsInChildren<ShopObject>();
        blocked.Clear();
        foreach (ShopObject o in Objects)
        {
            o.FindCells(this);
            if (o.BlocksWalking) blocked.UnionWith(o.Cells);
        }
    }

    // Adds floor until it is this large. Floor that is already there stays as it is.
    public void GrowFloor(int width, int height, bool animate)
    {
        TileBase tile = floor.GetTile(Vector3Int.zero);
        if (tile == null)
        {
            Debug.LogError("[Error] The floor needs a tile at (0, 0), new floor is a copy of it");
            return;
        }
        List<Vector3Int> added = new List<Vector3Int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                if (floor.HasTile(cell)) continue;
                floor.SetTile(cell, tile);
                added.Add(cell);
            }
        }
        if (animate && added.Count > 0) StartCoroutine(RaiseTiles(added));
    }

    // New floor rises one tile after the other. Only for the eyes, people can already walk on it.
    private IEnumerator RaiseTiles(List<Vector3Int> cells)
    {
        const float delay = 0.04f, duration = 0.35f;
        for (float time = 0; time < duration + delay * cells.Count; time += Time.deltaTime)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                float part = Mathf.Clamp01((time - delay * i) / duration);
                float missing = (1 - part) * (1 - part);
                floor.SetTransformMatrix(cells[i], Matrix4x4.TRS(Vector3.down * missing, Quaternion.identity, Vector3.one * (1 - missing)));
            }
            yield return null;
        }
        foreach (Vector3Int cell in cells) floor.SetTransformMatrix(cell, Matrix4x4.identity);
    }

    public Vector2Int CellAt(Vector3 position)
    {
        return (Vector2Int)floor.WorldToCell(position);
    }

    public Vector3 CenterOf(Vector2Int cell)
    {
        return floor.GetCellCenterWorld((Vector3Int)cell);
    }

    public bool IsWalkable(Vector2Int cell)
    {
        return floor.HasTile((Vector3Int)cell) && !blocked.Contains(cell);
    }

    public List<Vector2Int> PathTo(Vector3 from, Vector2Int cell)
    {
        return GridPath.Find(CellAt(from), c => c == cell, IsWalkable);
    }

    // To the closest free cell next to a shelf
    public List<Vector2Int> PathBeside(Vector3 from, ShopObject target)
    {
        return GridPath.Find(CellAt(from), target.IsBeside, IsWalkable);
    }
}
