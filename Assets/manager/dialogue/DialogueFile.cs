using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public enum DialogueType
{
    Line,       // someone speaks
    Choice,     // a button for the player
    Jump        // shows nothing, only moves to next
}

public class DialogueRow
{
    public int line;                    // line in the CSV file, for error messages
    public string block;
    public DialogueType type;
    public string speaker;              // folderName, "self" = the character this conversation belongs to, "player", or "" = narration
    public string state;
    public string text;
    public List<DialogueTerm> conditions;
    public List<DialogueTerm> effects;
    public string next;
}

// One conversation, read from one CSV file. The columns are explained in README.md.
public class DialogueFile
{
    public const string Self = "self";
    public const string Player = "player";
    public const string End = "end";
    public static readonly Regex Values = new Regex(@"\{(shown:)?(\w+)\}");     // {age} or {shown:age} inside text

    private static readonly string[] Columns = { "block", "type", "speaker", "state", "text", "condition", "effect", "next" };

    public string Id { get; }
    public List<DialogueRow> Rows { get; } = new List<DialogueRow>();
    private readonly Dictionary<string, int> blockStart = new Dictionary<string, int>();

    // Adds one message to errors for each problem. Do not use the file if there are any.
    public DialogueFile(string id, string csv, List<string> errors)
    {
        Id = id;
        List<CsvReader.Row> rows = CsvReader.Read(csv);
        if (rows.Count == 0)
        {
            errors.Add("file is empty");
            return;
        }
        // columns are found by name, so their order does not matter and extra columns are fine
        List<string> header = rows[0].cells.Select(c => c.Trim()).ToList();
        List<string> missing = Columns.Where(c => !header.Contains(c)).ToList();
        if (missing.Count > 0)
        {
            errors.Add("missing column: " + string.Join(", ", missing));
            return;
        }
        foreach (CsvReader.Row row in rows.Skip(1)) ReadRow(row, header, errors);
        CheckBlocks(errors);
    }

    public int StartOf(string block) => blockStart[block];

    private void ReadRow(CsvReader.Row row, List<string> header, List<string> errors)
    {
        string Cell(string column)
        {
            int i = header.IndexOf(column);
            return i < row.cells.Count ? row.cells[i].Trim() : "";
        }

        string block = Cell("block");
        if (block.StartsWith("#")) return;      // a note

        List<string> problems = new List<string>();
        string current = Rows.Count == 0 ? "" : Rows[Rows.Count - 1].block;
        if (block == "") block = current;
        if (block == "") problems.Add("the first row needs a block name");
        else if (block == End) problems.Add($"'{End}' can not be a block name");
        else if (block != current)
        {
            if (blockStart.ContainsKey(block)) problems.Add($"block '{block}' is used in two places");
            else blockStart.Add(block, Rows.Count);
        }

        DialogueRow result = new DialogueRow
        {
            line = row.line,
            block = block,
            speaker = Cell("speaker"),
            state = Cell("state"),
            text = Cell("text"),
            conditions = DialogueTerm.ParseConditions(Cell("condition"), problems),
            effects = DialogueTerm.ParseEffects(Cell("effect"), problems),
            next = Cell("next")
        };
        switch (Cell("type"))
        {
            case "line":   result.type = DialogueType.Line; break;
            case "choice": result.type = DialogueType.Choice; break;
            case "jump":   result.type = DialogueType.Jump; break;
            default: problems.Add($"unknown type '{Cell("type")}', use line, choice or jump"); break;
        }
        if (result.type != DialogueType.Jump && result.text == "") problems.Add("text is empty");
        if (result.type != DialogueType.Line && result.next == "") problems.Add("choice and jump need next");
        if (result.type != DialogueType.Choice && result.conditions.Exists(c => c.name == "once"))
            problems.Add("'once' only works for a choice");
        CheckValues(result.text, problems);

        // added even if it is wrong, so the checks after this do not report the same problem again
        Rows.Add(result);
        errors.AddRange(problems.Select(p => $"line {row.line}: {p}"));
    }

    // Looks for a misspelled {age} or {shown:age}
    public static void CheckValues(string text, List<string> errors)
    {
        foreach (Match m in Values.Matches(text))
        {
            string field = m.Groups[2].Value;
            if (field != "name" && !UpgradeInfo.FileFields.Contains(field)) errors.Add($"unknown value {m.Value} in text");
        }
    }

    // Makes sure the player can never get stuck
    private void CheckBlocks(List<string> errors)
    {
        if (Rows.Count == 0) errors.Add("there are no rows");
        foreach (DialogueRow row in Rows.Where(r => r.next != "" && r.next != End && !blockStart.ContainsKey(r.next)))
        {
            errors.Add($"line {row.line}: there is no block '{row.next}'");
        }
        foreach (IGrouping<string, DialogueRow> block in Rows.GroupBy(r => r.block))
        {
            List<DialogueRow> choices = block.Where(r => r.type == DialogueType.Choice).ToList();
            DialogueRow last = block.Last();
            if (choices.Count > 0)
            {
                if (block.SkipWhile(r => r.type != DialogueType.Choice).Any(r => r.type != DialogueType.Choice))
                    errors.Add($"block '{block.Key}': choices must come last");
                if (choices.All(c => c.conditions.Count > 0))
                    errors.Add($"block '{block.Key}': at least one choice must have no condition");
            }
            else if (last.next == "" || last.conditions.Count > 0)
            {
                errors.Add($"block '{block.Key}': the last row needs next and no condition");
            }
        }
    }

    // Problems that only show together with the characters and items
    public void CheckReferences(Func<string, CharacterInfo> findCharacter, List<string> errors)
    {
        foreach (DialogueRow row in Rows) CheckReferences(row, $"line {row.line}", findCharacter, errors);
    }

    public static void CheckReferences(DialogueRow row, string where, Func<string, CharacterInfo> findCharacter, List<string> errors)
    {
        if (row.speaker != "" && row.speaker != Self && row.speaker != Player)
        {
            CharacterInfo speaker = findCharacter(row.speaker);
            if (speaker == null)
                errors.Add($"{where}: there is no character '{row.speaker}'");
            else if (row.state != "" && !speaker.Images.Exists(i => i.state == row.state))
                errors.Add($"{where}: {row.speaker} has no image state '{row.state}'");
        }
        // nobody to show, so it is an animation
        else if (row.speaker != Self && row.state != "" && !AnimationData.Current.HasMoment(row.state))
            errors.Add($"{where}: there is no moment '{row.state}' in animations.json");
        foreach (DialogueTerm term in row.conditions.Concat(row.effects)) CheckReferences(term, where, errors);
    }

    public static void CheckReferences(DialogueTerm term, string where, List<string> errors)
    {
        if (term.UsesItem && ItemDatabase.Get(term.id) == null) errors.Add($"{where}: there is no item '{term.id}'");
    }
}
