using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// One save file. The JSON has the same names.
[Serializable]
public class SaveFile
{
    public int version;
    public string savedAt;              // UTC
    public string scene;                // "Shop" or "Night"
    public GameState state;

    // "Day 3" or "Night 3"
    public string Place => (scene == GameFlow.NightScene ? "Night " : "Day ") + state.day;

    // Later in the story = higher
    public int Progress => state.day * 2 + (scene == GameFlow.NightScene ? 1 : 0);

    public string LocalTime =>
        DateTime.TryParse(savedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime time)
            ? time.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : "";
}

// One line on the save and load pages
public class SaveSlot
{
    public string name;                 // file name without .json
    public string title;
    public SaveFile file;               // null = empty or not readable
    public string problem;              // why it is not readable, null = no problem

    public bool IsEmpty => file == null && problem == null;
}

// Saves and loads games. Every save is a readable JSON file in the folder Saves.
// A save is always the start of a day or a night, so nothing in the middle of a scene has to be saved.
// ShopManager and NightManager call SceneStarted, the menu calls the rest.
public static class SaveGames
{
    public const string Autosave = "autosave";
    public const string OlderAutosave = "autosave_older";       // the autosave that another game would have overwritten
    private const int Version = 1;                              // raise it when old saves can not be read anymore

    private static SaveFile start;      // the start of this day or night, null = nothing to save
    private static bool isAutosaved;

    // C:/Users/<name>/AppData/LocalLow/<company>/<game>/Saves on Windows
    public static string Folder => Path.Combine(Application.persistentDataPath, "Saves");

    private static string PathOf(string name) => Path.Combine(Folder, name + ".json");

    // False after an ending
    public static bool CanSave => start != null;

    // What a save made now goes back to, e.g. "Night 3"
    public static string StartPlace => start?.Place;

    // For the questions before the player leaves a game
    public static string WhatIsKept()
    {
        if (!CanSave) return "This game is over.";
        return isAutosaved ? $"The game was saved at the start of {StartPlace}. What you did after that will be lost."
            : "This game was not saved by itself. Use \"Save game\" first if you want to keep it.";
    }

    // ---- while playing ----

    // Call before anything changes the state. Remembers the game as it is now and saves it.
    public static void SceneStarted(string scene, GameState state)
    {
        start = new SaveFile { version = Version, scene = scene, state = Copy(state) };
        isAutosaved = false;
        // on the first morning there is nothing to lose, and "New game" should not replace the last game right away
        if (scene == GameFlow.ShopScene && state.day == 1) return;
        try
        {
            KeepOlderAutosave();
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not keep the older autosave: {e.Message}");
            return;
        }
        isAutosaved = Save(Autosave) == null;
    }

    // Another game, or a later day of this game (the player loaded an older save), is not lost at once
    private static void KeepOlderAutosave()
    {
        if (!File.Exists(PathOf(Autosave))) return;
        SaveFile old = Read(Autosave, out _);
        if (old != null && old.state.seed == start.state.seed && old.Progress <= start.Progress) return;
        File.Copy(PathOf(Autosave), PathOf(OlderAutosave), true);
    }

    // After an ending this game can not be saved anymore. Saves in slots stay.
    public static void GameEnded()
    {
        if (start == null) return;
        int seed = start.state.seed;
        start = null;
        isAutosaved = false;
        if (!GameDefaults.Current.save.endingDeletesAutosave) return;
        SaveFile autosave = Read(Autosave, out _);
        if (autosave == null || autosave.state.seed != seed) return;
        try
        {
            File.Delete(PathOf(Autosave));
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not delete the autosave: {e.Message}");
        }
    }

    // ---- save and load ----

    // Returns what went wrong, null = saved
    public static string Save(string name)
    {
        if (!CanSave) return "this game is over";
        try
        {
            start.savedAt = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            Directory.CreateDirectory(Folder);
            // first into another file, so the old save is still there if the computer stops in the middle
            string path = PathOf(name), unfinished = path + ".tmp";
            File.WriteAllText(unfinished, JsonUtility.ToJson(start, true));
            if (File.Exists(path)) File.Replace(unfinished, path, null);
            else File.Move(unfinished, path);
            return null;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not save {name}: {e.Message}");
            return e.Message;
        }
    }

    // null = there is no such save, or it has a problem
    public static SaveFile Read(string name, out string problem)
    {
        problem = null;
        if (!File.Exists(PathOf(name))) return null;
        try
        {
            SaveFile file = JsonUtility.FromJson<SaveFile>(File.ReadAllText(PathOf(name)));
            problem = FindProblem(file);
            if (problem == null)
            {
                RemoveUnknownItems(file.state, name);
                return file;
            }
        }
        catch (Exception e)
        {
            problem = e.Message;
        }
        Debug.LogWarning($"Can not read the save {PathOf(name)}: {problem}");
        return null;
    }

    private static string FindProblem(SaveFile file)
    {
        if (file == null || file.version < 1 || file.state == null || file.state.player == null) return "this is not a save";
        if (file.version > Version) return "saved by a newer version of the game";
        if (file.scene != GameFlow.ShopScene && file.scene != GameFlow.NightScene) return $"unknown scene '{file.scene}'";
        if (file.state.day < 1 || file.state.shopLevel < 0) return "day or shopLevel is too low";
        return null;
    }

    // An item can be gone when the player removed a mod. The rest of the save still works.
    private static void RemoveUnknownItems(GameState state, string name)
    {
        bool IsUnknown(string id) => !string.IsNullOrEmpty(id) && ItemDatabase.Get(id) == null;
        List<string> unknown = state.player.held.Concat(state.player.active).Select(i => i.id)
            .Concat(state.shelves.Select(s => s.itemId)).Where(IsUnknown).Distinct().ToList();
        if (unknown.Count == 0) return;
        state.player.held.RemoveAll(i => IsUnknown(i.id));
        state.player.active.RemoveAll(i => IsUnknown(i.id));
        foreach (ShelfStock shelf in state.shelves.Where(s => IsUnknown(s.itemId)))
        {
            shelf.itemId = null;
            shelf.count = 0;
        }
        Debug.LogWarning($"The save {name} has items that are not in StreamingAssets/Items anymore: {string.Join(", ", unknown)}");
    }

    // ---- for the menu ----

    // The numbered slots, and the autosaves in front of them when loading
    public static List<SaveSlot> GetSlots(bool withAutosaves)
    {
        List<SaveSlot> slots = new List<SaveSlot>();
        if (withAutosaves)
        {
            slots.Add(ReadSlot(Autosave, "Autosave"));
            slots.Add(ReadSlot(OlderAutosave, "Older autosave"));
        }
        for (int i = 1; i <= GameDefaults.Current.save.slots; i++) slots.Add(ReadSlot("slot_" + i, "Slot " + i));
        return slots;
    }

    private static SaveSlot ReadSlot(string name, string title)
    {
        SaveSlot slot = new SaveSlot { name = name, title = title };
        slot.file = Read(name, out slot.problem);
        return slot;
    }

    // For "Continue" on the title screen, null = there is nothing to continue
    public static SaveFile GetLatest()
    {
        return GetSlots(true).Where(s => s.file != null && s.name != OlderAutosave).Select(s => s.file)
            .OrderByDescending(f => f.savedAt, StringComparer.Ordinal).FirstOrDefault();
    }

    private static GameState Copy(GameState state) => JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));

    // Domain reload is off in this project, so the last game has to be cleared by hand.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        start = null;
        isAutosaved = false;
    }
}
