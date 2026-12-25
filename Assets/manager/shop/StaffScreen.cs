using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The window where the player manages the vampires who work in the shop: which jobs they do.
// The jobs come from shopEffects in the character's JSON.
public class StaffScreen : ShopScreen
{
    private const float StaffRowHeight = 93;
    private const float ButtonWidth = 104;
    private static readonly Color Heart = new Color(0.85f, 0.35f, 0.45f);

    public StaffScreen(ShopManager shop) : base(shop) { }

    protected override string Title => "Staff";

    // One line, also for the list beside the shop
    public static string WhatTheyDo(ShopManager shop, CharacterInfo character)
    {
        ShopStaff staff = FindInShop(shop, character);
        return staff != null ? staff.Doing : "Helps without being seen";
    }

    private static ShopStaff FindInShop(ShopManager shop, CharacterInfo character) => shop.Staff.Find(s => s.Character == character);

    protected override void Build()
    {
        List<CharacterInfo> staff = shop.GetStaff();
        if (staff.Count == 0)
        {
            AddLabel(new Rect(Left, ListTop, Right - Left, 60),
                "Nobody works for you yet. At night, find a vampire who likes you and sign them with an ancient contract.", 17);
            return;
        }
        AddLabel(new Rect(Left, 164, Right - Left, 38),
            "Choose who does which job. You can change it at any time, they finish what they are doing first.", 13);
        AddList(staff, AddRow, StaffRowHeight);
    }

    private void AddRow(CharacterInfo character, float y)
    {
        CharacterState state = Game.GetCharacter(character);
        AddSprite(new Rect(Left, y + 2, 44, 84), CharacterSprites.Get(character, WalkPicture.StandingState(character), shop.CharacterPixelsPerUnit));

        List<string> jobs = character.shopEffects.Where(e => e.IsJob).Select(e => e.type).Distinct().ToList();
        float firstButton = Right - jobs.Count * ButtonWidth;
        float x = Left + 54, width = firstButton - x - 8;
        AddLabel(new Rect(x, y, width, 24), character.name, 17, TextAnchor.MiddleLeft, true);
        AddLabel(new Rect(x, y + 23, width, 18), WhatTheyDo(shop, character), 13);
        AddMeter(new Rect(x, y + 47, 70, 7), state.likeability / 100f, Heart);
        ShopStaff inShop = FindInShop(shop, character);
        string speed = inShop == null ? "" : $", speed x{inShop.Bonus:0.0#}";
        AddLabel(new Rect(x + 78, y + 41, width - 78, 18), $"Likes you {state.likeability}{speed}", 12);
        AddLabel(new Rect(x, y + 59, width, 30), GetNote(character), 12, TextAnchor.UpperLeft);

        for (int i = 0; i < jobs.Count; i++) AddJobButton(state, jobs[i], new Rect(firstButton + i * ButtonWidth, y + 26, ButtonWidth - 6, 36));
    }

    // What they ask for today, or else what they do besides the jobs on the buttons
    private string GetNote(CharacterInfo character)
    {
        StaffNeed need = shop.Day.NeedOf(character);
        if (need != null) return $"Asks for: {ItemDatabase.Get(need.itemId).name} (you have {Game.player.HeldCount(need.itemId)})";
        string text = string.Join(", ", character.shopEffects.Where(e => !e.IsJob).Select(e => e.Description));
        return text == "" ? "" : "Also: " + text;
    }

    private void AddJobButton(CharacterState state, string job, Rect rect)
    {
        bool on = state.DoesJob(job);
        string name = job == ShopEffect.Restock ? "Refill" : job == ShopEffect.Cashier ? "Serve" : job;
        AddButton(rect, $"{name}: {(on ? "on" : "off")}", () => state.SetJob(job, !on), true, on);
    }
}
