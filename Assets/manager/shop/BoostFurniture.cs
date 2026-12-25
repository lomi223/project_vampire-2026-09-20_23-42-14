using UnityEngine;

// A radio, a cat, flyers...: E switches the effects of a BoostInfo on. Only while customers can come in.
public class BoostFurniture : ShopObject
{
    private BoostInfo Boost => (BoostInfo)Info;

    public override string GetPrompt(ShopManager shop)
    {
        FurnitureDay day = shop.Day.Furniture;
        string use = string.IsNullOrEmpty(Boost.useText) ? "Use " + Boost.name : Boost.useText;
        if (shop.Day.Phase != ShopPhase.Open) return $"{Boost.name} (when the shop is open)";
        if (day.IsOn(Boost)) return Boost.seconds > 0 ? $"{Boost.name} (busy)" : string.IsNullOrEmpty(Boost.stopText) ? "Stop " + Boost.name : Boost.stopText;
        if (day.IsUsedUp(Boost)) return $"{Boost.name} (again tomorrow)";
        if (day.RestLeft(Boost) > 0) return $"{Boost.name} (again in {Mathf.CeilToInt(day.RestLeft(Boost))} s)";
        if (Boost.costPerUse == 0) return use;
        return GameState.Current.player.money >= Boost.costPerUse ? $"{use} (costs {Boost.costPerUse})" : $"{use} (needs {Boost.costPerUse})";
    }

    public override void Interact(ShopManager shop)
    {
        if (shop.Day.Furniture.IsOn(Boost))
        {
            if (Boost.seconds == 0) shop.Day.Furniture.SwitchOff(Boost);
        }
        else if (shop.Day.UseBoost(Boost) && !string.IsNullOrEmpty(Boost.animation)) GameAnimations.Play(Boost.animation, this);
    }

    public override float GetMeter(ShopManager shop) => shop.Day.Furniture.PartLeft(Boost);

    public override void ShowState(ShopManager shop)
    {
        if (string.IsNullOrEmpty(Boost.activePicture)) return;
        Sprite sprite = ShopLayout.GetPicture(shop.Day.Furniture.IsOn(Boost) ? "Shop/" + Boost.activePicture : Boost.PictureFile);
        if (sprite != null) GetComponent<SpriteRenderer>().sprite = sprite;
    }
}
