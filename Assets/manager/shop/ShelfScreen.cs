using System.Linq;
using UnityEngine;

// The window of one shelf: what can be put on it, and what each kind of goods costs in the shop.
public class ShelfScreen : ShopScreen
{
    protected readonly Shelf shelf;

    public ShelfScreen(ShopManager shop, Shelf shelf) : base(shop)
    {
        this.shelf = shelf;
    }

    private ItemInfo OnShelf => shelf.Stock.count > 0 ? ItemDatabase.Get(shelf.Stock.itemId) : null;

    protected override string Title => OnShelf == null
        ? $"{(shelf.Info == null ? "Empty shelf" : shelf.Info.name + ", empty")}, room for {shelf.Capacity}"
        : $"{OnShelf.name} {shelf.Stock.count} / {shelf.Capacity}";

    protected override void Build()
    {
        if (OnShelf != null)
        {
            AddButton(new Rect(Left, 168, 170, 32), "Take everything off", () => shelf.Stock.Clear(Game.player));
        }
        AddLabel(new Rect(Left + 180, 168, Right - Left - 180, 32), "A price is the same on every shelf", 14, TextAnchor.MiddleRight);
        AddList(ItemDatabase.GetItems<GoodsInfo>().Where(shelf.Accepts).ToList(), AddGoods);
    }

    protected void AddGoods(GoodsInfo goods, float y)
    {
        int held = Game.player.HeldCount(goods.id);
        int price = Game.PriceOf(goods);
        AddPicture(new Rect(Left, y + 4, 50, 50), goods.Picture);
        AddLabel(new Rect(Left + 60, y + 2, 170, 26), goods.name, 17, TextAnchor.MiddleLeft, true);
        AddLabel(new Rect(Left + 60, y + 27, 170, 24), $"In storage: {held}", 14);

        AddButton(new Rect(Left + 236, y + 4, 32, 32), "-", () => Game.SetPrice(goods, price - 1), price > 1, false, true);
        AddLabel(new Rect(Left + 270, y + 4, 54, 32), price.ToString(), 19, TextAnchor.MiddleCenter, true);
        AddButton(new Rect(Left + 326, y + 4, 32, 32), "+", () => Game.SetPrice(goods, price + 1), price < Game.HighestPrice(goods), false, true);
        AddLabel(new Rect(Left + 226, y + 36, 142, 20), $"costs {goods.price}, normal {goods.sellPrice}", 12, TextAnchor.MiddleCenter);

        float chance = Game.ChanceToBuy(goods);
        AddLabel(new Rect(Left + 380, y + 8, 130, 22), $"{Mathf.RoundToInt(chance * 100)}% will buy", 14);
        AddMeter(new Rect(Left + 380, y + 34, 130, 8), chance, Color.Lerp(new Color(0.85f, 0.25f, 0.25f), new Color(0.35f, 0.8f, 0.45f), chance));

        bool isHere = OnShelf == goods;
        bool isFull = isHere && shelf.Stock.count >= shelf.Capacity;
        string text = isFull ? "Full" : held == 0 ? "None left" : isHere ? "Refill" : "Put here";
        AddButton(new Rect(Left + 526, y + 10, Right - Left - 526, 38), text,
            () => shelf.Stock.Fill(Game.player, goods.id, shelf.Capacity), held > 0 && !isFull, isHere && !isFull);
    }
}
