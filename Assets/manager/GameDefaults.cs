using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A value that grows with a level: defaultValue + coefficient * level
[System.Serializable]
public class LevelValue
{
    public float defaultValue;
    public float coefficient;           // added for each level, 0 = never changes

    public float AtLevel(int level)
    {
        return defaultValue + coefficient * level;
    }

    // For things that are counted (files, customers). Rounds down, so 0.5 per level = 1 more every 2 levels.
    public int CountAtLevel(int level)
    {
        return Mathf.FloorToInt(AtLevel(level) + 0.001f);   // 0.001 so 3.9999998 counts as 4
    }
}

[System.Serializable]
public class PlayerDefaults
{
    public int startMoney;
    public LevelValue speed = new LevelValue();                 // Unity units per second, level = speed serums taken
    public LevelValue charm = new LevelValue();                 // extra likeability at the first visit, level = charm serums taken
    public LevelValue bargain = new LevelValue();               // 0.1 = everything from the supplier costs 10% less, level = bargain serums taken
}

// Uses the shop level
[System.Serializable]
public class ShopDefaults
{
    public int startLevel;
    public int maxLevel;                // 0 = no limit
    public LevelValue upgradePrice = new LevelValue();          // price of the next level
    public LevelValue openPhaseSeconds = new LevelValue();
    public LevelValue customerLimit = new LevelValue();         // most customers inside at once
    public LevelValue customersPerMinute = new LevelValue();
    public LevelValue rentPerDay = new LevelValue();
    public LevelValue shelfCapacity = new LevelValue();         // most items on one shelf
    public List<string> orderSellers = new List<string> { "supplier" };    // whose items the shop computer sells, see ItemInfo.Sellers
}

// One point of the line between price and chance
[System.Serializable]
public class PricePoint
{
    public float price;                 // 1 = the normal price (sellPrice), 1.5 = 50% more
    public float chance;                // 0.9 = 90% of the customers who want it take it
}

// The player chooses the prices. This decides what customers think of them.
[System.Serializable]
public class PricingDefaults
{
    public float highestPrice = 3;      // 3 = the player can ask up to 3 times the normal price
    public List<PricePoint> chances = new List<PricePoint>();   // from cheap to expensive, straight lines in between

    public float ChanceAt(float price)
    {
        if (chances.Count == 0) return 1;
        if (price <= chances[0].price) return chances[0].chance;
        for (int i = 1; i < chances.Count; i++)
        {
            PricePoint a = chances[i - 1], b = chances[i];
            if (price <= b.price) return a.chance + (b.chance - a.chance) * (price - a.price) / (b.price - a.price);
        }
        return chances[chances.Count - 1].chance;
    }
}

// How normal customers behave in the shop
[System.Serializable]
public class CustomerDefaults
{
    public float speed;                 // Unity units per second
    public float buyChance;             // 0.8 = 80% come to buy, the others only look around
    public int maxItems;                // most items one customer wants
    public float lookSeconds;           // time spent at each shelf
    public float patienceSeconds;       // time waiting in line before leaving without paying
    public float emptyShelfRate;        // 0.5 = half as many customers when the shelves have nothing they want
    public List<string> tooExpensiveLines = new List<string>();    // said when the price is too high, {item} and {price} are filled in
    public List<string> soldOutLines = new List<string>();         // said when no shelf has what they want
}

// Customers with "isSpecial", see CustomerInfo
[System.Serializable]
public class SpecialCustomerDefaults
{
    public int mostPerDay = 2;          // 0 = none
    public float talkSeconds = 15;      // someone with a conversation waits this long for the player before leaving
    public float thiefSpeed = 0.8f;     // how fast a thief runs to the door, 1 = as fast as they walk
}

// Staff in the shop. The value of their shopEffect multiplies the speed and divides the seconds.
[System.Serializable]
public class StaffDefaults
{
    public float speed;                 // Unity units per second
    public float restockSeconds;        // time to refill one shelf
    public float scanSeconds;           // time to scan one item
    public float needChance;            // 0.6 = asks for something on 60% of the days, 0 = never
    public int needLikeability;         // added when the player gives them what they want
    public float likeabilitySpeedBonus; // 0.5 = 50% faster at likeability 100, 25% at 50, 0 = no effect
}

