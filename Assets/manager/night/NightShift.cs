using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum NightPhase
{
    Prepare,        // read the files, buy items
    Investigate,    // visit the residents
    Result          // show the report
}

public enum NightEnding
{
    None,
    Killed,
    Fired,          // turned in too many humans
    Story           // the day after the last strong vampire
}

public class NightReport
{
    public List<ResidentInfo> vampiresTurnedIn = new List<ResidentInfo>();
    public List<ResidentInfo> humansTurnedIn = new List<ResidentInfo>();
    public List<ResidentInfo> signed = new List<ResidentInfo>();
    public int itemCost;
    public int salary;
    public int bonus;           // for the vampires turned in
    public int fines;
    public int eventMoney;      // won or paid through the special event

    public int Net => salary + bonus + eventMoney - fines - itemCost;
}

// The rules of one night. Knows nothing about the scene, so it can be tested without Unity.
public class NightShift
{
    public const string BlackMarketFlag = "black_market_open";      // dialogue opens the black market with flag:black_market_open

    public NightPhase Phase { get; private set; } = NightPhase.Prepare;
    public NightEnding Ending { get; private set; }
    public NightReport Report { get; } = new NightReport();
    public List<ResidentInfo> Tonight { get; } = new List<ResidentInfo>();      // whose files the player has
    public Conversation Conversation { get; private set; }                      // null = not talking to anyone
    public ResidentInfo KilledBy { get; private set; }                          // not null = waiting for RetryVisit or AcceptDeath

    // For the UI, music and light
    public event Action<NightPhase> PhaseChanged;

    private readonly GameState state;
    private readonly List<ResidentInfo> residents;
    private readonly Func<string, CharacterInfo> findCharacter;
    private readonly List<ResidentInfo> normalResidents;        // in tonight's random order
    private readonly HashSet<ResidentInfo> visited = new HashSet<ResidentInfo>();
    private int extraVampires;                                  // files that a special event added
    private string beforeVisit;                                 // the game as JSON, to go back after a death

    private static NightDefaults Settings => GameDefaults.Current.night;

    public NightShift(GameState state, List<ResidentInfo> allResidents, Func<string, CharacterInfo> findCharacter)
    {
        this.state = state;
        this.findCharacter = findCharacter;
        residents = allResidents.OrderBy(r => r.folderName, StringComparer.Ordinal).ToList();
        normalResidents = residents.Where(r => !r.isSpecial).ToList();
        Shuffle(normalResidents, state.RandomFor(-1));          // customers use 1, 2, 3...
        Tonight.AddRange(residents.Where(r => r.isSpecial && CanAppear(r)));
        AddFiles();
    }

    // ---- files ----

    // Called again after an upgrade or an answer to an event, so new files are added and the old ones stay
    public void AddFiles()
    {
        foreach (ResidentInfo r in normalResidents.Where(r => r.isVampire))
        {
            if (extraVampires >= GameEvents.Sum("vampires")) break;
            if (Tonight.Contains(r) || !CanAppear(r) || !state.player.CanBeFound(r)) continue;
            Tonight.Add(r);
            extraVampires++;
        }
        int files = Math.Max(1, state.player.FilesPerNight + GameEvents.Sum("files")) + extraVampires;
        foreach (ResidentInfo r in normalResidents)
        {
            if (Tonight.Count(t => !t.isSpecial) >= files) return;
            if (Tonight.Contains(r) || !CanAppear(r)) continue;
            if (r.isVampire && !state.player.CanBeFound(r)) continue;   // would be impossible to find
            Tonight.Add(r);
        }
    }

    private bool CanAppear(ResidentInfo r)
    {
        return state.GetCharacter(r).fate == CharacterFate.Free
            && DialogueDatabase.Get(r.dialogueId) != null
            && DialogueTerm.ParseConditions(r.appearCondition, new List<string>()).All(c => c.IsTrue(state, r));
    }

