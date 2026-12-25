using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Main class: something in the shop the player can interact with.
// A new kind inherits from this. Furniture the player can buy is described in FurnitureClass.cs.
public abstract class ShopObject : MonoBehaviour, IShopInteractable
{
    public Vector2Int size = Vector2Int.one;    // cells it covers, starting from the cell it stands on

    public List<Vector2Int> Cells { get; } = new List<Vector2Int>();
    public virtual bool BlocksWalking => true;
    public FurnitureInfo Info { get; set; }     // only for furniture from StreamingAssets/Items, else null

    // What the UI shows when the player is next to it
    public abstract string GetPrompt(ShopManager shop);
    public abstract void Interact(ShopManager shop);

    // Shown above it all the time: a short text (null = nothing) and a bar from 0 to 1 (0 = nothing)
    public virtual string GetSign(ShopManager shop) => null;
    public virtual float GetMeter(ShopManager shop) => 0;

    // Called every frame, for furniture that looks different while it is in use
    public virtual void ShowState(ShopManager shop) { }

    public void FindCells(ShopMap map)
    {
        Cells.Clear();
        Vector2Int first = map.CellAt(transform.position);
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++) Cells.Add(first + new Vector2Int(x, y));
        }
    }

    // Shares an edge with this object
    public bool IsBeside(Vector2Int cell)
    {
        return Cells.Any(c => Mathf.Abs(c.x - cell.x) + Mathf.Abs(c.y - cell.y) == 1);
    }

    // Close enough for the player, corners count too
    public virtual bool IsInReach(Vector2Int cell)
    {
        return Cells.Any(c => Mathf.Abs(c.x - cell.x) <= 1 && Mathf.Abs(c.y - cell.y) <= 1);
    }
}
