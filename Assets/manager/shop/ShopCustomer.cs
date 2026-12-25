using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Walks one customer through the shop: shelves, counter, entrance.
public class ShopCustomer : ShopWalker
{
    private ShopVisit visit;
    private readonly List<(string itemId, int price)> basket = new List<(string itemId, int price)>();
    private float patience;
    private float lineUntil;

    // For the bubble above their head
    public ItemInfo LookingFor { get; private set; }        // null = nothing
    public string Line { get; private set; }                // what they say, null = nothing

    public bool IsWaiting { get; private set; }     // stands at their place in line
    public int ItemsLeft => basket.Count;

    private static CustomerDefaults Settings => GameDefaults.Current.customer;
    private bool ShopIsOpen => shop.Day.Phase == ShopPhase.Open;

    public void Begin(ShopManager shop, ShopVisit visit, Sprite sprite)
    {
        this.shop = shop;
        this.visit = visit;
        gameObject.name = "Customer " + visit.customer.name;
        GetComponent<SpriteRenderer>().sprite = sprite;
        StartCoroutine(Visit());
    }

    void Update()
    {
        if (Line != null && Time.time > lineUntil) Line = null;
    }

    private void Say(List<string> lines, GoodsInfo goods)
    {
        if (lines.Count == 0) return;
        Line = lines[visit.random.Next(lines.Count)].Replace("{item}", goods.name)
            .Replace("{price}", GameState.Current.PriceOf(goods).ToString());
        lineUntil = Time.time + 3;
    }

    private IEnumerator Visit()
    {
        if (visit.wants.Count == 0) yield return LookAround();
        foreach (string itemId in visit.wants)
        {
            if (!ShopIsOpen) break;
            LookingFor = ItemDatabase.Get(itemId);
            yield return Fetch(itemId);
        }
        LookingFor = null;
        if (basket.Count > 0) yield return WaitInLine();
        yield return Walk(shop.Map.PathTo(transform.position, shop.Entrance.Cells[0]));
        Leave();
    }

    // Leaves right now, without paying. Used when the player closes the shop for good.
    public void SendOut()
    {
        StopAllCoroutines();
        shop.Counter.Leave(this);
        PutBasketBack();
        Leave();
    }

    private void Leave()
    {
        shop.RemoveCustomer(this);
        Destroy(gameObject);
    }

    // ---- shelves ----

    private IEnumerator LookAround()
    {
        if (shop.Shelves.Count == 0) yield break;
        int stops = visit.random.Next(1, 4);
        for (int i = 0; i < stops && ShopIsOpen; i++)
        {
            yield return LookAt(shop.Shelves[visit.random.Next(shop.Shelves.Count)]);
        }
    }

    private IEnumerator LookAt(Shelf shelf)
    {
        yield return Walk(shop.Map.PathBeside(transform.position, shelf));
        yield return new WaitForSeconds(Settings.lookSeconds);
    }

    private IEnumerator Fetch(string itemId)
    {
        if (!(ItemDatabase.Get(itemId) is GoodsInfo goods)) yield break;    // ShopManager.OpenShop has reported it
        List<Shelf> withItem = shop.Shelves.FindAll(s => s.Stock.itemId == itemId && s.Stock.count > 0);
        if (withItem.Count == 0)
        {
            // sold out: look around once, then go on with the list
            if (shop.Shelves.Count > 0) yield return LookAt(shop.Shelves[visit.random.Next(shop.Shelves.Count)]);
            Say(Settings.soldOutLines, goods);
            shop.Day.Report.soldOut++;
            yield break;
        }
        Shelf shelf = withItem[visit.random.Next(withItem.Count)];
        yield return LookAt(shelf);
        // someone else may have taken the last one, or the player changed the goods
        if (shelf.Stock.itemId != itemId || shelf.Stock.count == 0) yield break;
        if (visit.random.NextDouble() >= GameState.Current.ChanceToBuy(goods))
        {
            Say(Settings.tooExpensiveLines, goods);
            shop.Day.Report.tooExpensive++;
        }
        else if (shelf.Stock.TakeOne()) basket.Add((itemId, GameState.Current.PriceOf(goods)));
    }

    // ---- counter ----

    private IEnumerator WaitInLine()
    {
        Counter counter = shop.Counter;
        counter.Join(this);
        patience = Settings.patienceSeconds;
        while (basket.Count > 0 && patience > 0)
        {
            Vector2Int place = counter.PlaceOf(this, shop.Map);
            if (shop.Map.CellAt(transform.position) != place)
            {
                IsWaiting = false;
                yield return Walk(shop.Map.PathTo(transform.position, place));
            }
            IsWaiting = true;
            patience -= Time.deltaTime;
            yield return null;
        }
        IsWaiting = false;
        counter.Leave(this);
        if (basket.Count > 0)
        {
            shop.Day.Report.customersLostWaiting++;
            PutBasketBack();
        }
    }

    // Called by the counter. Returns the price of the item.
    public int ScanOne()
    {
        int price = basket[0].price;
        basket.RemoveAt(0);
        patience = Settings.patienceSeconds;    // being served, so nobody walks away halfway
        return price;
    }

    // Unpaid items go to the player's storage
    private void PutBasketBack()
    {
        foreach ((string itemId, int _) in basket) GameState.Current.player.AddHeld(itemId);
        basket.Clear();
    }

    // ---- walking ----

    private IEnumerator Walk(List<Vector2Int> path) => Walk(path, Settings.speed);
}
