using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

// The screen of the night phase. PackUI draws it in the look of the chosen UI pack.
// Click a button or press its number. Click anywhere, Space or Enter to go on in a conversation.
public class NightTestUI : MonoBehaviour
{
    public NightManager manager;

    private readonly List<(string text, Action action)> options = new List<(string, Action)>();
    private bool showShop;                  // prepare: items instead of files
    private bool showTools;                 // conversation: tools instead of choices

    private NightShift Night => manager.Night;
    private static PlayerState Player => GameState.Current.player;
    private bool WaitsForClick => Night.Conversation != null && Night.Conversation.Choices.Count == 0;

    // ---- input ----

    void Start()
    {
        PackBackground.Create(pack => pack.nightBackground);
    }

    void Update()
    {
        FillOptions();
        if (GameMenu.UsesInput()) return;
        if (WaitsForClick)
        {
            if (PressedNext()) Night.Next();
            return;
        }
        for (int i = 0; i < options.Count; i++)
        {
            if (!PressedOption(i)) continue;
            options[i].action();
            FillOptions();
            return;
        }
    }

    private static bool PressedNext()
    {
        Keyboard keys = Keyboard.current;
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
            || keys != null && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame);
    }

    private bool PressedOption(int i)
    {
        if (i < 9 && Keyboard.current != null && Keyboard.current[Key.Digit1 + i].wasPressedThisFrame) return true;
        return PackUI.IsClicked(OptionRect(i));
    }

    // ---- what the player can do ----

    private void FillOptions()
    {
        options.Clear();
        List<ToolInfo> tools = Night.Conversation?.Tools;
        if (tools == null || tools.Count == 0) showTools = false;

        if (showTools) FillTools(tools);
        else if (Night.Conversation != null)
        {
            for (int i = 0; i < Night.Conversation.Choices.Count; i++)
            {
                int index = i;
                options.Add((Night.Conversation.TextOf(Night.Conversation.Choices[i]), () => Night.Choose(index)));
            }
            if (tools.Count > 0) options.Add(("(Open your bag.)", () => showTools = true));
        }
        else if (Night.KilledBy != null && Night.Phase == NightPhase.Investigate)
        {
            options.Add(("Try this visit again", Night.RetryVisit));
            options.Add(("Accept your death", Night.AcceptDeath));
        }
        else if (Night.Phase == NightPhase.Prepare && showShop) FillShop();
        else if (Night.Phase == NightPhase.Prepare)
        {
            options.Add(("Start visiting", Night.StartInvestigation));
            options.Add(("Buy items", () => showShop = true));
        }
        else if (Night.Phase == NightPhase.Investigate)
        {
            foreach (ResidentInfo r in Night.Tonight.Where(Night.CanVisit))
                options.Add(($"Visit {r.name}, {manager.AddressOf(r)}", () => Night.Visit(r)));
            options.Add(("Go home", Night.GoHome));
        }
        else
        {
            options.Add((Night.Ending == NightEnding.None ? "Next day" : "New game", manager.Continue));
            if (Night.Ending != NightEnding.None) options.Add(("Title screen", GameFlow.ShowTitle));
        }
    }

    private void FillTools(List<ToolInfo> tools)
    {
        foreach (ToolInfo tool in tools)
        {
            string text = string.IsNullOrEmpty(tool.useText) ? $"Use {tool.name}" : tool.useText;
            if (tool.usedUp) text += $" (you have {Player.HeldCount(tool.id)})";
            options.Add((text, () =>
            {
                showTools = false;
                Night.UseTool(tool);
            }));
        }
        options.Add(("(Close your bag.)", () => showTools = false));
    }

    private void FillShop()
    {
        options.Add(("Back to the files", () => showShop = false));
        foreach (string seller in Night.OpenSellers())
        {
            foreach (ItemInfo item in ItemDatabase.GetItemsFrom(seller))
            {
                string price = Player.IsSoldOut(item) ? "sold out" : Player.NextPrice(item).ToString();
                options.Add(($"{item.name}: {price}", () => Night.Buy(item)));
            }
        }
        foreach (SerumInfo serum in ItemDatabase.GetItems<SerumInfo>().Where(s => Player.HeldCount(s.id) > 0))
            options.Add(($"Take {serum.name} (you have {Player.HeldCount(serum.id)})", () => Player.TakeSerum(serum)));
    }

    // ---- drawing ----

    // On the right side. Two columns when there are many.
    private Rect OptionRect(int i)
    {
        const int perColumn = 9;
        float width = options.Count > perColumn ? 225 : 460;
        return new Rect(800 + i / perColumn * (width + 10), 66 + i % perColumn * 48, width, 44);
    }

    void OnGUI()
    {
        PackUI.DrawBar(PackUI.StatusRect, $"Day {GameState.Current.day}   {Night.Phase}   Money {Player.money}   Seed {GameState.Current.seed}");
        GameMenu.DrawButton();

        if (Night.Conversation != null) DrawConversation();
        else if (Night.Phase == NightPhase.Result) DrawPage("Result", ResultLines());
        else if (Night.KilledBy != null) DrawPage("The end", new List<string> { $"{Night.KilledBy.name} killed you." });
        else if (Night.Phase == NightPhase.Prepare && showShop) DrawPage("Items", ItemLines());
        else DrawFiles();

        for (int i = 0; i < options.Count; i++) PackUI.DrawButton(OptionRect(i), i < 9 ? $"{i + 1}" : "", options[i].text);
    }

    private static void DrawPage(string title, List<string> lines)
    {
        PackUI.DrawPanel(new Rect(20, 66, 760, 634), UiPack.Current.panel, title, string.Join("\n", lines), 18);
    }

    // One paper for each resident, in two columns
    private void DrawFiles()
    {
        int rows = Mathf.Max(2, (Night.Tonight.Count + 1) / 2);
        float height = (634 - 10 * (rows - 1)) / rows;
        for (int i = 0; i < Night.Tonight.Count; i++)
        {
            ResidentInfo r = Night.Tonight[i];
            Rect place = new Rect(20 + i % 2 * 385, 66 + i / 2 * (height + 10), 375, height);
            DrawFile(place, (r.isSpecial ? "★ " : "") + manager.AddressOf(r), FileLines(r));
        }
    }

    private static void DrawFile(Rect rect, string title, List<string> lines)
    {
        PackUI.DrawPanel(rect, UiPack.Current.file, title, string.Join("\n", lines), 17);
    }

    // "householdSize: 2" becomes "Household size: 2"
    private List<string> FileLines(ResidentInfo resident)
    {
        return Night.GetFile(resident).Select(line =>
        {
            int end = line.IndexOf(':');
            string field = Regex.Replace(line.Substring(0, end), "(?<=[a-z])[A-Z]", m => " " + m.Value.ToLower());
            return char.ToUpper(field[0]) + field.Substring(1) + line.Substring(end);
        }).ToList();
    }

    private void DrawConversation()
    {
        Conversation talk = Night.Conversation;
        ResidentInfo resident = (ResidentInfo)talk.Character;
        DrawPortrait(talk.Portrait, talk.PortraitState, new Rect(400, 66, 380, 434));

        List<string> file = FileLines(resident);
        file.Add($"\nLikeability: {GameState.Current.GetCharacter(resident).likeability}");
        DrawFile(new Rect(20, 66, 370, 434), "File", file);

        PackUI.DrawPanel(new Rect(20, 510, 1240, 190), UiPack.Current.dialogue, talk.SpeakerName, talk.Text + (WaitsForClick ? "   ▼" : ""), 22);
    }

    private static void DrawPortrait(CharacterInfo character, string state, Rect area)
    {
        if (!character.Images.Exists(i => i.state == state)) return;
        Sprite sprite = CharacterSprites.Get(character, state, 160);    // 160 = same as in the shop, sprites are shared
        if (sprite != null) PackUI.DrawSprite(area, sprite);
    }

    private List<string> ItemLines()
    {
        return Night.OpenSellers().SelectMany(ItemDatabase.GetItemsFrom)
            .Select(item => $"{item.name} (you have {Player.OwnedCount(item.id)}): {item.description}\n").ToList();
    }

    private List<string> ResultLines()
    {
        NightReport r = Night.Report;
        List<string> lines = new List<string>
        {
            $"Vampires turned in: {r.vampiresTurnedIn.Count}   {Names(r.vampiresTurnedIn)}",
            $"Humans turned in: {r.humansTurnedIn.Count}   {Names(r.humansTurnedIn)}",
            $"Vampires signed: {r.signed.Count}   {Names(r.signed)}\n",
            $"Salary {r.salary}   Bonus {r.bonus}   Fines -{r.fines}   Items -{r.itemCost}   Net {r.Net}\n"
        };
        switch (Night.Ending)
        {
            case NightEnding.Killed: lines.Add("ENDING: you were killed"); break;
            case NightEnding.Fired:  lines.Add("ENDING: you are fired, too many humans were turned in"); break;
            case NightEnding.Story:  lines.Add("ENDING: every strong vampire is gone or on your side (not written yet)"); break;
        }
        return lines;
    }

    private static string Names(List<ResidentInfo> residents) => string.Join(", ", residents.Select(r => r.name));
}
