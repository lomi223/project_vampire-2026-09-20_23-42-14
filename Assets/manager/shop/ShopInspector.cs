using System.Collections;
using UnityEngine;

// Walks past every shelf and the counter, and looks for vampires who are not hidden.
public class ShopInspector : ShopWalker
{
    private static InspectorDefaults Settings => GameDefaults.Current.inspector;

    public void Begin(ShopManager shop, CharacterInfo character)
    {
        this.shop = shop;
        Character = character;
        GameAnimations.Play("inspector_enters", this);
        StartCoroutine(Visit());
    }

    void Update()
    {
        if (shop.Day.Inspection.Seen != null) return;
        Vector2Int cell = shop.Map.CellAt(transform.position);
        foreach (ShopStaff staff in shop.Staff)
        {
            if (staff.IsHidden) continue;
            Vector2Int other = shop.Map.CellAt(staff.transform.position);
            if (Mathf.Abs(other.x - cell.x) > Settings.sightCells || Mathf.Abs(other.y - cell.y) > Settings.sightCells) continue;
            shop.Day.SeeVampire(staff.Character);
            GameAnimations.Play("vampire_seen", this);
            return;
        }
    }

    private IEnumerator Visit()
    {
        foreach (Shelf shelf in shop.Shelves) yield return LookAt(shelf);
        yield return LookAt(shop.Counter);
        yield return Walk(shop.Map.PathTo(transform.position, shop.Entrance.Cells[0]), Settings.speed);
        GameAnimations.PlayAndRemove("inspector_leaves", this);
        shop.Day.InspectorLeft();
        Destroy(gameObject);
    }

    // Seen enough after finding a vampire: skips the rest and goes to the door
    private IEnumerator LookAt(ShopObject target)
    {
        if (shop.Day.Inspection.Seen != null) yield break;
        yield return Walk(shop.Map.PathBeside(transform.position, target), Settings.speed);
        yield return new WaitForSeconds(Settings.lookSeconds);
    }
}
