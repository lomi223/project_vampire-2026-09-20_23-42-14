using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum EffectMath
{
    Multiply,       // 1.5 = 50% more, several are multiplied
    Add,            // 2 = two more, several are added
    Set             // replaces the usual value, the last one wins
}

// What one type of effect means. A new type is one line in EventEffect.Kinds,
// and one GameEvents.Factor, Sum or Get where the game uses the value.
public class EffectKind
{
    public readonly EffectMath math;
    public readonly string scene;       // null = shop and night
    public readonly string text;        // for the player, {value} and {item} are filled in, null = no line
    public bool canHaveItem, needsItem; // works for one item only
    public bool isWholeDay;             // is used once, so it can not begin or end in the middle of the day

    public EffectKind(EffectMath math, string scene, string text)
    {
        this.math = math;
        this.scene = scene;
        this.text = text;
    }
}

// One line in "effects", e.g. { "type": "customers", "value": 1.5 }
[Serializable]
public class EventEffect
{
    private const string Shop = GameFlow.ShopScene, Night = GameFlow.NightScene;

    public static readonly Dictionary<string, EffectKind> Kinds = new Dictionary<string, EffectKind>
    {
        // shop
        { "customers",       new EffectKind(EffectMath.Multiply, Shop, "Customers {value}") },
        { "customer_limit",  new EffectKind(EffectMath.Multiply, Shop, "Room for customers {value}") },
        { "customer_speed",  new EffectKind(EffectMath.Multiply, Shop, "Walking speed of customers {value}") },
        { "patience",        new EffectKind(EffectMath.Multiply, Shop, "Patience in line {value}") },
        { "max_items",       new EffectKind(EffectMath.Add,      Shop, "Items per customer {value}") },
        { "crave",           new EffectKind(EffectMath.Set,      Shop, "Everybody wants {item}") { needsItem = true } },
        { "pay_more",        new EffectKind(EffectMath.Multiply, Shop, "Accepted price for {item} {value}") { canHaveItem = true } },
        { "open_time",       new EffectKind(EffectMath.Add,      Shop, "Opening time {value} s") { isWholeDay = true } },
        { "rent",            new EffectKind(EffectMath.Multiply, Shop, "Rent {value}") { isWholeDay = true } },
        { "staff_speed",     new EffectKind(EffectMath.Multiply, Shop, "Vampire staff speed {value}") },
        { "player_speed",    new EffectKind(EffectMath.Multiply, Shop, "Your walking speed {value}") },
        { "inspector_chance", new EffectKind(EffectMath.Set,     Shop, null) { isWholeDay = true } },
        // shop and night
        { "buy_price",       new EffectKind(EffectMath.Multiply, null, "Order price of {item} {value}") { canHaveItem = true, isWholeDay = true } },
        // night
        { "files",           new EffectKind(EffectMath.Add,      Night, "Files {value}") },
        { "vampires",        new EffectKind(EffectMath.Add,      Night, "Files of vampires {value}") },
        { "visit_limit",     new EffectKind(EffectMath.Set,      Night, "Doors you can visit: {value}") },
        { "like",            new EffectKind(EffectMath.Add,      Night, "Likeability at every door {value}") },
        { "salary",          new EffectKind(EffectMath.Multiply, Night, "Salary {value}") },
        { "bonus",           new EffectKind(EffectMath.Multiply, Night, "Bonus per vampire {value}") },
        { "fine",            new EffectKind(EffectMath.Multiply, Night, "Fine per human {value}") },
        { "show_field",      new EffectKind(EffectMath.Set,      Night, "Files show: {field}") },
    };

    public string type;
    public float value;
    public string item;                 // item id, left out = all items
    public string field;                // only for show_field, see UpgradeInfo.FileFields

    // For the player. "" = nothing to show
    public string Describe()
    {
        EffectKind kind = Kinds[type];
        if (kind.text == null) return "";
        string number = kind.math == EffectMath.Multiply ? $"{Mathf.RoundToInt((value - 1) * 100):+0;-0;+0}%"
            : kind.math == EffectMath.Add ? $"{Mathf.RoundToInt(value):+0;-0;+0}" : Mathf.RoundToInt(value).ToString();
        return kind.text.Replace("{value}", number).Replace("{field}", field)
            .Replace("{item}", string.IsNullOrEmpty(item) ? "everything" : ItemDatabase.Get(item)?.name);
    }

