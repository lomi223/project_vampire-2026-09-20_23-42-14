using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ConversationResult
{
    Left,
    Reported,       // the player called the organization
    Signed,         // the vampire joins the player
    Killed          // the player died
}

// Plays one DialogueFile. Knows nothing about the scene:
// show Text (and Choices), then call Next, Choose or UseTool, until IsOver.
public class Conversation
{
    public CharacterInfo Character { get; }                     // who the player talks to
    public DialogueRow Line { get; private set; }               // the line on screen
    public string Text { get; private set; } = "";
    public string SpeakerName { get; private set; } = "";       // "" = narration
    public List<DialogueRow> Choices { get; } = new List<DialogueRow>();    // empty = call Next
    public CharacterInfo Portrait { get; private set; }         // whose picture to show
    public string PortraitState { get; private set; } = "default";
    public bool IsOver { get; private set; }
    public ConversationResult Result { get; private set; } = ConversationResult.Left;

    private readonly DialogueFile file;
    private readonly GameState state;
    private readonly Func<string, CharacterInfo> findCharacter;
    private readonly HashSet<DialogueRow> picked = new HashSet<DialogueRow>();      // for "once"
    private int position;

    // tools
    private readonly HashSet<string> usedTools = new HashSet<string>();             // each one works once per visit
    private readonly Queue<DialogueRow> toolRows = new Queue<DialogueRow>();        // still to show, the first one is on screen
    private bool isFacingSomeone;                               // somebody spoke before these choices, so there is a person to use a tool on
    private ToolInfo tool;
    private ToolResult toolResult;
    private List<DialogueRow> closedJumps;

    public Conversation(DialogueFile file, GameState state, CharacterInfo character, Func<string, CharacterInfo> findCharacter)
    {
        this.file = file;
        this.state = state;
        this.findCharacter = findCharacter;
        Character = character;
        Portrait = character;
        Run();
    }

    // The player clicked past the line
    public void Next()
    {
        if (IsOver || Choices.Count > 0) return;
        if (toolRows.Count > 0) NextToolRow();
        else Finish(Line);
    }

    public void Choose(int index)
    {
        if (IsOver || index < 0 || index >= Choices.Count) return;
        DialogueRow choice = Choices[index];
        picked.Add(choice);
        Choices.Clear();
        Finish(choice);
    }

    public string TextOf(DialogueRow row)
    {
        return FillIn(row.text);
    }

    // Puts the values in for {age} and {shown:age}
    private string FillIn(string text)
    {
        return DialogueFile.Values.Replace(text, m =>
        {
            string field = m.Groups[2].Value;
            if (m.Groups[1].Success) return Character.GetShown(field) ?? "?";
            // the file must not tell what the player has not unlocked yet
            return state.player.FileShows(field) ? Character.GetRecord(field) ?? "?" : "?";
        });
    }

    // ---- tools ----

    // What the player can use now. Empty while nobody stands at the door.
    public List<ToolInfo> Tools
    {
        get
        {
            if (IsOver || Choices.Count == 0 || !isFacingSomeone) return new List<ToolInfo>();
            return ItemDatabase.GetItems<ToolInfo>()
                .Where(t => state.player.HeldCount(t.id) > 0 && !usedTools.Contains(t.id) && ResultOf(t) != null).ToList();
        }
    }

    // Shows what happens, and then goes back to the same choices
    public void UseTool(ToolInfo newTool)
    {
        if (!Tools.Contains(newTool)) return;
        tool = newTool;
        toolResult = ResultOf(tool);
        closedJumps = JumpsAboveChoices().Where(jump => !CanUse(jump)).ToList();
        usedTools.Add(tool.id);
        if (tool.usedUp) state.player.RemoveHeld(tool.id);
        Choices.Clear();
        foreach (DialogueRow row in toolResult.ToRows()) toolRows.Enqueue(row);
        Show(toolRows.Peek());
    }

