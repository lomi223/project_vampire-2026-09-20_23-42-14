using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A signed vampire who works in the shop: refills shelves, scans items, or both. Customers go first.
// The jobs come from "restock" and "cashier" in shopEffects, their value is how fast the vampire works.
// The player can hide them from the inspector, and give them what they ask for.
public class ShopStaff : ShopWalker, IShopInteractable
{
    public bool IsHidden { get; private set; }
    public string Doing { get; private set; }   // for the UI
    public float Bonus => Mood;                 // 1.3 = everything that changes their speed makes them 30% faster now

    private const string Waiting = "Waiting";

    private float cashierSpeed;         // 0 = does not do this job
    private float restockSpeed;

    private static StaffDefaults Settings => GameDefaults.Current.staff;

    // Works faster the more they like the player. Counts right away when a need is met.
    private float Mood => (1 + Settings.likeabilitySpeedBonus * GameState.Current.GetCharacter(Character).likeability / 100f)
        * GameEvents.Factor("staff_speed") * shop.Day.Furniture.BoostOf(FurnitureEffect.StaffSpeed);

    public void Begin(ShopManager shop, CharacterInfo character)
    {
        this.shop = shop;
        Character = character;
        Doing = Waiting;
        cashierSpeed = SpeedOf(character, ShopEffect.Cashier);
        restockSpeed = SpeedOf(character, ShopEffect.Restock);
        StartCoroutine(Work());
    }

    void Update()
    {
        if (IsHidden && !shop.Day.Inspection.IsActive) SetHidden(false);
    }

    // ---- player ----

    public bool ShouldHide => !IsHidden && !shop.Day.IsCaught && shop.Day.Inspection != null
        && shop.Day.Inspection.IsActive && shop.Day.Inspection.Seen == null;

    // What this vampire needs from the player now, null = nothing. The UI shows it above their head.
    public string GetRequest()
    {
        if (IsHidden) return null;
        if (ShouldHide) return "Hide " + Character.name;
        StaffNeed need = shop.Day.NeedOf(Character);
        if (need == null) return null;
        return $"Give {Character.name}: {ItemDatabase.Get(need.itemId).name} (you have {GameState.Current.player.HeldCount(need.itemId)})";
    }

    private bool CanGive()
    {
        StaffNeed need = IsHidden ? null : shop.Day.NeedOf(Character);
        return need != null && GameState.Current.player.HeldCount(need.itemId) > 0;
    }

    // Only when the player can do something for them, so staff is never in the way of the counter or a shelf
    public bool IsInReach(Vector2Int cell)
    {
        if (!ShouldHide && !CanGive()) return false;
        Vector2Int own = shop.Map.CellAt(transform.position);
        return Mathf.Abs(own.x - cell.x) <= 1 && Mathf.Abs(own.y - cell.y) <= 1;
    }

    public string GetPrompt(ShopManager shop) => GetRequest() ?? "";

    public void Interact(ShopManager shop)
    {
        if (ShouldHide) SetHidden(true);
        else if (CanGive())
        {
            StaffNeed need = shop.Day.NeedOf(Character);
            if (shop.Day.MeetNeed(need)) GameAnimations.Play("need_met", this, null, null, ItemDatabase.Get(need.itemId));
        }
    }

    // A hidden vampire does not work. They come back by themselves when the inspector is gone.
    private void SetHidden(bool hidden)
    {
        Doing = hidden ? "Hiding" : Waiting;
        if (hidden) GameAnimations.PlayAndRemove("staff_hides", this);
        else GameAnimations.Play("staff_returns", this);
        IsHidden = hidden;
        GetComponent<SpriteRenderer>().enabled = !hidden;
        StopAllCoroutines();
        if (!hidden) StartCoroutine(Work());
    }

    // ---- work ----

    private static float SpeedOf(CharacterInfo character, string job)
    {
        return character.shopEffects.Where(e => e.type == job).Select(e => e.value).DefaultIfEmpty(0).Max();
    }

    // The player can stop a job in the staff window. What they are doing right now is finished first.
    private bool Does(string job, float speed) => speed > 0 && GameState.Current.GetCharacter(Character).DoesJob(job);

    private IEnumerator Work()
    {
        while (shop.Day.Phase != ShopPhase.Result)
        {
            Shelf shelf;
            Doing = Waiting;
            if (Does(ShopEffect.Cashier, cashierSpeed) && shop.Counter.HasLine) yield return Serve();
            else if (Does(ShopEffect.Restock, restockSpeed) && (shelf = FindShelf()) != null) yield return Restock(shelf);
            else if (Does(ShopEffect.Cashier, cashierSpeed)) yield return GoToCounter();
            yield return null;
        }
    }

    // ---- counter ----

    private IEnumerator Serve()
    {
        Doing = "Serving a customer";
        yield return GoToCounter();
        yield return new WaitForSeconds(Settings.scanSeconds / (cashierSpeed * Mood));
        shop.Counter.Interact(shop);        // does nothing if the player was faster
    }

    // Next to the counter, but not where the first customer stands
    private IEnumerator GoToCounter()
    {
        Counter counter = shop.Counter;
        List<Vector2Int> path = GridPath.Find(shop.Map.CellAt(transform.position),
            c => counter.IsBeside(c) && c != counter.FirstPlace, shop.Map.IsWalkable);
        if (path != null) yield return Walk(path, Settings.speed * cashierSpeed * Mood);
    }

    // ---- shelves ----

    // The emptiest shelf that can be refilled. The player decides which goods a shelf holds.
    private Shelf FindShelf()
    {
        PlayerState player = GameState.Current.player;
        return shop.Shelves
            .Where(s => !string.IsNullOrEmpty(s.Stock.itemId) && s.Stock.count < s.Capacity && player.HeldCount(s.Stock.itemId) > 0)
            .OrderBy(s => s.Stock.count)
            .FirstOrDefault(s => shop.Map.PathBeside(transform.position, s) != null);
    }

    private IEnumerator Restock(Shelf shelf)
    {
        Doing = $"Refilling {ItemDatabase.Get(shelf.Stock.itemId)?.name}";
        yield return Walk(shop.Map.PathBeside(transform.position, shelf), Settings.speed * restockSpeed * Mood);
        yield return new WaitForSeconds(Settings.restockSeconds / (restockSpeed * Mood));
        // the player may have emptied the shelf, or the day may be over
        if (shop.Day.Phase == ShopPhase.Result || string.IsNullOrEmpty(shelf.Stock.itemId)) yield break;
        GameAnimations.Play("staff_restocks", this, shelf, null, ItemDatabase.Get(shelf.Stock.itemId));
        shelf.Stock.Fill(GameState.Current.player, shelf.Stock.itemId, shelf.Capacity);
    }
}
