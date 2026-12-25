using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

// One condition ("like>=50", "!flag:met_vera") or one effect ("like+10", "give:bread") of a dialogue row.
// To add a new kind, add one line to the table below that fits. Reading, checking and using it then works by itself.
public class DialogueTerm
{
    // ---- conditions ----

    // Compared with a number: "like>=50"
    private static readonly Dictionary<string, Func<GameState, CharacterInfo, int>> NumberConditions
        = new Dictionary<string, Func<GameState, CharacterInfo, int>>
    {
        { "like",   (state, character) => state.GetCharacter(character).likeability },
        { "visits", (state, character) => state.GetCharacter(character).visits },
        { "day",    (state, character) => state.day },
        { "serums", (state, character) => state.player.SerumsTaken },
        { "staff",  (state, character) => state.characters.Count(c => c.fate == CharacterFate.Signed) },
        { "money",  (state, character) => state.player.money },
    };

    // With an id: "flag:met_vera". "!" in front turns it around.
    private static readonly Dictionary<string, Func<GameState, CharacterInfo, string, bool>> IdConditions
        = new Dictionary<string, Func<GameState, CharacterInfo, string, bool>>
    {
        { "clue", (state, character, id) => character is ResidentInfo resident && state.HasFoundClue(resident, id) },
        { "flag", (state, character, id) => state.HasFlag(id) },
        { "item", (state, character, id) => state.player.HeldCount(id) > 0 },
        { "tool", (state, character, id) => state.GetCharacter(character).toolUses.Exists(u => u.tool == id) },
    };

    // One word: "vampire". "!" in front turns it around.
    private static readonly Dictionary<string, Func<GameState, CharacterInfo, bool>> WordConditions
        = new Dictionary<string, Func<GameState, CharacterInfo, bool>>
    {
        { "vampire", (state, character) => character.isVampire },
    };

    // ---- effects ----

    // Adds or subtracts: "like+10". The number is negative for "-".
    private static readonly Dictionary<string, Action<GameState, CharacterInfo, int>> NumberEffects
        = new Dictionary<string, Action<GameState, CharacterInfo, int>>
    {
        { "like", (state, character, number) => state.GetCharacter(character).ChangeLikeability(number) },
        { "money", (state, character, number) => state.player.money += number },
    };

    // With an id: "give:bread"
    private static readonly Dictionary<string, Action<GameState, CharacterInfo, string>> IdEffects
        = new Dictionary<string, Action<GameState, CharacterInfo, string>>
    {
        { "clue", (state, character, id) => AddHeard(state.GetCharacter(character), id) },
        { "flag", (state, character, id) => state.SetFlag(id, true) },
        { "give", (state, character, id) => state.player.AddHeld(id) },
        { "take", (state, character, id) => TakeItem(state, id) },
    };

    // With "!" in front: "!flag:met_vera"
    private static readonly Dictionary<string, Action<GameState, CharacterInfo, string>> NotEffects
        = new Dictionary<string, Action<GameState, CharacterInfo, string>>
    {
        { "flag", (state, character, id) => state.SetFlag(id, false) },
    };

    // These depend on the conversation, so Conversation.cs does them. A new one needs a case there.
    private const string Once = "once";
    // These ask or change the character of the conversation, so special events can not use them
    private static readonly List<string> CharacterTerms = new List<string> { "like", "visits", "clue", "tool", "vampire", Once };
    private static readonly List<string> EndEffects = new List<string> { "report", "sign", "die" };

    public bool not;                    // starts with "!"
    public string name;                 // "like", "flag"...
    public string compare;              // >=, <=, >, < or =, only for number conditions
    public int number;
    public string id;                   // what comes after ":"

    public bool UsesItem => name == "item" || name == "tool" || name == "give" || name == "take";
    public bool EndsVisit => EndEffects.Contains(name);
    public bool NeedsCharacter => EndsVisit || CharacterTerms.Contains(name);

    // ---- reading ----

    // Adds one message to errors for each part that can not be read
    public static List<DialogueTerm> ParseConditions(string cell, List<string> errors)
    {
        return Parse(cell, "condition", errors, ReadCondition);
    }

