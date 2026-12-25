using System;
using System.Collections.Generic;
using System.Linq;

public enum ShopPhase
{
    Prepare,    // buy and stock, no time limit
    Open,       // customers come in
    Closing,    // nobody new comes in, customers inside finish
    Result      // show the report
}

public class ShopReport
{
    public int income;
    public int stockCost;               // goods bought today, sold or not
    public int upgradeCost;             // shop levels bought today
    public int rent;
    public int loansDue;                // not part of Cost, because borrowing was not income either
    public bool billsPaid;              // rent and loansDue
    public int itemsSold;
    public int customersPaid;
    public int tooExpensive;            // items a customer wanted but left because of the price
    public int soldOut;                 // items a customer wanted that were on no shelf
    public int customersLostWaiting;    // waited too long in line
    public int inspectorFine;
    public int needsMet;
    public int eventMoney;              // won or paid through the special event
    public int extraIncome;             // tips, and money from reactions and conversations. Can be below 0
    public int thievesCaught;
    public int itemsStolen;
    public int furnitureCost;           // furniture bought today, and using it

    public int Cost => stockCost + upgradeCost + furnitureCost + rent + inspectorFine;
    public int Net => income + extraIncome + eventMoney - Cost;
}

// What one customer plans to do
public class ShopVisit
{
    public CustomerInfo customer;
    public List<string> wants = new List<string>();     // item ids, empty = only looking around
    public Random random;                               // for this customer's other choices
}

// The rules of one shop day. Knows nothing about the scene, so it can be tested without Unity.
// ShopManager calls Tick every frame and shows what happens.
public class ShopDay
{
    public ShopPhase Phase { get; private set; } = ShopPhase.Prepare;
    public float TimeLeft { get; private set; }
    public int CustomersInside { get; private set; }
    public ShopReport Report { get; } = new ShopReport();
    public Inspection Inspection { get; private set; }              // null before opening
    public List<StaffNeed> Needs { get; private set; } = new List<StaffNeed>();

    public FurnitureDay Furniture { get; }                          // boosts, machines and the tip jar

    // For the UI, music, light and later the staff
    public event Action<ShopPhase> PhaseChanged;

    private const float ShortestDay = 30;       // an event can not make it shorter

    private readonly GameState state;
    private List<CustomerInfo> customers = new List<CustomerInfo>();
    private List<ShopEffect> effects = new List<ShopEffect>();     // from the staff
    private List<SpecialVisit> specialVisits = new List<SpecialVisit>();     // still to come today
    private readonly List<RateChange> rateChanges = new List<RateChange>();
    private float openSeconds;          // time since opening
    private int visitorNumber;
    private Random visitorRandom;
    private float arrival;              // grows with time, a customer comes when it reaches arrivalNeeded
    private float arrivalNeeded;

    // A customer who attracts others or scares them away
    private class RateChange
    {
        public ShopVisit visit;
        public float factor;
        public float until;             // compared with openSeconds, 0 = until the customer has left
    }

    private static ShopDefaults Shop => GameDefaults.Current.shop;
    private static CustomerDefaults Customer => GameDefaults.Current.customer;

    public ShopDay(GameState state)
    {
        this.state = state;
        Furniture = new FurnitureDay(state);
        TimeLeft = Shop.openPhaseSeconds.AtLevel(state.shopLevel);
    }

    // ---- phases ----

    public void Open(List<CustomerInfo> allCustomers, List<CharacterInfo> staff)
    {
        if (Phase != ShopPhase.Prepare) return;
        customers = allCustomers.Where(c => !c.isSpecial)
            .OrderBy(c => c.folderName, StringComparer.Ordinal).ToList();
        effects = staff.SelectMany(s => s.shopEffects).ToList();
        TimeLeft = System.Math.Max(ShortestDay, Shop.openPhaseSeconds.AtLevel(state.shopLevel) + GameEvents.Sum("open_time"));
        // the clock standing still is the same as more time on it
        TimeLeft += effects.Where(e => e.type == ShopEffect.StopTime).Sum(e => e.durationInSeconds);
        PrepareNextVisitor();
        Inspection = new Inspection(state, TimeLeft);
        Needs = StaffNeed.ForToday(state, staff, TimeLeft);
        specialVisits = SpecialVisit.ForToday(state, allCustomers, TimeLeft);
        SetPhase(ShopPhase.Open);
    }

    // The timer ran out, or the player closed the entrance
    public void StopEntry()
    {
        if (Phase != ShopPhase.Open) return;
        TimeLeft = 0;
        GameEvents.SetTime(1);
        Inspection.CancelIfNotAnnounced();
        SetPhase(ShopPhase.Closing);
        FinishIfEmpty();
    }

    public void Tick(float deltaTime)
    {
        if (Phase != ShopPhase.Result) Furniture.Tick(deltaTime);
        if (Phase == ShopPhase.Open || Phase == ShopPhase.Closing) Inspection.Tick(deltaTime);
        if (Phase != ShopPhase.Open) return;
        arrival += deltaTime * CustomersPerMinute() / 60f;
        TimeLeft -= deltaTime;
        openSeconds += deltaTime;
        GameEvents.SetTime(openSeconds / (openSeconds + Math.Max(0, TimeLeft)));
        if (TimeLeft <= 0) StopEntry();
    }

