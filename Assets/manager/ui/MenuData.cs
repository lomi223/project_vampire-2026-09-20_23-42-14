using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// One line on the "Controls" page
[Serializable]
public class ControlHint
{
    public string keys;
    public string action;
}

// The text on a dark screen before a day or a night begins
[Serializable]
public class TitleCard
{
    public string scene;        // "Shop" or "Night"
    public int day;             // 0 = every day that has no card of its own
    public string title;        // {day} becomes the number of the day
    public string text;
}

// Used until the player changes a setting
[Serializable]
public class SettingDefaults
{
    public int volume;                  // 0 to 100
    public bool pauseInBackground;      // true = pause when the player switches to another window
}

// The title screen, the pause menu, the default settings and the title cards from StreamingAssets/Json/menu.json.
[Serializable]
public class MenuData
{
    public static readonly List<string> ButtonNames = new List<string> { "continue", "save", "load", "casebook", "settings", "controls", "newgame", "title", "quit" };
    public static readonly List<string> TitleButtonNames = new List<string> { "continue", "newgame", "load", "settings", "controls", "quit" };

    public static MenuData Current { get; private set; } = new MenuData();

    public string title = "";                               // on the title screen
    public string subtitle = "";
    public List<string> titleButtons = TitleButtonNames.ToList();   // title screen, in this order, leave one out to hide it
    public List<string> buttons = new List<string>();       // pause menu, the same way
    public SettingDefaults settings = new SettingDefaults();
    public List<ControlHint> controls = new List<ControlHint>();
    public float titleCardSeconds;                          // 0 = no title cards
    public List<TitleCard> titleCards = new List<TitleCard>();

    // null = no card. Several cards for the same scene and day take turns.
    public TitleCard GetTitleCard(string scene, int day)
    {
        if (titleCardSeconds <= 0) return null;
        List<TitleCard> cards = titleCards.Where(c => c.scene == scene && c.day == day).ToList();
        if (cards.Count == 0) cards = titleCards.Where(c => c.scene == scene && c.day == 0).ToList();
        return cards.Count == 0 ? null : cards[day % cards.Count];
    }

    // ---- loading ----

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        Current = new MenuData { buttons = ButtonNames.ToList() };      // the menu also works without the file
        string path = Path.Combine(Application.streamingAssetsPath, "Json", "menu.json");
        if (!File.Exists(path))
        {
            Debug.LogError("Could not find menu file at: " + path);
            return;
        }
        try
        {
            MenuData loaded = JsonUtility.FromJson<MenuData>(File.ReadAllText(path));
            if (loaded == null) throw new Exception("file is empty");
            Current = loaded;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            return;
        }

        List<string> errors = new List<string>();
        Current.Validate(errors);
        foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
    }

    private void Validate(List<string> errors)
    {
        foreach (string button in buttons.Where(b => !ButtonNames.Contains(b)))
            errors.Add($"unknown button '{button}', use one of: {string.Join(", ", ButtonNames)}");
        foreach (string button in titleButtons.Where(b => !TitleButtonNames.Contains(b)))
            errors.Add($"unknown button '{button}' in titleButtons, use one of: {string.Join(", ", TitleButtonNames)}");
        if (settings.volume < 0 || settings.volume > 100) errors.Add("settings.volume must be from 0 to 100");
        foreach (TitleCard card in titleCards)
        {
            if (card.scene != GameFlow.ShopScene && card.scene != GameFlow.NightScene)
                errors.Add($"unknown scene '{card.scene}' in titleCards, use {GameFlow.ShopScene} or {GameFlow.NightScene}");
            if (card.day < 0) errors.Add("day in titleCards can not be below 0");
        }
    }
}