    private static void Shuffle(List<ResidentInfo> list, System.Random random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int other = random.Next(i + 1);
            (list[i], list[other]) = (list[other], list[i]);
        }
    }

    // One text per field: what the file says, and what the player heard or saw at the door.
    // The player compares them, so a match and a mismatch look the same.
    public List<string> GetFile(ResidentInfo resident)
    {
        CharacterState known = state.GetCharacter(resident);
        List<string> lines = new List<string>();
        foreach (string field in new[] { "name" }.Concat(UpgradeInfo.FileFields))
        {
            string record = state.player.FileShows(field) ? resident.GetRecord(field) : "";
            string heard = known.heard.Contains(field) ? resident.GetShown(field) : "";
            if (record == "" && heard == "") continue;
            lines.Add($"{field}: {(record == "" ? "?" : record)}{(heard == "" ? "" : $"   (at the door: {heard})")}");
        }
        foreach (ToolUse use in known.toolUses.Where(u => !string.IsNullOrEmpty(u.note)))
            lines.Add($"{ItemDatabase.Get(use.tool)?.name ?? use.tool}: {use.note}");
        return lines;
    }

    // ---- prepare ----

    public List<string> OpenSellers()
    {
        List<string> sellers = new List<string> { "organization" };
        if (state.HasFlag(BlackMarketFlag)) sellers.Add("black_market");
        return sellers;
    }

    public bool Buy(ItemInfo item)
    {
        int price = state.player.NextPrice(item);
        if (Phase != NightPhase.Prepare || !OpenSellers().Contains(item.seller) || !state.player.Buy(item)) return false;
        Report.itemCost += price;
        AddFiles();
        return true;
    }

    public void StartInvestigation()
    {
        if (Phase == NightPhase.Prepare) SetPhase(NightPhase.Investigate);
    }

    // ---- investigate ----

    // A special event can limit it
    public int VisitsLeft => (int)GameEvents.Get("visit_limit", int.MaxValue / 2) - visited.Count;

    // Everybody can be visited once each night
    public bool CanVisit(ResidentInfo resident)
    {
        return Phase == NightPhase.Investigate && Conversation == null && KilledBy == null && VisitsLeft > 0
            && Tonight.Contains(resident) && !visited.Contains(resident);
    }

    public bool Visit(ResidentInfo resident)
    {
        if (!CanVisit(resident)) return false;
        beforeVisit = JsonUtility.ToJson(state);
        visited.Add(resident);
        CharacterState character = state.GetCharacter(resident);
        if (character.visits == 0) character.ChangeLikeability(state.player.Charm);     // the first impression
        character.ChangeLikeability(GameEvents.Sum("like"));
        character.visits++;
        Conversation = new Conversation(DialogueDatabase.Get(resident.dialogueId), state, resident, findCharacter);
        CheckVisitOver();
        return true;
    }

    // The player clicked past the line
    public void Next()
    {
        if (Conversation == null) return;
        Conversation.Next();
        CheckVisitOver();
    }

    public void Choose(int index)
    {
        if (Conversation == null) return;
        Conversation.Choose(index);
        CheckVisitOver();
    }

    public void UseTool(ToolInfo tool)
    {
        if (Conversation == null) return;
        Conversation.UseTool(tool);
        CheckVisitOver();
    }

    private void CheckVisitOver()
    {
        if (!Conversation.IsOver) return;
        ResidentInfo resident = (ResidentInfo)Conversation.Character;
        ConversationResult result = Conversation.Result;
        Conversation = null;
        CharacterState character = state.GetCharacter(resident);
        switch (result)
        {
            case ConversationResult.Reported:
                if (resident.isVampire)
                {
                    character.fate = CharacterFate.TurnedIn;
                    Report.vampiresTurnedIn.Add(resident);
                }
                else
                {
                    // the organization lets them go again, but they will not forget it
                    character.likeability = 0;
                    state.humansTurnedIn++;
                    Report.humansTurnedIn.Add(resident);
                }
                break;
            case ConversationResult.Signed:
                character.fate = CharacterFate.Signed;
                Report.signed.Add(resident);
                break;
            case ConversationResult.Killed:
                KilledBy = resident;
                if (!Settings.canRetryAfterDeath) AcceptDeath();
                break;
        }
    }

    // Everything is again as it was before the player knocked on the door
    public void RetryVisit()
    {
        if (KilledBy == null || Phase != NightPhase.Investigate || !Settings.canRetryAfterDeath) return;
        ResidentInfo resident = KilledBy;
        KilledBy = null;
        JsonUtility.FromJsonOverwrite(beforeVisit, state);
        visited.Remove(resident);
        Visit(resident);
    }

    public void AcceptDeath()
    {
        if (KilledBy == null || Phase != NightPhase.Investigate) return;
        Ending = NightEnding.Killed;
        SetPhase(NightPhase.Result);
    }

    // ---- result ----

    // The player decides when the night is over, nobody has to be visited
    public void GoHome()
    {
        if (Phase != NightPhase.Investigate || Conversation != null || KilledBy != null) return;
        Report.eventMoney = GameEvents.MoneyChange;       // the player already has it
        Report.salary = Mathf.RoundToInt(Settings.salaryPerNight * GameEvents.Factor("salary"));
        Report.bonus = Mathf.RoundToInt(state.player.BonusPerVampire * GameEvents.Factor("bonus")) * Report.vampiresTurnedIn.Count;
        Report.fines = Mathf.RoundToInt(Settings.finePerHuman * GameEvents.Factor("fine")) * Report.humansTurnedIn.Count;
        state.player.money += Report.salary + Report.bonus - Report.fines;     // can go below 0, then the bank has to help

        if (Settings.humansUntilFired > 0 && state.humansTurnedIn >= Settings.humansUntilFired) Ending = NightEnding.Fired;
        else if (state.finalDay > 0 && state.day >= state.finalDay) Ending = NightEnding.Story;

        int strongDone = residents.Count(r => r.isStrongVampire && state.GetCharacter(r).fate != CharacterFate.Free);
        if (state.finalDay == 0 && Settings.strongVampiresToEnd > 0 && strongDone >= Settings.strongVampiresToEnd)
            state.finalDay = state.day + 1;
        SetPhase(NightPhase.Result);
    }

    private void SetPhase(NightPhase phase)
    {
        Phase = phase;
        PhaseChanged?.Invoke(phase);
    }
}