// Someone from the organization who visits the shop. The player has to hide the vampires.
[System.Serializable]
public class InspectorDefaults
{
    public string character;            // folderName of an npc
    public int firstDay;                // never comes before this day
    public float chancePerDay;          // 0.3 = comes on 30% of the days, 0 = never
    public float warningSeconds;        // time to hide everyone before the inspector comes in
    public float speed;                 // Unity units per second
    public float lookSeconds;           // time spent at each shelf and the counter
    public int sightCells;              // sees vampires this many cells away
    public int finePerVisit;            // for a visit where a vampire was seen
    public int timesUntilCaught;        // the game ends when vampires were seen on this many visits, 0 = never
}

[System.Serializable]
public class LoanDefaults
{
    public int maxTotal;
    public float dailyInterestRate;     // 0.03 = 3% of the borrowed amount each day
    public int daysToPay;               // 7 = borrowed on day 1, due at the end of day 8
}

[System.Serializable]
public class NightDefaults
{
    public List<string> startFileFields = new List<string>();  // what a file shows before any upgrade, see UpgradeInfo.FileFields
    public LevelValue filesPerNight = new LevelValue();         // level = upgrades bought
    public int salaryPerNight;
    public int bonusPerVampire;         // for each vampire turned in that night
    public int bonusIncrease;           // added to it for each level of the stat "bonus"
    public int finePerHuman;
    public int humansUntilFired;        // fired after turning in this many humans in total, 0 = never
    public int strongVampiresToEnd;     // the game ends the day after this many are turned in or signed, 0 = never
    public bool canRetryAfterDeath;     // true = the player may start the deadly conversation again
}

[System.Serializable]
public class SaveDefaults
{
    public const int MostSlots = 6;     // more do not fit on the page

    public int slots = 3;               // how many games the player can save, next to the autosave
    public bool endingDeletesAutosave = true;   // false = "Continue" goes back to the start of the last day or night after an ending
}

// How often a day or night is special. The events are in StreamingAssets/Events, see DayEvent.
[System.Serializable]
public class EventDefaults
{
    public float shopChance;            // 0.4 = an event on 40% of the shop days, 0 = only events with days or mustHappen
    public float nightChance;
    public int firstDay;                // no event by chance before this day
}

// Starting values of a game, read from StreamingAssets/Json/gameDefaults.json.
// No GameObject needed. Example:
//   int rent = GameDefaults.Current.shop.rentPerDay.CountAtLevel(shopLevel);
[System.Serializable]
public class GameDefaults
{
    public static GameDefaults Current { get; private set; } = new GameDefaults();

    public PlayerDefaults player = new PlayerDefaults();
    public ShopDefaults shop = new ShopDefaults();
    public CustomerDefaults customer = new CustomerDefaults();
    public SpecialCustomerDefaults specialCustomers = new SpecialCustomerDefaults();
    public PricingDefaults pricing = new PricingDefaults();
    public StaffDefaults staff = new StaffDefaults();
    public InspectorDefaults inspector = new InspectorDefaults();
    public LoanDefaults loan = new LoanDefaults();
    public NightDefaults night = new NightDefaults();
    public SaveDefaults save = new SaveDefaults();
    public EventDefaults events = new EventDefaults();

    // Unity calls this every time the game starts, before any Awake or Start.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        Current = new GameDefaults();
        string path = Path.Combine(Application.streamingAssetsPath, "Json", "gameDefaults.json");
        if (!File.Exists(path))
        {
            Debug.LogError("Could not find game defaults file at: " + path);
            return;
        }
        try
        {
            GameDefaults loaded = JsonUtility.FromJson<GameDefaults>(File.ReadAllText(path));
            if (loaded == null) throw new System.Exception("file is empty");
            Current = loaded;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            return;
        }

