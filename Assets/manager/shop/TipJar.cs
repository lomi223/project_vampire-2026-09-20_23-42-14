using UnityEngine;

// Fills up while customers pay, see FurnitureDay.AddTip. What is left at the end of the day is taken out by itself.
public class TipJar : ShopObject
{
    private bool hasTips;

    // Only when there is something to take, so an empty jar is never in the way of the counter
    public override bool IsInReach(Vector2Int cell) => hasTips && base.IsInReach(cell);

    public override string GetPrompt(ShopManager shop)
    {
        int tips = shop.Day.Furniture.Tips;
        return $"Take the tips ({tips}{(tips >= ((TipJarInfo)Info).room ? ", full" : "")})";
    }

    public override void Interact(ShopManager shop) => GameAnimations.Play("tips_taken", this, null, "+" + shop.Day.TakeTips());

    public override string GetSign(ShopManager shop) => shop.Day.Furniture.Tips > 0 ? "+" + shop.Day.Furniture.Tips : null;

    public override void ShowState(ShopManager shop) => hasTips = shop.Day.Furniture.Tips > 0;
}
