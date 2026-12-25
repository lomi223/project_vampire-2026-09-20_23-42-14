using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

[System.Serializable]
public class FrameData
{
    public float x;
    public float y;
    public float width;
    public float height;
    public float durationInSeconds;
}

[System.Serializable]
public class ImageInfo
{
    public string state;
    public bool isAnimation;
    public string spriteSheetFileName;
    public List<FrameData> frames = new List<FrameData>();

}

// Something the vampire can do for the shop after joining the player.
// A new type needs a name here and code that uses it: ShopDay for the rules, ShopStaff for a job.
[System.Serializable]
public class ShopEffect
{
    public const string MoreCustomers = "more_customers";   // value 1.5 = 50% more, for durationInSeconds after opening (0 = all day)
    public const string StopTime = "stop_time";             // the clock stands still for durationInSeconds, value is not used
    public const string Restock = "restock";                // refills shelves, value 1.5 = works 50% faster
    public const string Cashier = "cashier";                // scans items, value 1.5 = works 50% faster
    public static readonly List<string> Types = new List<string> { MoreCustomers, StopTime, Restock, Cashier };

    public string type;                 // one of Types
    public float value;
    public float durationInSeconds;

    public void Validate(List<string> errors)
    {
        if (!Types.Contains(type)) errors.Add($"unknown type '{type}' in shopEffects, use one of: {string.Join(", ", Types)}");
        else if (type == StopTime && durationInSeconds <= 0) errors.Add($"{type} in shopEffects needs durationInSeconds above 0");
        else if (type != StopTime && value <= 0) errors.Add($"{type} in shopEffects needs a value above 0");
        if (durationInSeconds < 0) errors.Add("durationInSeconds in shopEffects can not be below 0");
    }
}

// Main class: data shared by every character.
// CharacterType in the JSON decides which class below is created (see CharacterManager.Parse).
[System.Serializable]
public class CharacterInfo
{
    public string folderName;
    public string name;
    public string CharacterType;        // "customer", "resident" or "npc"
    public bool isVampire;
    public List<ShopEffect> shopEffects = new List<ShopEffect>();   // empty = can not help in the shop
    public List<string> needs = new List<string>();     // item ids a vampire with a job may ask for, empty = never asks
    public List<ImageInfo> Images = new List<ImageInfo>();

    // Walks around in the shop as staff
    public bool HasShopJob => shopEffects.Exists(e => e.type == ShopEffect.Cashier || e.type == ShopEffect.Restock);

    // For {field} in dialogue: what is known about this character. null if there is no such field.
    public virtual string GetRecord(string field) => field == "name" ? name : null;

    // For {shown:field} in dialogue: what the character says or shows
    public virtual string GetShown(string field) => GetRecord(field);

    // Adds one message to errors for each problem. Subclasses add their own checks.
    public virtual void Validate(List<string> errors)
    {
        if (string.IsNullOrEmpty(folderName)) errors.Add("missing data (folderName)");
        if (string.IsNullOrEmpty(name)) errors.Add("missing data (name)");
        foreach (ShopEffect effect in shopEffects) effect.Validate(errors);
    }
}

// Store phase
[System.Serializable]
public class CustomerInfo : CharacterInfo
{
    public int SpawnWeight = 0;         // normal customers only
    public bool isSpecial;              // true = triggers dialogue, false = scans items
    public string dialogueId;           // special customers only
    public List<string> itemIds = new List<string>();   // items a normal customer may buy

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (isSpecial)
        {
            if (string.IsNullOrEmpty(dialogueId)) errors.Add("special customer is missing dialogueId");
        }
        else
        {
            if (SpawnWeight <= 0) errors.Add("SpawnWeight must be above 0");
            if (itemIds.Count == 0) errors.Add("itemIds is empty");
        }
    }
}

