// Holds one kind of goods. Also a freezer, which has an Info and only takes goods that are stored in it.
public class Shelf : ShopObject
{
    public string shelfId;              // must be different for every shelf, the stock is saved under this name

    public ShelfStock Stock => GameState.Current.GetShelf(shelfId);
    public int Capacity => GameState.Current.CapacityOf(shelfId);

    // Goods with "storedIn" only go into that furniture, all others only on ordinary shelves
    public bool Accepts(GoodsInfo goods) => (goods.storedIn ?? "") == (Info == null ? "" : Info.id);

    public override string GetPrompt(ShopManager shop)
    {
        ItemInfo item = Stock.count > 0 ? ItemDatabase.Get(Stock.itemId) : null;
        return item == null ? Info == null ? "Fill this shelf" : "Fill the " + Info.name : $"Refill {item.name} ({Stock.count}/{Capacity})";
    }

    // Refills what it already holds and lets the UI offer other goods
    public override void Interact(ShopManager shop)
    {
        if (!string.IsNullOrEmpty(Stock.itemId)) Stock.Fill(GameState.Current.player, Stock.itemId, Capacity);
        shop.ShowScreen(this, new ShelfScreen(shop, this));
    }
}