    public void Validate(string scene, bool isTimed, List<string> errors)
    {
        if (type == null || !Kinds.TryGetValue(type, out EffectKind kind))
        {
            errors.Add($"unknown effect type '{type}', use one of: {string.Join(", ", Kinds.Keys)}");
            return;
        }
        if (kind.scene != null && kind.scene != scene) errors.Add($"effect '{type}' only works in the scene {kind.scene}");
        if (isTimed && kind.isWholeDay) errors.Add($"effect '{type}' only works for the whole day, not with from and to");
        if (type == "show_field")
        {
            if (!UpgradeInfo.FileFields.Contains(field)) errors.Add($"unknown field '{field}', use one of: {string.Join(", ", UpgradeInfo.FileFields)}");
            return;
        }
        // a missing or misspelled value is read as 0
        if (kind.math == EffectMath.Multiply && value <= 0) errors.Add($"effect '{type}' needs a value above 0");
        if (kind.math == EffectMath.Add && value == 0) errors.Add($"effect '{type}' needs a value that is not 0");
        if ((type == "crave" || type == "inspector_chance") && (value < 0 || value > 1)) errors.Add($"the value of '{type}' must be 0 to 1");
        if (type == "visit_limit" && value < 1) errors.Add("the value of 'visit_limit' must be 1 or more");
        bool hasItem = !string.IsNullOrEmpty(item);
        if (kind.needsItem && !hasItem) errors.Add($"effect '{type}' needs an item");
        if (hasItem && !kind.needsItem && !kind.canHaveItem) errors.Add($"effect '{type}' can not have an item");
        if (hasItem && ItemDatabase.Get(item) == null) errors.Add($"there is no item '{item}'");
        else if (type == "crave" && hasItem && !(ItemDatabase.Get(item) is GoodsInfo)) errors.Add($"'{item}' is not goods, so nobody can buy it");
    }
}

// Something the player can answer before the day or night begins
[Serializable]
public class EventChoice
{
    public string text;                 // the button
    public string condition;            // the same as in dialogue, false = the button is hidden
    public string result;               // shown afterwards
    public string effect;               // happens at once, the same as in dialogue
    public bool stopsEvent;             // true = the event's own effects, light and weather do not happen
    public List<EventEffect> effects = new List<EventEffect>();     // for the rest of this day or night

    [NonSerialized] public List<DialogueTerm> conditionTerms = new List<DialogueTerm>();
    [NonSerialized] public List<DialogueTerm> effectTerms = new List<DialogueTerm>();
}

// Small things that fall or rise behind the shop and the night screen: snow, rain, confetti, sparks...
[Serializable]
public class EventWeather
{
    public List<string> colors = new List<string>();    // "#RRGGBB" or "#RRGGBBAA"
    public int count;                   // on the screen at once, 0 = no weather
    public float speed = 0.2f;          // screen heights per second, below 0 = rises
    public float sway;                  // how far they move sideways, 1 = a screen height
    public float size = 5;              // pixels on a 1280 x 720 screen
    public float length = 1;            // 1 = square, 12 = a line, such as rain
    public bool soft;                   // true = round with soft edges, such as fog
}

// One file in StreamingAssets/Events: something special that changes a whole shop day or night.
[Serializable]
public class DayEvent
{
    public const int MostChoices = 4;   // more do not fit in the window
    private const int MostWeather = 400;

    public string id;                   // the same as the file name
    public string name;
    public string text;                 // what the player reads
    public string scene;                // "Shop" or "Night"
    public string picture;              // file in StreamingAssets/Events/Pictures, left out = no picture

    // when
    public int weight = 10;             // how often it is chosen, compared with the other events. 0 = never by chance
    public int firstDay;                // never before this day
    public int lastDay;                 // never after this day, 0 = no limit
    public List<int> days = new List<int>();    // happens on exactly these days, and on no others
    public bool mustHappen;             // happens as soon as everything else fits, without luck
    public bool once;                   // only one time in a game
    public int waitDays = 3;            // days before it can come again
    public string condition;            // the same as in dialogue, e.g. "flag:kept_crate"

    // what
    public string effect;               // happens at once, the same as in dialogue
    public List<EventEffect> effects = new List<EventEffect>();
    public List<EventChoice> choices = new List<EventChoice>();