// Night phase: the normal fields are the true record the player checks against.
[System.Serializable]
public class ResidentInfo : CharacterInfo
{
    public string householdId;          // id in Json/households.json
    public int age;
    public List<string> appearance = new List<string>();
    public List<string> hobbies = new List<string>();
    public List<Clue> clues = new List<Clue>();     // what does not match the record

    public string dialogueId;           // their conversation, many residents can share one
    public int startLikeability;        // 0 to 100, before the first visit
    public List<string> shopNotes = new List<string>();     // how they behave as a customer, shown in the file

    // Story characters: their file always comes, on top of the normal files, while appearCondition is true.
    public bool isSpecial;
    public bool isStrongVampire;
    public string appearCondition;      // e.g. "day>=3;flag:black_market_open", same as in dialogue. Empty = always

    public List<ToolReaction> toolReactions = new List<ToolReaction>();     // own answers to tools, empty = like everybody else

    [System.NonSerialized] public int householdSize;        // counted by CharacterManager

    public override string GetRecord(string field)
    {
        switch (field)
        {
            case "age":           return age.ToString();
            case "appearance":    return string.Join(", ", appearance);
            case "hobbies":       return string.Join(", ", hobbies);
            case "householdSize": return householdSize.ToString();
            case "shopNotes":     return string.Join(" ", shopNotes);
            default:              return base.GetRecord(field);
        }
    }

    public override string GetShown(string field)
    {
        Clue clue = clues.Find(c => c.field == field);
        return clue == null ? GetRecord(field) : clue.shownValue;
    }

    public bool HasClue(string field) => clues.Exists(c => c.field == field);

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (string.IsNullOrEmpty(householdId)) errors.Add("missing data (householdId)");
        if (age <= 0) errors.Add("age must be above 0");
        if (string.IsNullOrEmpty(dialogueId)) errors.Add("missing data (dialogueId)");
        if (startLikeability < 0 || startLikeability > 100) errors.Add("startLikeability must be from 0 to 100");
        if (isStrongVampire && !(isVampire && isSpecial)) errors.Add("isStrongVampire also needs isVampire and isSpecial");
        foreach (DialogueTerm term in DialogueTerm.ParseConditions(appearCondition, errors))
        {
            if (term.name == "once") errors.Add("appearCondition can not use 'once'");
        }
        foreach (ToolReaction reaction in toolReactions)
        {
            if (string.IsNullOrEmpty(reaction.tool)) errors.Add("a toolReaction is missing data (tool)");
            reaction.Validate($"toolReaction '{reaction.tool}'", isVampire, errors);
        }
        if (isVampire && !isSpecial && clues.Count == 0) errors.Add("vampire resident has no clues, the player can not find them");
        foreach (Clue clue in clues)
        {
            if (!Clue.Fields.Contains(clue.field))
                errors.Add($"unknown clue field '{clue.field}', use one of: {string.Join(", ", Clue.Fields)}");
            if (string.IsNullOrEmpty(clue.shownValue)) errors.Add($"clue '{clue.field}' is missing shownValue");
        }
    }
}

// Story only
[System.Serializable]
public class NpcInfo : CharacterInfo
{
    public string dialogueId;

    public override void Validate(List<string> errors)
    {
        base.Validate(errors);
        if (string.IsNullOrEmpty(dialogueId)) errors.Add("missing data (dialogueId)");
    }
}

// One mismatch between a resident's record and the person at the door.
[System.Serializable]
public class Clue
{
    public static readonly List<string> Fields = new List<string>
    {
        "name", "age", "appearance", "hobbies", "householdSize"
    };

    public string field;
    public string shownValue;           // what they say or show instead
}

// A home in the neighborhood. How many people live there is counted from the residents.
[System.Serializable]
public class HouseholdInfo
{
    public string id;
    public string address;
}

// JsonUtility can not read a list at the top level of a file, so it needs this wrapper.
[System.Serializable]
public class HouseholdList
{
    public List<HouseholdInfo> households = new List<HouseholdInfo>();
}