    private void FinishIfEmpty()
    {
        if (Phase != ShopPhase.Closing || CustomersInside > 0 || Inspection.IsActive) return;
        TakeTips();
        Report.rent = (int)Math.Round(Shop.rentPerDay.CountAtLevel(state.shopLevel) * GameEvents.Factor("rent"));
        Report.eventMoney = GameEvents.MoneyChange;
        Report.loansDue = state.LoansDueToday;
        PayBills();
        SetPhase(ShopPhase.Result);
    }

    // Happens by itself at the end of the day. If there was too little money, the player can borrow and try again.
    public bool PayBills()
    {
        if (Report.billsPaid || state.player.money < Bills) return false;
        state.player.money -= Bills;
        state.loans.RemoveAll(l => l.DueDay <= state.day);
        Report.billsPaid = true;
        return true;
    }

    private int Bills => Report.rent + Report.loansDue;

    // Even the bank can not help anymore: the "broke" ending
    public bool IsBroke => Phase == ShopPhase.Result && !Report.billsPaid && state.player.money + state.CreditLeft < Bills;

    private void SetPhase(ShopPhase phase)
    {
        Phase = phase;
        if (phase == ShopPhase.Result) Furniture.EndDay();
        PhaseChanged?.Invoke(phase);
    }

    // ---- customers ----

    // The shop level sets the rate, staff can raise it. Fewer come if the shelves have nothing they want.
    public float CustomersPerMinute()
    {
        int total = customers.Sum(c => c.SpawnWeight);
        if (total == 0) return 0;
        int interested = customers.Where(c => c.itemIds.Any(IsOnShelf)).Sum(c => c.SpawnWeight);
        float share = (float)interested / total;
        float factor = Customer.emptyShelfRate + (1 - Customer.emptyShelfRate) * share;
        foreach (ShopEffect e in effects.Where(e => e.type == ShopEffect.MoreCustomers))
        {
            if (e.durationInSeconds == 0 || openSeconds < e.durationInSeconds) factor *= e.value;
        }
        foreach (RateChange r in rateChanges.Where(r => r.until == 0 || openSeconds < r.until)) factor *= r.factor;
        float shopRate = Shop.customersPerMinute.AtLevel(state.shopLevel) + Furniture.MoreCustomersPerMinute;
        return shopRate * factor * Furniture.BoostOf(FurnitureEffect.MoreCustomers) * GameEvents.Factor("customers");
    }

    private bool IsOnShelf(string itemId)
    {
        return state.shelves.Any(s => s.itemId == itemId && s.count > 0);
    }

    // Returns the next customer if one is at the door and there is room, otherwise null.
    // Every visit returned here needs one CustomerLeft later.
    public ShopVisit TryLetIn()
    {
        if (Phase != ShopPhase.Open || CustomersInside >= Math.Max(1, (int)(Shop.customerLimit.CountAtLevel(state.shopLevel) * GameEvents.Factor("customer_limit")))) return null;

        SpecialVisit special = specialVisits.Find(s => openSeconds >= s.comeAt);
        if (special != null)
        {
            specialVisits.Remove(special);
            state.GetCharacter(special.customer).visits++;
            CustomersInside++;
            return PlanVisit(special.customer, special.random);
        }

        if (customers.Count == 0 || arrival < arrivalNeeded) return null;
        ShopVisit visit = PlanVisit(PickCustomer(visitorRandom), visitorRandom);
        CustomersInside++;
        PrepareNextVisitor();
        return visit;
    }

    private ShopVisit PlanVisit(CustomerInfo customer, Random random)
    {
        ShopVisit visit = new ShopVisit { customer = customer, random = random };
        // nobody asks for ice cream in a shop without the machine for it
        List<string> wishes = customer.itemIds.Where(state.CanOffer).ToList();
        if (wishes.Count == 0) return visit;
        int amount = customer.itemsWanted;
        if (amount == 0 && random.NextDouble() < Customer.buyChance) amount = random.Next(1, Math.Max(1, Customer.maxItems + GameEvents.Sum("max_items")) + 1);
        for (int i = 0; i < amount; i++)
        {
            string craving = customer.isSpecial ? null : GameEvents.GetCraving(random);
            visit.wants.Add(craving != null && state.CanOffer(craving) ? craving : wishes[random.Next(wishes.Count)]);
        }
        return visit;
    }

    public void CustomerLeft(ShopVisit visit)
    {
        rateChanges.RemoveAll(r => r.visit == visit && r.until == 0);
        CustomersInside--;
        FinishIfEmpty();
    }

