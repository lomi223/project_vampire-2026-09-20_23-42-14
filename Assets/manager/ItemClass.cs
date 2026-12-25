using System.Collections.Generic;
using UnityEngine;

// Main class: data shared by everything the player can buy.
// ItemType in the JSON decides which class below is created (see ItemDatabase.Parse).
[System.Serializable]
public class ItemInfo
{
    public static readonly List<string> Sellers = new List<string>
    {
        "supplier", "organization", "black_market",
        "machine"       // nobody sells it, a machine makes it, see MachineInfo
    };

    public string id;                   // used by CustomerInfo.itemIds and by "item:" in dialogue
    public string name;
    public string description;
    public string ItemType;             // "goods", "ingredient", "tool", "serum", "upgrade" or "furniture"
    public string seller;               // one of Sellers
    public int price;
    public int priceIncrease;           // added to the price for each one the player already has or used
    public int maxCount;                // 0 = no limit
    public string picture;              // file in StreamingAssets/Items/Pictures, left out = <id>.png

    // count = how many the player already has or used
    public int PriceAt(int count)
    {
        return price + priceIncrease * count;
    }

    public int PriceOfMany(int count, int amount)
    {
        return amount * PriceAt(count) + priceIncrease * (amount * (amount - 1) / 2);
    }

    // null if the file is missing
    public virtual Texture2D Picture => GamePictures.Get("Items/Pictures/" + (string.IsNullOrEmpty(picture) ? id + ".png" : picture));

    // Adds one message to errors for each problem. Subclasses add their own checks.
    public virtual void Validate(List<string> errors)
    {
        if (string.IsNullOrEmpty(id)) errors.Add("missing data (id)");
        if (string.IsNullOrEmpty(name)) errors.Add("missing data (name)");
        if (!Sellers.Contains(seller))
            errors.Add($"unknown seller '{seller}', use one of: {string.Join(", ", Sellers)}");
        if (price <= 0) errors.Add("price must be above 0");
        if (priceIncrease < 0) errors.Add("priceIncrease can not be below 0");
        if (maxCount < 0) errors.Add("maxCount can not be below 0");
    }
}

// Shop phase: stocked on shelves and sold to customers.
[System.Serializable]
public class GoodsInfo : ItemInfo
{
    public int sellPrice;               // the normal price, the player can ask for more or less
    public string storedIn;             // id of furniture such as a freezer, left out = on ordinary shelves
    public bool onlyIfOnShelf;          // true = customers only want it while it is on a shelf, so nobody misses it
    public float priceImpact = 1;       // how much customers care about the price: 2 = twice as much, 0 = they pay anything

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (sellPrice <= 0) errors.Add("sellPrice must be above 0");
        if (priceImpact < 0) errors.Add("priceImpact can not be below 0");
    }
}

// Used up by a machine in the shop, see MachineInfo.
[System.Serializable]
public class IngredientInfo : ItemInfo
{
}

// Held until it is used, e.g. hand mirror, emergency button, ancient contract, blood bag.
// With results, the player can use it at any door at night. Dialogue can also ask for it with item:<id>
// and take it with take:<id>. In the shop staff may ask for it.
[System.Serializable]
public class ToolInfo : ItemInfo
{
    public string useText;              // the button during a visit, empty = "Use <name>"
    public bool usedUp;                 // true = using it at a door costs one
    public List<ToolResult> results = new List<ToolResult>();   // the first one that fits happens

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        for (int i = 0; i < results.Count; i++) results[i].Validate($"result {i + 1}", false, errors);
    }
}

// Raises one stat of the game: value = defaultValue + coefficient * level.
// The two numbers are in gameDefaults.json, the item only adds levels.
[System.Serializable]
public abstract class StatItemInfo : ItemInfo
{
    // A new stat needs a name here and a line in PlayerState that uses it.
    public static readonly List<string> Stats = new List<string> { "speed", "charm", "filesPerNight", "bargain", "bonus" };

    public string stat;
    public int levels = 1;              // e.g. 2 for a stronger serum

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (!string.IsNullOrEmpty(stat) && !Stats.Contains(stat))
            errors.Add($"unknown stat '{stat}', use one of: {string.Join(", ", Stats)}");
        if (levels <= 0) errors.Add("levels must be above 0");
    }
}

// Held like a tool, works for the rest of the game once taken.
[System.Serializable]
public class SerumInfo : StatItemInfo
{
    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (string.IsNullOrEmpty(stat)) errors.Add("missing data (stat)");
    }
}

// Works as soon as it is bought. Raises a stat, shows more in the resident files, or both.
[System.Serializable]
public class UpgradeInfo : StatItemInfo
{
    // What a resident file can show. The name is always shown.
    public static readonly List<string> FileFields = new List<string>
    {
        "age", "appearance", "hobbies", "householdSize", "shopNotes"
    };

    public List<string> unlockFileFields = new List<string>();

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (string.IsNullOrEmpty(stat) && unlockFileFields.Count == 0)
            errors.Add("upgrade does nothing, it needs stat or unlockFileFields");
        foreach (string field in unlockFileFields)
        {
            if (!FileFields.Contains(field))
                errors.Add($"unknown file field '{field}', use one of: {string.Join(", ", FileFields)}");
        }
    }
}