    // The character's own reaction comes first. null = the tool does nothing here
    private ToolResult ResultOf(ToolInfo t)
    {
        IEnumerable<ToolResult> reactions = Character is ResidentInfo resident
            ? resident.toolReactions.Where(r => r.tool == t.id) : Enumerable.Empty<ToolResult>();
        return reactions.Concat(t.results).FirstOrDefault(r => r.IsTrue(state, Character));
    }

    private void NextToolRow()
    {
        DialogueRow row = toolRows.Dequeue();
        if (toolRows.Count > 0)
        {
            Show(toolRows.Peek());
            return;
        }
        state.GetCharacter(Character).AddToolUse(tool.id, FillIn(toolResult.note ?? ""));
        ApplyEffects(row);
        if (row.effects.Exists(e => e.EndsVisit)) IsOver = true;
        if (IsOver) return;
        // The tool may have opened a jump above the choices, e.g. "like<10" to the slammed door
        DialogueRow opened = closedJumps.Find(CanUse);
        if (opened != null) Finish(opened);
        else ShowChoices();
    }

    private IEnumerable<DialogueRow> JumpsAboveChoices()
    {
        return file.Rows.Take(position).Where(r => r.block == file.Rows[position].block && r.type == DialogueType.Jump);
    }

    // ---- moving through the rows ----

    private void Finish(DialogueRow row)
    {
        ApplyEffects(row);
        Move(row);
        Run();
    }

    private void Move(DialogueRow row)
    {
        if (row.next == DialogueFile.End) IsOver = true;
        else if (row.next != "") position = file.StartOf(row.next);
        else position++;
    }

    // Goes on until there is something to show
    private void Run()
    {
        for (int steps = 0; !IsOver; steps++)
        {
            // DialogueFile already checks that a block can not run out of rows
            if (steps > file.Rows.Count)
            {
                Debug.LogError($"[Error] {file.Id}.csv goes in a circle at line {file.Rows[position].line}");
                IsOver = true;
                return;
            }
            DialogueRow row = file.Rows[position];
            if (row.type == DialogueType.Choice)
            {
                isFacingSomeone = Line != null && Line.speaker != "" && Line.speaker != DialogueFile.Player;
                ShowChoices();
                return;
            }
            if (!CanUse(row))
            {
                position++;
            }
            else if (row.type == DialogueType.Jump)
            {
                ApplyEffects(row);
                Move(row);
            }
            else
            {
                Show(row);
                return;
            }
        }
    }

    // position is at the first choice
    private void ShowChoices()
    {
        string block = file.Rows[position].block;
        Choices.AddRange(file.Rows.Skip(position).TakeWhile(r => r.block == block).Where(CanUse));
    }

    private bool CanUse(DialogueRow row)
    {
        return row.conditions.All(c => c.name == "once" ? !picked.Contains(row) : c.IsTrue(state, Character));
    }

    private void Show(DialogueRow row)
    {
        Line = row;
        Text = TextOf(row);
        if (row.speaker == "" || row.speaker == DialogueFile.Player)
        {
            SpeakerName = row.speaker == "" ? "" : "You";
            return;
        }
        CharacterInfo speaker = row.speaker == DialogueFile.Self ? Character : findCharacter(row.speaker);
        if (speaker == null)
        {
            SpeakerName = row.speaker;
            return;
        }
        SpeakerName = speaker.name;
        if (row.state != "") PortraitState = row.state;
        else if (speaker != Portrait) PortraitState = "default";
        Portrait = speaker;
        // a shared conversation may use a picture that this character does not have
        if (!speaker.Images.Exists(i => i.state == PortraitState)) PortraitState = "default";
    }

    private void ApplyEffects(DialogueRow row)
    {
        foreach (DialogueTerm effect in row.effects)
        {
            switch (effect.name)
            {
                case "report":
                    Result = ConversationResult.Reported;
                    break;
                case "sign":
                    if (Character.isVampire) Result = ConversationResult.Signed;
                    else Debug.LogError($"[Error] {file.Id}.csv line {row.line}: {Character.folderName} is a human and can not be signed");
                    break;
                case "die":
                    Result = ConversationResult.Killed;
                    IsOver = true;
                    return;
                default:
                    effect.Apply(state, Character);
                    break;
            }
        }
    }
}
