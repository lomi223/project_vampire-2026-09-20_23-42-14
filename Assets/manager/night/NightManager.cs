using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Connects the rules (NightShift) with the scene.
[DefaultExecutionOrder(100)]        // Start runs after CharacterManager has loaded the characters
public class NightManager : MonoBehaviour
{
    [SerializeField] private CharacterManager characterManager;

    public NightShift Night { get; private set; }

    void Start()
    {
        CheckData();
        StartNight();
    }

    public string AddressOf(ResidentInfo resident)
    {
        return characterManager.households.Find(h => h.id == resident.householdId)?.address ?? "";
    }

    // After the result: the next shop day, or a new game after an ending
    public void Continue()
    {
        if (Night.Phase != NightPhase.Result) return;
        if (Night.Ending == NightEnding.None) GameFlow.StartNextDay();
        else GameFlow.StartNewGame();
    }

    private void StartNight()
    {
        SaveGames.SceneStarted(GameFlow.NightScene, GameState.Current);     // first, before anything changes the game
        GameEvents.Start(GameFlow.NightScene, GameState.Current);
        Night = new NightShift(GameState.Current, characterManager.GetCharacters<ResidentInfo>(), characterManager.GetCharacter);
        Night.PhaseChanged += phase =>
        {
            if (Night.Ending != NightEnding.None) SaveGames.GameEnded();
        };
        EventView.Create(GameFlow.NightScene, () => Night.Conversation != null, Night.AddFiles);
    }

    // Problems that only show when characters, dialogue and items are all loaded
    private void CheckData()
    {
        List<ResidentInfo> residents = characterManager.GetCharacters<ResidentInfo>();
        if (!residents.Any(r => !r.isSpecial)) Debug.LogError("[Error] There are no normal residents in StreamingAssets/Ch");
        foreach (IGrouping<string, ResidentInfo> group in residents.GroupBy(r => r.dialogueId))
        {
            DialogueFile file = DialogueDatabase.Get(group.Key);
            if (file == null)
            {
                Debug.LogError($"[Error] Dialogue/{group.Key}.csv is missing or has errors, so these residents never appear: "
                    + string.Join(", ", group.Select(r => r.folderName)));
                continue;
            }
            List<string> errors = new List<string>();
            file.CheckReferences(characterManager.GetCharacter, errors);
            foreach (string error in errors) Debug.LogError($"[Error] {error} in: Dialogue/{group.Key}.csv");
        }
        CheckTools(residents);
    }

    private void CheckTools(List<ResidentInfo> residents)
    {
        foreach (ToolInfo tool in ItemDatabase.GetItems<ToolInfo>())
        {
            List<string> errors = new List<string>();
            for (int i = 0; i < tool.results.Count; i++)
                tool.results[i].CheckReferences($"result {i + 1}", characterManager.GetCharacter, errors);
            foreach (string error in errors) Debug.LogError($"[Error] {error} in the item '{tool.id}'");
        }
        foreach (ResidentInfo resident in residents)
        {
            List<string> errors = new List<string>();
            foreach (ToolReaction reaction in resident.toolReactions)
            {
                string where = $"toolReaction '{reaction.tool}'";
                if (!(ItemDatabase.Get(reaction.tool) is ToolInfo)) errors.Add($"{where}: there is no tool with this id");
                reaction.CheckReferences(where, characterManager.GetCharacter, errors);
            }
            foreach (string error in errors) Debug.LogError($"[Error] {error} in: Ch/{resident.folderName}");
        }
    }
}
