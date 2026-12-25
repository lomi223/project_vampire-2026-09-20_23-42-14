using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The window of the shop computer: orders with one tab for each item type, the shop upgrade and the bank.
public class ComputerScreen : ShopScreen
{
    private const string AllTab = "all";
    private const string ShopTab = "shop";
    private const string BankTab = "bank";
    private const int MostAtOnce = 999;

    private string tab = AllTab;
    private readonly Dictionary<string, int> amounts = new Dictionary<string, int>();   // chosen for each item id

    public ComputerScreen(ShopManager shop) : base(shop) { }

    protected override string Title => $"Night Owl Wholesale   Money {Game.player.money}";

    protected override void Build()
    {
        List<ItemInfo> items = GameDefaults.Current.shop.orderSellers.SelectMany(ItemDatabase.GetItemsFrom).ToList();
        AddTabs(items);
        if (tab == ShopTab) BuildShop();
        else if (tab == BankTab) BuildBank();
        else AddList(items.Where(i => tab == AllTab || TypeOf(i) == tab).ToList(), AddItem);
    }

    private static string TypeOf(ItemInfo item) => item.ItemType.Trim().ToLowerInvariant();

    // ---- tabs ----

    private void AddTabs(List<ItemInfo> items)
    {
        List<string> tabs = new List<string> { AllTab };
        tabs.AddRange(items.Select(TypeOf).Distinct());     // a new item type gets its tab by itself
        tabs.Add(ShopTab);
        tabs.Add(BankTab);
        float width = Mathf.Min(100, (Right - Left) / tabs.Count);
        for (int i = 0; i < tabs.Count; i++)
        {
            string t = tabs[i];
            AddButton(new Rect(Left + i * width, 168, width - 6, 32), char.ToUpperInvariant(t[0]) + t.Substring(1),
                () => { tab = t; ShowFirstPage(); }, true, tab == t);
        }
    }

    // ---- items ----

    private int AmountOf(ItemInfo item) => amounts.TryGetValue(item.id, out int amount) ? amount : 1;

    private void ChangeAmount(ItemInfo item, int change)
    {
        int amount = AmountOf(item);
        // from 1, +10 goes to 10 and not to 11
        if (amount == 1 && change > 1) amount = 0;
        amounts[item.id] = Mathf.Clamp(amount + change, 1, MostAtOnce);
    }

    // One of each, and only if the shop has a place for it
    private void AddFurnitureButton(FurnitureInfo furniture, float y)
    {
        int level = ShopLayout.FirstLevelFor(furniture.id);
        string problem = Game.Owns(furniture.id) ? "Yours"
            : level < 0 ? "No place for it"
            : !ShopLayout.HasPlace(furniture.id, Game.shopLevel) ? $"From level {level}"
            : shop.Day.Phase != ShopPhase.Prepare ? "Before opening"
            : null;
        AddButton(new Rect(Right - 150, y + 12, 150, 34), problem ?? $"Buy for {Game.player.NextPrice(furniture)}",
            () => shop.BuyFurniture(furniture), problem == null && Game.player.CanBuy(furniture));
    }

    private void AddItem(ItemInfo item, float y)
    {
        PlayerState player = Game.player;
        int amount = AmountOf(item);
        AddPicture(new Rect(Left, y + 4, 50, 50), item.Picture);
        float width = item is FurnitureInfo ? 420 : 240;
        AddLabel(new Rect(Left + 60, y, width, 24), $"{item.name}   {(item is FurnitureInfo ? "" : player.NextPrice(item) + " each")}", 17, TextAnchor.MiddleLeft, true);
        AddLabel(new Rect(Left + 60, y + 23, width, 37), item is FurnitureInfo ? item.description : $"You have {player.HeldCount(item.id)}. {item.description}", 12);

        if (item is FurnitureInfo furniture)
        {
            AddFurnitureButton(furniture, y);
            return;
        }

        float x = Left + 306;
        AddAmountButton(item, "-10", -10, ref x, y, 38);
        AddAmountButton(item, "-1", -1, ref x, y, 30);
        AddLabel(new Rect(x, y + 12, 38, 34), amount.ToString(), 17, TextAnchor.MiddleCenter);
        x += 40;
        AddAmountButton(item, "+1", 1, ref x, y, 30);
        AddAmountButton(item, "+10", 10, ref x, y, 38);
        AddButton(new Rect(x, y + 12, 42, 34), "Max", () => amounts[item.id] = Mathf.Max(1, player.MostAffordable(item, MostAtOnce)));
        x += 46;
        string text = player.IsSoldOut(item) ? "Sold out" : $"Buy for {player.PriceOfMany(item, amount)}";
        AddButton(new Rect(x, y + 12, Right - x, 34), text, () => Order(item, y), player.CanBuy(item, amount));
    }

