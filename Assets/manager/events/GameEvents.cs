using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Remembers when an event happened, for "once" and "waitDays"
[Serializable]
public class EventRecord
{
    public string id;
    public int lastDay;
}

// The special event of this day or night. ShopManager and NightManager call Start,
// the rules ask for the numbers, e.g. rent * GameEvents.Factor("rent"). Without an event nothing changes.
public static class GameEvents
{
    private const int ShopRandom = -4, NightRandom = -5;        // see GameState.RandomFor

    private static readonly List<DayEvent> all = new List<DayEvent>();
    private static float timePart = -1;                         // of the opening time, below 0 = not open yet

    public static DayEvent Today { get; private set; }          // null = a normal day
    public static EventChoice Choice { get; private set; }      // what the player answered, null = nothing yet
    public static int MoneyChange { get; private set; }         // through the event itself, for the report

    public static bool NeedsAnswer => Today != null && Today.choices.Count > 0 && Choice == null;

    // The event's own effects, light and weather
    public static bool IsHappening => Today != null && (Choice == null || !Choice.stopsEvent)
        && (!Today.IsTimed || timePart >= Today.from && timePart < Today.to);

    // ---- which event ----

    // Call after the game was saved and before the rules of the day are made
    public static void Start(string scene, GameState state)
    {
        Clear();
        Today = Pick(scene, state);
        if (Today == null) return;
        EventRecord record = state.events.Find(r => r.id == Today.id);
        if (record == null)
        {
            record = new EventRecord { id = Today.id };
            state.events.Add(record);
        }
        record.lastDay = state.day;
        Apply(Today.effectTerms, state);
    }

    private static void Clear()
    {
        Today = null;
        Choice = null;
        MoneyChange = 0;
        timePart = -1;
    }

    // The seed and the day decide. Conditions can make a difference, because they ask what the player did.
    private static DayEvent Pick(string scene, GameState state)
    {
        List<DayEvent> possible = all.Where(e => e.scene == scene && CanHappen(e, state)).ToList();
        DayEvent certain = possible.Find(e => e.days.Count > 0) ?? possible.Find(e => e.mustHappen);
        if (certain != null) return certain;

        EventDefaults settings = GameDefaults.Current.events;
        bool isShop = scene == GameFlow.ShopScene;
        System.Random random = state.RandomFor(isShop ? ShopRandom : NightRandom);
        bool comes = random.NextDouble() < (isShop ? settings.shopChance : settings.nightChance);
        int total = possible.Sum(e => e.weight);
        if (!comes || total == 0 || state.day < settings.firstDay) return null;
        int roll = random.Next(total);
        foreach (DayEvent e in possible)
        {
            roll -= e.weight;
            if (roll < 0) return e;
        }
        return null;
    }

    private static bool CanHappen(DayEvent e, GameState state)
    {
        if (state.day < e.firstDay || e.lastDay > 0 && state.day > e.lastDay) return false;
        if (e.days.Count > 0 && !e.days.Contains(state.day)) return false;
        EventRecord record = state.events.Find(r => r.id == e.id);
        if (record != null && (e.once || state.day - record.lastDay <= e.waitDays)) return false;
        return e.conditionTerms.All(c => c.IsTrue(state, null));
    }

    // ---- answers ----

    public static List<EventChoice> GetChoices(GameState state)
    {
        if (!NeedsAnswer) return new List<EventChoice>();
        return Today.choices.Where(c => c.conditionTerms.All(t => t.IsTrue(state, null))).ToList();
    }

    public static void Choose(EventChoice choice, GameState state)
    {
        if (!GetChoices(state).Contains(choice)) return;
        Choice = choice;
        Apply(choice.effectTerms, state);
    }

    private static void Apply(List<DialogueTerm> effects, GameState state)
    {
        int before = state.player.money;
        foreach (DialogueTerm effect in effects) effect.Apply(state, null);
        MoneyChange += state.player.money - before;
    }

    // ---- for the rules ----

    // 0 = the shop has just opened, 1 = it is closing. For events with from and to
    public static void SetTime(float part)
    {
        timePart = part;
    }

    private static IEnumerable<EventEffect> ActiveEffects()
    {
        if (Today == null) return Enumerable.Empty<EventEffect>();
        IEnumerable<EventEffect> effects = IsHappening ? Today.effects : Enumerable.Empty<EventEffect>();
        return Choice == null ? effects : effects.Concat(Choice.effects);
    }

    // For effects that multiply. 1 = nothing changes
    public static float Factor(string type, string itemId = null)
    {
        float factor = 1;
        foreach (EventEffect e in ActiveEffects())
        {
            if (e.type == type && (string.IsNullOrEmpty(e.item) || e.item == itemId)) factor *= e.value;
        }
        return factor;
    }

    // For effects that add. 0 = nothing changes
    public static int Sum(string type) => Mathf.RoundToInt(ActiveEffects().Where(e => e.type == type).Sum(e => e.value));

    // For effects that replace a value
    public static float Get(string type, float usual)
    {
        return ActiveEffects().Where(e => e.type == type).Select(e => e.value).DefaultIfEmpty(usual).Last();
    }

    // What a customer wants instead of the usual, null = the usual. Uses the random numbers only when something is craved.
    public static string GetCraving(System.Random random)
    {
        foreach (EventEffect e in ActiveEffects().Where(e => e.type == "crave"))
        {
            if (random.NextDouble() < e.value) return e.item;
        }
        return null;
    }

    public static bool ShowsField(string field) => ActiveEffects().Any(e => e.type == "show_field" && e.field == field);

    // What changes, for the player
    public static List<string> Describe()
    {
        if (Today == null) return new List<string>();
        IEnumerable<EventEffect> effects = Choice != null && Choice.stopsEvent ? Choice.effects
            : Choice != null ? Today.effects.Concat(Choice.effects) : Today.effects;
        return effects.Select(e => e.Describe()).Where(t => t != "").ToList();
    }

    // ---- loading ----

    // After ItemDatabase, which loads one step earlier, and before any Awake
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        all.Clear();
        Clear();
        string folder = Path.Combine(Application.streamingAssetsPath, "Events");
        if (!Directory.Exists(folder)) return;      // a game without events
        // sorted, so the order is the same on every computer
        foreach (string path in Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories).OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            // one broken file should not stop the others from loading
            try
            {
                DayEvent e = JsonUtility.FromJson<DayEvent>(File.ReadAllText(path));
                if (e == null) throw new Exception("file is empty");
                List<string> errors = new List<string>();
                e.Validate(errors);
                if (all.Exists(other => other.id == e.id)) errors.Add($"Duplicate id '{e.id}'");
                foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
                if (errors.Count == 0) all.Add(e);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            }
        }
    }
}
