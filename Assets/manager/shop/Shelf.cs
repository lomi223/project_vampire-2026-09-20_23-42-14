public class Shelf : ShopObject
{
    public string shelfId;              // must be different for every shelf, the stock is saved under this name

    public ShelfStock Stock => GameState.Current.GetShelf(shelfId);
    public static int Capacity => GameDefaults.Current.shop.shelfCapacity.CountAtLevel(GameState.Current.shopLevel);

    public override string GetPrompt(ShopManager shop)
    {
        ItemInfo item = Stock.count > 0 ? ItemDatabase.Get(Stock.itemId) : null;
        return item == null ? "Fill this shelf" : $"Refill {item.name} ({Stock.count}/{Capacity})";
    }

    // Refills what it already holds and lets the UI offer other goods
    public override void Interact(ShopManager shop)
    {
        if (!string.IsNullOrEmpty(Stock.itemId)) Stock.Fill(GameState.Current.player, Stock.itemId, Capacity);
        shop.ShowScreen(this, new ShelfScreen(shop, this));
    }
}