    public static List<DialogueTerm> ParseEffects(string cell, List<string> errors)
    {
        return Parse(cell, "effect", errors, ReadEffect);
    }

    private static List<DialogueTerm> Parse(string cell, string kind, List<string> errors, Func<string, DialogueTerm> read)
    {
        List<DialogueTerm> terms = new List<DialogueTerm>();
        foreach (string part in (cell ?? "").Split(';'))
        {
            string text = part.Trim();
            if (text == "") continue;
            DialogueTerm term = read(text);
            if (term == null) errors.Add($"unknown {kind} '{text}'");
            else if (term.name == "clue" && !Clue.Fields.Contains(term.id))
                errors.Add($"unknown clue field '{term.id}', use one of: {string.Join(", ", Clue.Fields)}");
            else terms.Add(term);
        }
        return terms;
    }

    // For conditions and effects in JSON that do not belong to a conversation
    public static void CheckOutsideDialogue(string conditions, string effects, List<string> errors)
    {
        if (ParseConditions(conditions, errors).Exists(c => c.name == Once)) errors.Add("'once' only works for a choice");
        foreach (DialogueTerm e in ParseEffects(effects, errors))
        {
            if (e.EndsVisit) errors.Add($"'{e.name}' only works in a conversation at night");
        }
    }

    private static DialogueTerm ReadCondition(string text)
    {
        if (text == Once) return new DialogueTerm { name = text };

        bool not = text.StartsWith("!");
        string word = not ? text.Substring(1).Trim() : text;
        if (WordConditions.ContainsKey(word)) return new DialogueTerm { name = word, not = not };

        Match m = Regex.Match(text, @"^(\w+)\s*(>=|<=|>|<|=)\s*(-?\d{1,9})$");
        if (m.Success && NumberConditions.ContainsKey(m.Groups[1].Value))
            return new DialogueTerm { name = m.Groups[1].Value, compare = m.Groups[2].Value, number = int.Parse(m.Groups[3].Value) };

        DialogueTerm term = ReadId(text);
        return term != null && IdConditions.ContainsKey(term.name) ? term : null;
    }

    private static DialogueTerm ReadEffect(string text)
    {
        if (EndEffects.Contains(text)) return new DialogueTerm { name = text };

        Match m = Regex.Match(text, @"^(\w+)\s*([+-])\s*(\d{1,9})$");
        if (m.Success && NumberEffects.ContainsKey(m.Groups[1].Value))
            return new DialogueTerm { name = m.Groups[1].Value, number = int.Parse(m.Groups[2].Value + m.Groups[3].Value) };

        DialogueTerm term = ReadId(text);
        return term != null && (term.not ? NotEffects : IdEffects).ContainsKey(term.name) ? term : null;
    }

    private static DialogueTerm ReadId(string text)
    {
        Match m = Regex.Match(text, @"^(!?)\s*(\w+)\s*:\s*(.+)$");
        if (!m.Success) return null;
        return new DialogueTerm { not = m.Groups[1].Value == "!", name = m.Groups[2].Value, id = m.Groups[3].Value };
    }

    // ---- using ----

    // Conversation checks "once" itself
    public bool IsTrue(GameState state, CharacterInfo character)
    {
        if (name == Once) return true;
        if (compare != null) return Compare(NumberConditions[name](state, character));
        if (id != null) return IdConditions[name](state, character, id) != not;
        return WordConditions[name](state, character) != not;
    }

    // Conversation does the EndEffects itself
    public void Apply(GameState state, CharacterInfo character)
    {
        if (EndEffects.Contains(name)) return;
        if (id == null) NumberEffects[name](state, character, number);
        else (not ? NotEffects : IdEffects)[name](state, character, id);
    }

    private static void AddHeard(CharacterState character, string field)
    {
        if (!character.heard.Contains(field)) character.heard.Add(field);
    }

    private static void TakeItem(GameState state, string id)
    {
        if (!state.player.RemoveHeld(id)) Debug.LogWarning($"take:{id}, but the player has none. Check with item:{id} first");
    }

    private bool Compare(int value)
    {
        switch (compare)
        {
            case ">=": return value >= number;
            case "<=": return value <= number;
            case ">":  return value > number;
            case "<":  return value < number;
            default:   return value == number;
        }
    }
}
