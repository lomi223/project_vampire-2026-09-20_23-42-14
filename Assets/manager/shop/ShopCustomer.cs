using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Walks one customer through the shop: shelves, counter, entrance.
// The player can talk to special customers, and stop a thief who runs to the door.
public class ShopCustomer : ShopWalker, IShopInteractable
{
    private ShopVisit visit;
    private readonly List<(string itemId, int price)> basket = new List<(string itemId, int price)>();
    private float patience;
    private float lineUntil;
    private int paid;                   // for the tip
    private bool hasTalked;
    private bool isRunningAway;         // with goods they did not pay

    public ShopVisit Visit => visit;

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
        Character = visit.customer;
        gameObject.name = "Customer " + visit.customer.name;
        GetComponent<SpriteRenderer>().sprite = sprite;
        GameAnimations.Play("customer_enters", this);
        StartCoroutine(Shopping());
    }

    void Update()
    {
        if (Line != null && Time.time > lineUntil) Line = null;
    }

    private void Say(List<string> lines, GoodsInfo goods)
    {
        if (lines.Count == 0) return;
        Line = lines[visit.random.Next(lines.Count)];
        if (goods != null) Line = Line.Replace("{item}", goods.name).Replace("{price}", GameState.Current.PriceOf(goods).ToString());
        lineUntil = Time.time + 3;
    }

    // Their own reaction from the JSON. False = they have none for this moment
    private bool React(string moment, GoodsInfo goods = null)
    {
        CustomerReaction reaction = shop.Day.React(visit, moment);
        if (reaction == null) return false;
        Say(reaction.lines, goods);
        return true;
    }

    // ---- player ----

    private bool CanTalk => visit.customer.isSpecial && !hasTalked && !isRunningAway && DialogueDatabase.Get(visit.customer.dialogueId) != null;

    // What the UI shows above their head, null = nothing
    public string GetRequest() => isRunningAway ? "Thief!" : CanTalk ? $"{visit.customer.name} (!)" : null;

    // Only while E does something, so customers are never in the way of the counter or a shelf
    public bool IsInReach(Vector2Int cell)
    {
        if (!isRunningAway && !CanTalk) return false;
        Vector2Int own = shop.Map.CellAt(transform.position);
        return Mathf.Abs(own.x - cell.x) <= 1 && Mathf.Abs(own.y - cell.y) <= 1;
    }

    public string GetPrompt(ShopManager shop) => isRunningAway ? "Stop the thief!" : CanTalk ? $"Talk to {visit.customer.name}" : "";

    public void Interact(ShopManager shop)
    {
        if (isRunningAway) Catch();
        else if (CanTalk) shop.StartTalk(this);
    }

    public void TalkIsOver()
    {
        hasTalked = true;
        if (visit.customer.leavesAfterTalk) GoHome();
    }

    private void Catch()
    {
        isRunningAway = false;
        shop.Day.Report.thievesCaught++;
        GameAnimations.Play("thief_caught", this);
        React(CustomerReaction.Caught);
        GoHome();
    }

    // Stops shopping. Unpaid goods stay here.
    private void GoHome()
    {
        StopAllCoroutines();
        shop.Counter.Leave(this);
        IsWaiting = false;
        LookingFor = null;
        PutBasketBack();
        StartCoroutine(WalkOut());
    }

    // Waits a moment so the player can come over
    private IEnumerator WaitToTalk()
    {
        // not in the way of the line
        if (shop.Shelves.Count > 0) yield return Walk(shop.Map.PathBeside(transform.position, shop.Shelves[visit.random.Next(shop.Shelves.Count)]));
        for (float left = GameDefaults.Current.specialCustomers.talkSeconds; left > 0 && CanTalk && ShopIsOpen; left -= Time.deltaTime) yield return null;
    }

    // ---- the visit ----

    private IEnumerator Shopping()
    {
        if (visit.customer.isSpecial) GameAnimations.Play("special_enters", this);
        React(CustomerReaction.Enter);
        if (visit.wants.Count == 0) yield return LookAround();
        foreach (string itemId in visit.wants)
        {
            if (!ShopIsOpen) break;
            LookingFor = ItemDatabase.Get(itemId);
            yield return Fetch(itemId);
        }
        LookingFor = null;
        if (basket.Count > 0 && visit.customer.steals) yield return RunAway();
        else
        {
            if (basket.Count > 0) yield return WaitInLine();
            if (CanTalk) yield return WaitToTalk();
            yield return WalkOut();
        }
    }

    private IEnumerator WalkOut()
    {
        string said = Line;
        React(CustomerReaction.Leave);
        if (said != null) Line = said;      // what they just said matters more, e.g. a caught thief
        yield return Walk(shop.Map.PathTo(transform.position, shop.Entrance.Cells[0]));
        Leave();
    }

    private IEnumerator RunAway()
    {
        isRunningAway = true;
        GameAnimations.Play("customer_steals", this);
        React(CustomerReaction.Steal);
        lineUntil = Time.time + 1;      // short, so "Thief!" shows before they reach the door
        yield return Walk(shop.Map.PathTo(transform.position, shop.Entrance.Cells[0]));
        shop.Day.Report.itemsStolen += basket.Count;
        basket.Clear();
        React(CustomerReaction.Escape);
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
        GameAnimations.PlayAndRemove("customer_leaves", this);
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
            if (!React(CustomerReaction.SoldOut, goods)) Say(Settings.soldOutLines, goods);
            GameAnimations.Play("sold_out", this, null, null, goods);
            shop.Day.Report.soldOut++;
            yield break;
        }
        Shelf shelf = withItem[visit.random.Next(withItem.Count)];
        yield return LookAt(shelf);
        // someone else may have taken the last one, or the player changed the goods
        if (shelf.Stock.itemId != itemId || shelf.Stock.count == 0) yield break;
        if (!visit.customer.steals && visit.random.NextDouble() >= GameState.Current.ChanceToBuy(goods, visit.customer.priceImpact)
            * shop.Day.Furniture.BoostOf(FurnitureEffect.BuyChance))
        {
            if (!React(CustomerReaction.TooExpensive, goods)) Say(Settings.tooExpensiveLines, goods);
            GameAnimations.Play("too_expensive", this, null, null, goods);
            shop.Day.Report.tooExpensive++;
        }
        else if (shelf.Stock.TakeOne())
        {
            basket.Add((itemId, GameState.Current.PriceOf(goods)));
            GameAnimations.Play("item_taken", shelf, this, null, goods);
        }
    }

    // ---- counter ----

    private IEnumerator WaitInLine()
    {
        Counter counter = shop.Counter;
        counter.Join(this);
        patience = Settings.patienceSeconds * visit.customer.patience * GameEvents.Factor("patience");
        while (basket.Count > 0 && patience > 0)
        {
            Vector2Int place = counter.PlaceOf(this, shop.Map);
            if (shop.Map.CellAt(transform.position) != place)
            {
                IsWaiting = false;
                yield return Walk(shop.Map.PathTo(transform.position, place));
            }
            IsWaiting = true;
            patience -= Time.deltaTime / shop.Day.Furniture.BoostOf(FurnitureEffect.Patience);
            yield return null;
        }
        IsWaiting = false;
        counter.Leave(this);
        if (basket.Count > 0)
        {
            shop.Day.Report.customersLostWaiting++;
            GameAnimations.Play("customer_angry", this);
            PutBasketBack();
            React(CustomerReaction.TiredOfWaiting);
        }
    }

    public ItemInfo NextItem => basket.Count == 0 ? null : ItemDatabase.Get(basket[0].itemId);

    // Called by the counter. Returns the price of the item.
    public int ScanOne()
    {
        int price = basket[0].price;
        basket.RemoveAt(0);
        paid += price;
        patience = Settings.patienceSeconds * visit.customer.patience * GameEvents.Factor("patience");      // being served, so nobody walks away halfway
        return price;
    }

    // Called by the counter after the last item
    public void HasPaid()
    {
        shop.Day.PayTip(visit, paid);
        React(CustomerReaction.Paid);
    }

    // Unpaid items go to the player's storage
    private void PutBasketBack()
    {
        foreach ((string itemId, int _) in basket) GameState.Current.player.AddHeld(itemId);
        basket.Clear();
    }

    // ---- walking ----

    private IEnumerator Walk(List<Vector2Int> path)
    {
        float speed = Settings.speed * visit.customer.speed * GameEvents.Factor("customer_speed");
        if (isRunningAway) speed *= GameDefaults.Current.specialCustomers.thiefSpeed;
        return Walk(path, speed);
    }
}
