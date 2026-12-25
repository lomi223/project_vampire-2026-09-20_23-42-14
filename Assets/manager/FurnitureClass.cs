using System.Collections.Generic;
using UnityEngine;

// Furniture the player buys at the computer. shopLayout.json decides where it stands.
// "kind" in the JSON decides which class below is created (see ItemDatabase.ParseFurniture).
[System.Serializable]
public abstract class FurnitureInfo : ItemInfo
{
    public string kind;                 // "storage", "machine", "boost", "tips" or "hiding_place"
    public float moreCustomersPerMinute;    // people come to see it, 0 = no effect

    protected FurnitureInfo()
    {
        maxCount = 1;                   // shopLayout.json has one place for each
    }

    // In StreamingAssets/Shop. The computer shows the same picture.
    public string PictureFile => "Shop/" + (string.IsNullOrEmpty(picture) ? id + ".png" : picture);
    public override Texture2D Picture => GamePictures.Get(PictureFile);

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (maxCount != 1) errors.Add("maxCount of furniture must be 1 or left out");
        if (moreCustomersPerMinute < 0) errors.Add("moreCustomersPerMinute can not be below 0");
    }
}

// A shelf for goods with "storedIn": <id of this furniture>, e.g. a freezer
[System.Serializable]
public class StorageInfo : FurnitureInfo
{
    public LevelValue capacity = new LevelValue();      // most items in it, level = shop level

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (capacity.defaultValue <= 0) errors.Add("capacity.defaultValue is missing or not above 0");
    }
}

// Turns an ingredient into goods that customers take from it, e.g. an ice cream machine
[System.Serializable]
public class MachineInfo : StorageInfo
{
    public string makes;                // id of goods with "storedIn": <id of this machine>
    public string from;                 // item id, one is used up each time
    public int amount;                  // goods made from one ingredient
    public float seconds;               // time for that

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (string.IsNullOrEmpty(makes)) errors.Add("missing data (makes)");
        if (string.IsNullOrEmpty(from)) errors.Add("missing data (from)");
        if (amount <= 0) errors.Add("amount must be above 0");
        if (seconds < 0) errors.Add("seconds can not be below 0");
    }
}

// What a boost changes while it is on
[System.Serializable]
public class FurnitureEffect
{
    public const string MoreCustomers = "more_customers";   // 1.5 = 50% more customers come
    public const string Patience = "patience";              // 1.5 = customers wait 50% longer in line
    public const string BuyChance = "buy_chance";           // 1.2 = 20% more of them accept the price
    public const string StaffSpeed = "staff_speed";         // 1.5 = vampires walk and work 50% faster
    public static readonly List<string> Types = new List<string> { MoreCustomers, Patience, BuyChance, StaffSpeed };

    public string type;                 // one of Types
    public float value;                 // everything is multiplied by this, below 1 = less
}

// The player switches it on for a while, e.g. a radio, a cat or flyers
[System.Serializable]
public class BoostInfo : FurnitureInfo
{
    public string useText;              // what E does, empty = "Use <name>"
    public string stopText;             // only with seconds 0: what E does while it is on
    public string activePicture;        // file in StreamingAssets/Shop while it is on, empty = no change
    public string animation;            // moment in Json/animations.json when it is switched on, empty = only the usual one
    public List<FurnitureEffect> effects = new List<FurnitureEffect>();
    public float seconds;               // 0 = until the player uses it again
    public float restSeconds;           // time until it can be used again
    public int usesPerDay;              // 0 = no limit
    public int costPerUse;

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (effects.Count == 0) errors.Add("effects is empty");
        foreach (FurnitureEffect effect in effects)
        {
            if (!FurnitureEffect.Types.Contains(effect.type))
                errors.Add($"unknown type '{effect.type}' in effects, use one of: {string.Join(", ", FurnitureEffect.Types)}");
            else if (effect.value <= 0) errors.Add($"{effect.type} in effects needs a value above 0");
        }
        if (seconds < 0 || restSeconds < 0 || usesPerDay < 0 || costPerUse < 0)
            errors.Add("seconds, restSeconds, usesPerDay and costPerUse can not be below 0");
    }
}

// Customers sometimes leave a tip for an item. A full jar gets nothing until the player empties it.
[System.Serializable]
public class TipJarInfo : FurnitureInfo
{
    public float chance;                // 0.3 = a tip for 30% of the scanned items
    public float part;                  // 0.2 = a tip is 20% of the price, at least 1
    public int room;                    // most money in the jar

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (chance <= 0 || chance > 1) errors.Add("chance must be above 0 and at most 1");
        if (part < 0) errors.Add("part can not be below 0");
        if (room <= 0) errors.Add("room must be above 0");
    }
}

// Hides several vampires from the inspector at once, from anywhere in the shop
[System.Serializable]
public class HidingPlaceInfo : FurnitureInfo
{
    public string useText;              // what E does, empty = "Hide the vampires"
    public int room;                    // most vampires in it

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (room <= 0) errors.Add("room must be above 0");
    }
}
