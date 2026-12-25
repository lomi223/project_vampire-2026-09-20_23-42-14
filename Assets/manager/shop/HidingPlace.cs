using System.Collections.Generic;
using System.Linq;

// Hides the closest vampires from the inspector with one press of E, wherever they are in the shop.
public class HidingPlace : ShopObject
{
    private readonly List<ShopStaff> inside = new List<ShopStaff>();

    private HidingPlaceInfo Place => (HidingPlaceInfo)Info;
    private int FreeRoom => Place.room - inside.Count(s => s.IsHidden);

    private List<ShopStaff> WhoFits(ShopManager shop) => shop.Staff.Where(s => s.ShouldHide)
        .OrderBy(s => (s.transform.position - transform.position).sqrMagnitude).Take(FreeRoom).ToList();

    public override string GetPrompt(ShopManager shop)
    {
        List<ShopStaff> next = WhoFits(shop);
        if (next.Count == 0) return $"{Place.name} ({(FreeRoom > 0 ? "nobody has to hide now" : "full")})";
        return $"{(string.IsNullOrEmpty(Place.useText) ? "Hide the vampires" : Place.useText)}: {string.Join(", ", next.Select(s => s.Character.name))}";
    }

    public override void Interact(ShopManager shop)
    {
        List<ShopStaff> next = WhoFits(shop);
        if (next.Count == 0) return;
        inside.RemoveAll(s => !s.IsHidden);
        foreach (ShopStaff staff in next) staff.Interact(shop);
        inside.AddRange(next);
    }
}
