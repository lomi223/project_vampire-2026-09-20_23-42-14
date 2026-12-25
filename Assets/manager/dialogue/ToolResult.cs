using System;
using System.Collections.Generic;
using System.Linq;

// One line on the screen after using a tool. The fields mean the same as the columns of a dialogue CSV.
[Serializable]
public class ToolLine
{
    public string speaker;              // "self", "player", a folderName, or empty for narration
    public string state;                // picture
    public string text;
}

// What happens when the player uses a tool at a door. A tool has a list of these, and the first one
// whose condition is true happens. Conditions and effects are the same as in dialogue, see DialogueTerm.
[Serializable]
public class ToolResult
{
    public string condition;            // e.g. "vampire;like>=30", empty = always
    public List<ToolLine> lines = new List<ToolLine>();
    public string effect;               // e.g. "clue:age;like-10", happens after the last line
    public string note;                 // written into the resident's file, empty = nothing

    public bool IsTrue(GameState state, CharacterInfo character)
    {
        return DialogueTerm.ParseConditions(condition, new List<string>()).All(c => c.IsTrue(state, character));
    }

    // As dialogue rows, so Conversation can play them
    public List<DialogueRow> ToRows()
    {
        List<DialogueRow> rows = lines.Select(line => new DialogueRow
        {
            type = DialogueType.Line,
            speaker = line.speaker ?? "",
            state = line.state ?? "",
            text = line.text,
            conditions = new List<DialogueTerm>(),
            effects = new List<DialogueTerm>(),
            next = ""
        }).ToList();
        rows[rows.Count - 1].effects = DialogueTerm.ParseEffects(effect, new List<string>());
        return rows;
    }

    // where = what to call this result in the message. alwaysVampire = only a vampire can get this result
    public void Validate(string where, bool alwaysVampire, List<string> errors)
    {
        List<string> problems = new List<string>();
        List<DialogueTerm> conditions = DialogueTerm.ParseConditions(condition, problems);
        List<DialogueTerm> effects = DialogueTerm.ParseEffects(effect, problems);
        if (conditions.Exists(c => c.name == "once")) problems.Add("'once' only works for a choice");
        if (effects.Exists(e => e.name == "sign") && !alwaysVampire && !conditions.Exists(c => c.name == "vampire" && !c.not))
            problems.Add("'sign' also needs the condition 'vampire'");
        if (lines.Count == 0) problems.Add("needs at least one line");
        foreach (ToolLine line in lines)
        {
            if (string.IsNullOrEmpty(line.text)) problems.Add("text is empty");
            else DialogueFile.CheckValues(line.text, problems);
        }
        DialogueFile.CheckValues(note ?? "", problems);
        errors.AddRange(problems.Select(p => $"{where}: {p}"));
    }

    // Problems that only show together with the characters and items
    public void CheckReferences(string where, Func<string, CharacterInfo> findCharacter, List<string> errors)
    {
        foreach (DialogueRow row in ToRows()) DialogueFile.CheckReferences(row, where, findCharacter, errors);
        foreach (DialogueTerm term in DialogueTerm.ParseConditions(condition, new List<string>()))
            DialogueFile.CheckReferences(term, where, errors);
    }
}

// In a resident's JSON: this resident answers a tool in their own way.
// Comes before the results of the tool itself.
[Serializable]
public class ToolReaction : ToolResult
{
    public string tool;                 // item id
}
