using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

// A page of the pause menu: everybody the player visited at night, and what happened to them.
// Shows only what the player already saw. If something does not match the file, the player has to notice it.
public class CaseBook
{
    private const int PerPage = 6;
    private static readonly Color Red = new Color(0.72f, 0.16f, 0.14f);
    private static readonly Color Green = new Color(0.16f, 0.45f, 0.27f);

    private readonly List<ResidentInfo> people = new List<ResidentInfo>();
    private CharacterManager characterManager;

    public int Page { get; set; }
    public int PageCount => Mathf.Max(1, (people.Count + PerPage - 1) / PerPage);

    // Call when the page is opened
    public void Refresh()
    {
        Page = 0;
        people.Clear();
        characterManager = Object.FindAnyObjectByType<CharacterManager>();
        if (characterManager == null) return;
        // the game also keeps people the player has not met yet
        people.AddRange(GameState.Current.characters.Where(c => c.visits > 0)
            .Select(c => characterManager.GetCharacter(c.id)).OfType<ResidentInfo>());
    }

    public void Draw(Rect area)
    {
        GameState game = GameState.Current;
        int signed = game.characters.Count(c => c.fate == CharacterFate.Signed);
        PackUI.DrawBar(new Rect(area.x, area.y, area.width, 40),
            $"Met {people.Count}   Vampires turned in {game.VampiresTurnedIn}   Signed {signed}   Humans turned in {game.humansTurnedIn}",
            TextAnchor.MiddleCenter);
        if (people.Count == 0)
        {
            PackUI.DrawPanel(new Rect(area.center.x - 240, area.center.y - 60, 480, 120), UiPack.Current.file,
                "No cases yet", "Go out at night and knock on a door. Everybody you visit gets a page here.", 18);
            return;
        }

        const float gap = 10;
        float width = (area.width - 2 * gap) / 3;
        float height = (area.height - 40 - 2 * gap) / 2;
        for (int i = 0; i < PerPage && Page * PerPage + i < people.Count; i++)
        {
            Rect place = new Rect(area.x + i % 3 * (width + gap), area.y + 40 + gap + i / 3 * (height + gap), width, height);
            DrawCase(place, people[Page * PerPage + i]);
        }
    }

    private void DrawCase(Rect rect, ResidentInfo resident)
    {
        CharacterState state = GameState.Current.GetCharacter(resident);
        PackUI.DrawPanel(rect, UiPack.Current.file, "", "", 16);

        Rect inside = PackUI.Inside(rect, UiPack.Current.file);
        Rect portrait = new Rect(inside.x, inside.y, 84, inside.height - 34);
        ImageInfo image = resident.Images.Find(i => i.state == "default") ?? resident.Images.FirstOrDefault();
        Sprite sprite = image == null ? null : CharacterSprites.Get(resident, image.state, 160);    // 160 = same as in the shop, sprites are shared
        if (sprite != null) PackUI.DrawSprite(portrait, sprite);

        Rect text = Rect.MinMaxRect(portrait.xMax + 12, inside.y, inside.xMax, portrait.yMax);
        string address = characterManager.households.Find(h => h.id == resident.householdId)?.address ?? "";
        PackUI.DrawLabel(new Rect(text.x, text.y, text.width, 26), resident.name, 19, UiPack.Current.file, true);
        PackUI.DrawLabel(new Rect(text.x, text.y + 26, text.width, 20), address, 14, UiPack.Current.file);
        string notes = string.Join("\n", state.heard.Select(field => $"{NameOf(field)}: {resident.GetShown(field)}"));
        float notesEnd = state.fate == CharacterFate.Free ? text.yMax : StampRect(rect).y - 12;     // the stamp is crooked
        PackUI.DrawLabel(Rect.MinMaxRect(text.x, text.y + 52, text.xMax, notesEnd),
            notes == "" ? "You learned nothing at the door." : "At the door\n" + notes, 14, UiPack.Current.file);

        string visits = state.visits == 1 ? "1 visit" : $"{state.visits} visits";
        PackUI.DrawLabel(new Rect(inside.x, inside.yMax - 28, 90, 24), visits, 14, UiPack.Current.file, false, TextAnchor.MiddleLeft);
        Rect likes = new Rect(text.x, inside.yMax - 20, text.width - 104, 8);
        PackUI.DrawMeter(likes, state.likeability / 100f, UiPack.Current.file);
        PackUI.DrawLabel(new Rect(likes.xMax + 8, inside.yMax - 28, 96, 24), $"Likes you {state.likeability}", 14, UiPack.Current.file, false, TextAnchor.MiddleLeft);

        if (state.fate == CharacterFate.TurnedIn) PackUI.DrawStamp(StampRect(rect), "TURNED IN", Red);
        else if (state.fate == CharacterFate.Signed) PackUI.DrawStamp(StampRect(rect), "SIGNED", Green);
    }

    // Between the notes and the last line
    private static Rect StampRect(Rect rect) => new Rect(rect.xMax - 172, rect.yMax - 82, 150, 32);

    // "householdSize" becomes "Household size"
    private static string NameOf(string field)
    {
        string words = Regex.Replace(field, "[A-Z]", m => " " + m.Value.ToLower());
        return char.ToUpper(words[0]) + words.Substring(1);
    }
}