        List<string> errors = new List<string>();
        Current.Validate(errors);
        foreach (string error in errors)
        {
            Debug.LogError($"[Error] {error} in: {path}");
        }
    }

    // A missing or misspelled field is read as 0, so values that can not be 0 are checked here.
    private void Validate(List<string> errors)
    {
        CheckAboveZero(player.speed.defaultValue, "player.speed.defaultValue", errors);
        CheckAboveZero(shop.upgradePrice.defaultValue, "shop.upgradePrice.defaultValue", errors);
        CheckAboveZero(shop.openPhaseSeconds.defaultValue, "shop.openPhaseSeconds.defaultValue", errors);
        CheckAboveZero(shop.customerLimit.defaultValue, "shop.customerLimit.defaultValue", errors);
        CheckAboveZero(shop.customersPerMinute.defaultValue, "shop.customersPerMinute.defaultValue", errors);
        CheckAboveZero(shop.shelfCapacity.defaultValue, "shop.shelfCapacity.defaultValue", errors);
        CheckAboveZero(customer.speed, "customer.speed", errors);
        CheckAboveZero(customer.buyChance, "customer.buyChance", errors);
        CheckAboveZero(customer.maxItems, "customer.maxItems", errors);
        CheckAboveZero(customer.patienceSeconds, "customer.patienceSeconds", errors);
        if (specialCustomers.mostPerDay < 0) errors.Add("specialCustomers.mostPerDay can not be below 0");
        if (specialCustomers.talkSeconds < 0) errors.Add("specialCustomers.talkSeconds can not be below 0");
        CheckAboveZero(specialCustomers.thiefSpeed, "specialCustomers.thiefSpeed", errors);
        foreach (string seller in shop.orderSellers)
        {
            if (!ItemInfo.Sellers.Contains(seller)) errors.Add($"unknown seller '{seller}' in shop.orderSellers");
        }
        if (pricing.highestPrice < 1) errors.Add("pricing.highestPrice can not be below 1");
        if (pricing.chances.Count == 0) errors.Add("pricing.chances is empty, so every price sells");
        for (int i = 0; i < pricing.chances.Count; i++)
        {
            if (pricing.chances[i].chance < 0 || pricing.chances[i].chance > 1) errors.Add("chance in pricing.chances must be 0 to 1");
            if (i > 0 && pricing.chances[i].price <= pricing.chances[i - 1].price) errors.Add("pricing.chances must go from the lowest to the highest price");
        }
        CheckAboveZero(staff.speed, "staff.speed", errors);
        CheckAboveZero(staff.restockSeconds, "staff.restockSeconds", errors);
        CheckAboveZero(staff.scanSeconds, "staff.scanSeconds", errors);
        if (inspector.chancePerDay > 0)
        {
            if (string.IsNullOrEmpty(inspector.character)) errors.Add("inspector.character is missing");
            CheckAboveZero(inspector.warningSeconds, "inspector.warningSeconds", errors);
            CheckAboveZero(inspector.speed, "inspector.speed", errors);
            CheckAboveZero(inspector.sightCells, "inspector.sightCells", errors);
        }
        CheckAboveZero(loan.daysToPay, "loan.daysToPay", errors);
        CheckAboveZero(night.filesPerNight.defaultValue, "night.filesPerNight.defaultValue", errors);
        foreach (string field in night.startFileFields)
        {
            if (!UpgradeInfo.FileFields.Contains(field)) errors.Add($"unknown field '{field}' in night.startFileFields");
        }
        if (events.shopChance < 0 || events.shopChance > 1) errors.Add("events.shopChance must be 0 to 1");
        if (events.nightChance < 0 || events.nightChance > 1) errors.Add("events.nightChance must be 0 to 1");
        if (save.slots < 0 || save.slots > SaveDefaults.MostSlots) errors.Add($"save.slots must be from 0 to {SaveDefaults.MostSlots}");
    }

    private static void CheckAboveZero(float value, string fieldName, List<string> errors)
    {
        if (value <= 0) errors.Add($"{fieldName} is missing or not above 0");
    }
}