    // Does what the customer's JSON says for this moment. Returns the reaction for its lines, null = nothing special.
    public CustomerReaction React(ShopVisit visit, string moment)
    {
        CustomerReaction reaction = visit.customer.reactions.Find(r => r.when == moment && r.IsTrue(state, visit.customer));
        if (reaction == null) return null;
        int moneyBefore = state.player.money;
        foreach (DialogueTerm effect in DialogueTerm.ParseEffects(reaction.effect, new List<string>())) effect.Apply(state, visit.customer);
        AddExtraIncome(moneyBefore);
        if (reaction.customerRate > 0)
        {
            rateChanges.Add(new RateChange
            {
                visit = visit,
                factor = reaction.customerRate,
                until = reaction.rateSeconds == 0 ? 0 : openSeconds + reaction.rateSeconds
            });
        }
        return reaction;
    }

    // For money that dialogue effects gave or took since then
    public void AddExtraIncome(int moneyBefore)
    {
        Report.extraIncome += state.player.money - moneyBefore;
    }

    private void PrepareNextVisitor()
    {
        visitorNumber++;
        visitorRandom = state.RandomFor(visitorNumber);
        arrival = 0;
        arrivalNeeded = 0.5f + (float)visitorRandom.NextDouble();   // 1 on average, so they do not come like a clock
    }

    private CustomerInfo PickCustomer(Random random)
    {
        int roll = random.Next(customers.Sum(c => c.SpawnWeight));
        foreach (CustomerInfo c in customers)
        {
            roll -= c.SpawnWeight;
            if (roll < 0) return c;
        }
        return customers[customers.Count - 1];
    }

    // ---- inspector ----

    // The inspector sees a vampire who is not hidden. Counts once per visit.
    public void SeeVampire(CharacterInfo vampire)
    {
        if (!Inspection.See(vampire)) return;
        state.timesVampiresSeen++;
        int limit = GameDefaults.Current.inspector.timesUntilCaught;
        if (limit > 0 && state.timesVampiresSeen >= limit)
        {
            IsCaught = true;
            SetPhase(ShopPhase.Result);
            return;
        }
        Report.inspectorFine = GameDefaults.Current.inspector.finePerVisit;
        state.player.money -= Report.inspectorFine;
    }

    // Every inspector who came in needs one InspectorLeft later
    public void InspectorLeft()
    {
        Inspection.Leave();
        FinishIfEmpty();
    }

    // The "caught with vampire staff" ending
    public bool IsCaught { get; private set; }

    // ---- staff ----

    // What this vampire asks for right now, null = nothing
    public StaffNeed NeedOf(CharacterInfo vampire)
    {
        if (Phase != ShopPhase.Open && Phase != ShopPhase.Closing) return null;
        return Needs.Find(n => n.vampire == vampire && !n.isMet && openSeconds >= n.askAt);
    }

    // Optional. Nothing happens if the player ignores a need.
    public bool MeetNeed(StaffNeed need)
    {
        if (need.isMet || !state.player.RemoveHeld(need.itemId)) return false;
        need.isMet = true;
        Report.needsMet++;
        state.GetCharacter(need.vampire).ChangeLikeability(GameDefaults.Current.staff.needLikeability);
        return true;
    }

    // ---- money ----

    public bool BuyStock(ItemInfo item, int amount = 1)
    {
        int price = state.player.PriceOfMany(item, amount);
        if (Phase == ShopPhase.Result || !state.player.Buy(item, amount)) return false;
        Report.stockCost += price;
        return true;
    }

    // Only before opening, because the level changes the open time and today's rent.
    public bool UpgradeShop()
    {
        int price = state.ShopUpgradePrice;
        if (Phase != ShopPhase.Prepare || !state.UpgradeShop()) return false;
        Report.upgradeCost += price;
        TimeLeft = Shop.openPhaseSeconds.AtLevel(state.shopLevel);
        // shelves hold more now, so goods that did not fit before go on them
        foreach (ShelfStock s in state.shelves.Where(s => s.count > 0))
            s.Fill(state.player, s.itemId, state.CapacityOf(s.shelfId));
        return true;
    }

    // price = what it cost when the customer took it from the shelf
    public void SellOne(int price)
    {
        state.player.money += price;
        Report.income += price;
        Report.itemsSold++;
        Furniture.AddTip(price);
    }

    // ---- furniture ----

    // Only before opening, because something new may stand where people walk
    public bool BuyFurniture(FurnitureInfo furniture)
    {
        int price = state.player.NextPrice(furniture);
        if (Phase != ShopPhase.Prepare || !ShopLayout.HasPlace(furniture.id, state.shopLevel) || !state.player.Buy(furniture)) return false;
        Report.furnitureCost += price;
        return true;
    }

    public bool UseBoost(BoostInfo boost)
    {
        if (Phase != ShopPhase.Open || !Furniture.SwitchOn(boost)) return false;
        Report.furnitureCost += boost.costPerUse;
        return true;
    }

    // Returns how much was in the jar
    public int TakeTips()
    {
        int tips = Furniture.TakeTips();
        state.player.money += tips;
        Report.extraIncome += tips;
        return tips;
    }

    // paid = what all their items cost
    public void PayTip(ShopVisit visit, int paid)
    {
        int tip = (int)Math.Round(paid * visit.customer.tip);
        state.player.money += tip;
        Report.extraIncome += tip;
    }
}