    private void Order(ItemInfo item, float y)
    {
        int amount = AmountOf(item);
        if (shop.Day.BuyStock(item, amount)) GameAnimations.PlayOnScreen("goods_ordered", new Vector2(Right - 60, y + 29), amount.ToString(), item);
    }

    private void AddAmountButton(ItemInfo item, string text, int change, ref float x, float y, float width)
    {
        AddButton(new Rect(x, y + 12, width, 34), text, () => ChangeAmount(item, change), true, false, true);
        x += width + 2;
    }

    // ---- shop upgrade ----

    private void BuildShop()
    {
        int level = Game.shopLevel;
        ShopDefaults values = GameDefaults.Current.shop;
        bool isMax = Game.IsShopMaxLevel;
        AddLabel(new Rect(Left, 214, 600, 34), isMax ? $"Level {level}, the shop can not grow more" : $"Level {level}  >  Level {level + 1}", 21, TextAnchor.MiddleLeft, true);

        float y = 258;
        ShopLevelLayout now = ShopLayout.Get(level), next = ShopLayout.Get(level + 1);
        if (now != null)
        {
            AddValue("Floor", $"{now.width} x {now.height}", $"{next.width} x {next.height}", isMax, ref y);
            AddValue("Shelves", CountShelves(now), CountShelves(next), isMax, ref y);
        }
        AddValue("Items on one shelf", values.shelfCapacity, level, isMax, ref y);
        AddValue("Customers per minute", values.customersPerMinute, level, isMax, ref y);
        AddValue("Customers inside at once", values.customerLimit, level, isMax, ref y);
        AddValue("Rent per day", values.rentPerDay, level, isMax, ref y);
        if (isMax) return;

        bool canUpgrade = shop.Day.Phase == ShopPhase.Prepare;
        AddButton(new Rect(Left, y + 16, 260, 42), $"Upgrade for {Game.ShopUpgradePrice}", shop.UpgradeShop,
            canUpgrade && Game.player.money >= Game.ShopUpgradePrice);
        if (!canUpgrade) AddLabel(new Rect(Left + 275, y + 16, 360, 42), "Only before the shop opens");
    }

    private static string CountShelves(ShopLevelLayout layout) => layout.furniture.Count(f => f.type == "shelf").ToString();

    private void AddValue(string name, LevelValue value, int level, bool isMax, ref float y)
    {
        AddValue(name, value.CountAtLevel(level).ToString(), value.CountAtLevel(level + 1).ToString(), isMax, ref y);
    }

    private void AddValue(string name, string now, string next, bool isMax, ref float y)
    {
        AddLabel(new Rect(Left, y, 260, 30), name, 17);
        AddLabel(new Rect(Left + 270, y, 300, 30), isMax || now == next ? now : $"{now}  >  {next}", 17);
        y += 34;
    }

    // ---- bank ----

    private void BuildBank()
    {
        LoanDefaults rules = GameDefaults.Current.loan;
        AddLabel(new Rect(Left, 210, Right - Left, 48),
            $"The bank lends {Game.CreditLeft} more. Interest is {rules.dailyInterestRate * 100:0.#}% a day, and you have {rules.daysToPay} days to pay it back.", 16);
        int[] amountsToBorrow = { 100, 1000, 10000 };
        for (int i = 0; i < amountsToBorrow.Length; i++)
        {
            int amount = amountsToBorrow[i];
            AddButton(new Rect(Left + i * 160, 264, 150, 38), "Borrow " + amount, () => Game.Borrow(amount), Game.CreditLeft >= amount);
        }
        float y = 320;
        const int most = 6;
        foreach (Loan loan in Game.loans.OrderBy(l => l.DueDay).Take(most))
        {
            int owed = loan.OwedOn(Game.day);
            AddLabel(new Rect(Left, y, 400, 36), $"Borrowed {loan.amount} on day {loan.dayTaken}, due on day {loan.DueDay}", 16);
            AddButton(new Rect(Right - 200, y, 200, 36), $"Pay back {owed}", () => Game.Repay(loan), Game.player.money >= owed);
            y += 42;
        }
        if (Game.loans.Count > most) AddLabel(new Rect(Left, y, 400, 30), $"and {Game.loans.Count - most} more");
    }
}