    // only a part of the opening time, 0.5 = the middle. Both 0 = the whole day
    public float from;
    public float to;
    public string startText;            // shown when that part begins
    public string endText;

    // how it looks
    public string light;                // color over the shop or the night background, "#RRGGBB"
    public float lamp;                  // radius of a lamp the player carries, 0 = none. For dark shops
    public EventWeather weather = new EventWeather();
    public string moment;               // animation when it begins, a name from "moments" in Json/animations.json

    [NonSerialized] public List<DialogueTerm> conditionTerms = new List<DialogueTerm>();
    [NonSerialized] public List<DialogueTerm> effectTerms = new List<DialogueTerm>();

    public bool IsTimed => to > 0;

    // null if there is none
    public Texture2D Picture => string.IsNullOrEmpty(picture) ? null : GamePictures.Get("Events/Pictures/" + picture);

    // Also reads the conditions and effects. Adds one message to errors for each problem.
    public void Validate(List<string> errors)
    {
        if (string.IsNullOrEmpty(id)) errors.Add("missing data (id)");
        if (string.IsNullOrEmpty(name)) errors.Add("missing data (name)");
        if (string.IsNullOrEmpty(text)) errors.Add("missing data (text)");
        if (scene != GameFlow.ShopScene && scene != GameFlow.NightScene)
            errors.Add($"unknown scene '{scene}', use {GameFlow.ShopScene} or {GameFlow.NightScene}");
        if (weight < 0) errors.Add("weight can not be below 0");
        if (waitDays < 0) errors.Add("waitDays can not be below 0");
        if (from < 0 || to > 1 || to < from || from > 0 && to == 0) errors.Add("from and to must be from 0 to 1, and to must be larger");
        if (IsTimed && scene == GameFlow.NightScene) errors.Add("from and to only work in the scene Shop, the night has no clock");

        conditionTerms = ReadConditions(condition, errors);
        effectTerms = ReadEffects(effect, errors);
        foreach (EventEffect e in effects) e.Validate(scene, IsTimed, errors);

        if (choices.Count > MostChoices) errors.Add($"more than {MostChoices} choices");
        foreach (EventChoice choice in choices)
        {
            if (string.IsNullOrEmpty(choice.text)) errors.Add("a choice has no text");
            choice.conditionTerms = ReadConditions(choice.condition, errors);
            choice.effectTerms = ReadEffects(choice.effect, errors);
            foreach (EventEffect e in choice.effects) e.Validate(scene, false, errors);
        }
        if (choices.Count > 0 && choices.All(c => c.conditionTerms.Count > 0))
            errors.Add("one choice must have no condition, or the player could be stuck");

        CheckColor(light, "light", errors);
        if (lamp < 0) errors.Add("lamp can not be below 0");
        foreach (string color in weather.colors) CheckColor(color, "weather.colors", errors);
        if (weather.count < 0 || weather.count > MostWeather) errors.Add($"weather.count must be from 0 to {MostWeather}");
        if (weather.count > 0 && (weather.size <= 0 || weather.length <= 0)) errors.Add("weather.size and weather.length must be above 0");
    }

    private static List<DialogueTerm> ReadConditions(string cell, List<string> errors)
    {
        List<DialogueTerm> terms = DialogueTerm.ParseConditions(cell, errors);
        CheckTerms(terms, errors);
        return terms;
    }

    private static List<DialogueTerm> ReadEffects(string cell, List<string> errors)
    {
        List<DialogueTerm> terms = DialogueTerm.ParseEffects(cell, errors);
        CheckTerms(terms, errors);
        return terms;
    }

    private static void CheckTerms(List<DialogueTerm> terms, List<string> errors)
    {
        foreach (DialogueTerm term in terms)
        {
            if (term.NeedsCharacter) errors.Add($"'{term.name}' only works in a conversation");
            else if (term.UsesItem && ItemDatabase.Get(term.id) == null) errors.Add($"there is no item '{term.id}'");
        }
    }

    private static void CheckColor(string color, string where, List<string> errors)
    {
        if (!string.IsNullOrEmpty(color) && !ColorUtility.TryParseHtmlString(color, out _)) errors.Add($"can not read the color '{color}' in {where}, write it like #FF8800");
    }
}
