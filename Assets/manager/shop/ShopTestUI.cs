using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// The screen of the shop phase. Click a button or press its number. PackUI draws it in the look of the chosen UI pack.
public class ShopTestUI : MonoBehaviour
{
    public ShopManager shop;
    public ShopPlayer player;

    private readonly List<(string text, Action action)> options = new List<(string, Action)>();

    void Start()
    {
        PackBackground.Create(pack => pack.shopBackground);
    }

    void Update()
    {
        FillOptions();
        if (GameMenu.UsesInput()) return;
        if (shop.Screen != null)
        {
            if (Keyboard.current != null && Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                shop.CloseScreen();
                GameMenu.EscapeIsUsed();
            }
            else shop.Screen.Update();
            return;
        }
        for (int i = 0; i < options.Count; i++)
        {
            bool key = i < 9 && Keyboard.current != null && Keyboard.current[Key.Digit1 + i].wasPressedThisFrame;
            if (!key && !PackUI.IsClicked(OptionRect(i))) continue;
            options[i].action();
            FillOptions();
            return;
        }
    }

    private void FillOptions()
    {
        options.Clear();
        if (shop.Day.Phase == ShopPhase.Result)
        {
            if (shop.Day.IsCaught || shop.Day.IsBroke)
            {
                options.Add(("New game", shop.StartNewGame));
                options.Add(("Title screen", GameFlow.ShowTitle));
            }
            else if (shop.Day.Report.billsPaid) options.Add(("Go out for the night", shop.StartNight));
            else
            {
                options.Add(("Pay the bills", () => shop.Day.PayBills()));
                AddBorrowOption();
            }
        }
    }

    private void AddBorrowOption()
    {
        options.Add(($"Borrow 1000 (the bank lends {GameState.Current.CreditLeft} more)", () => GameState.Current.Borrow(1000)));
    }

    // Below the report
    private Rect OptionRect(int i) => new Rect(400, 436 + i * 50, 480, 44);

    void OnGUI()
    {
        ShopDay day = shop.Day;
        GameState game = GameState.Current;
        string status = $"Day {game.day}   {day.Phase}   Shop level {game.shopLevel}   Money {game.player.money}";
        if (day.Phase == ShopPhase.Open || day.Phase == ShopPhase.Closing)
            status += $"   Time {Mathf.CeilToInt(day.TimeLeft)}   Customers {day.CustomersInside}";
        PackUI.DrawBar(PackUI.StatusRect, $"{status}   Seed {game.seed}");
        GameMenu.DrawButton();

        if (day.Phase == ShopPhase.Result) DrawReport();
        else
        {
            if (day.Phase == ShopPhase.Prepare) DrawToDo();
            DrawBubbles();
            DrawRequests();
            DrawStaff();
            DrawInspection();
        }

        if (shop.Screen != null) shop.Screen.Draw();
        for (int i = 0; i < options.Count; i++) PackUI.DrawButton(OptionRect(i), i < 9 ? $"{i + 1}" : "", options[i].text);
        if (player.Nearby != null)
            PackUI.DrawBar(new Rect(440, 664, 400, 44), shop.Screen != null ? "E   Close" : $"E   {player.Nearby.GetPrompt(shop)}", TextAnchor.MiddleCenter);
    }

    private void DrawReport()
    {
        ShopReport r = shop.Day.Report;
        if (shop.Day.IsCaught)
        {
            PackUI.DrawPanel(new Rect(400, 130, 480, 290), UiPack.Current.panel, "Caught",
                $"The inspector saw {shop.Day.Inspection.Seen.name}. This time it is not a fine.\n\n" +
                "The organization takes your vampires away, and you with them.\n\nENDING: caught with vampire staff", 19);
            return;
        }
        List<string> lines = new List<string>
        {
            $"Income {r.income} ({r.itemsSold} items, {r.customersPaid} customers)",
            $"Goods -{r.stockCost}   Shop upgrade -{r.upgradeCost}   Rent -{r.rent}",
            $"Net {r.Net}\n",
            $"Too expensive: {r.tooExpensive}   Sold out: {r.soldOut}   Tired of waiting: {r.customersLostWaiting}"
        };
        if (r.inspectorFine > 0) lines.Add($"The inspector saw {shop.Day.Inspection.Seen.name}: fine -{r.inspectorFine}");
        if (r.needsMet > 0) lines.Add($"Vampires you made happy: {r.needsMet}");
        if (r.loansDue > 0) lines.Add($"Loans due -{r.loansDue}");
        if (!r.billsPaid) lines.Add(shop.Day.IsBroke ? "\nENDING: you are broke, the bank does not lend enough for the bills" : "\nNot enough money for the bills");
        PackUI.DrawPanel(new Rect(400, 130, 480, 290), UiPack.Current.panel, "Result", string.Join("\n", lines), 19);
    }

    // What is left to do before opening
    private void DrawToDo()
    {
        GameState game = GameState.Current;
        int filled = shop.Shelves.Count(s => s.Stock.count > 0);
        bool hasGoods = filled > 0 || ItemDatabase.GetItems<GoodsInfo>().Any(g => game.player.HeldCount(g.id) > 0);
        PackUI.DrawPanel(new Rect(20, 66, 255, 150), UiPack.Current.panel, "Before you open",
            $"{(hasGoods ? "[x]" : "[  ]")} Order goods at the computer\n" +
            $"{(filled == shop.Shelves.Count ? "[x]" : "[  ]")} Fill the shelves ({filled} of {shop.Shelves.Count})\n" +
            "[  ] Open at the green door", 15);
    }

    // What customers look for, and what they say about prices and empty shelves
    private void DrawBubbles()
    {
        foreach (ShopCustomer customer in shop.Customers)
        {
            Vector2 head = PackUI.PlaceOf(customer.transform.position + Vector3.up * 1.7f);
            float top = Mathf.Max(head.y - 34, 62);     // never over the status bar
            if (customer.Line != null)
                PackUI.DrawBar(new Rect(head.x - 95, top, 190, 34), customer.Line, TextAnchor.MiddleCenter);
            else if (customer.LookingFor != null)
                PackUI.DrawPicture(new Rect(head.x - 16, top, 32, 32), customer.LookingFor.Picture);
        }
    }

    private void DrawStaff()
    {
        List<CharacterInfo> staff = shop.GetStaff();
        if (staff.Count == 0) return;
        string text = string.Join("\n", staff.Select(s =>
            $"{s.name} (likes you {GameState.Current.GetCharacter(s).likeability}): {string.Join(", ", s.shopEffects.Select(e => e.type.Replace('_', ' ')))}"));
        PackUI.DrawPanel(new Rect(1000, 66, 260, 70 + 44 * staff.Count), UiPack.Current.panel, "Staff", text, 15);
    }

    // Above every vampire who can be hidden or asks for something
    private void DrawRequests()
    {
        foreach (ShopStaff staff in shop.Staff)
        {
            string request = staff.GetRequest();
            if (request == null) continue;
            Vector2 head = PackUI.PlaceOf(staff.transform.position + Vector3.up * 1.7f);
            // between the buttons, the inspector's message and the staff list, so nothing covers it
            float x = Mathf.Clamp(head.x - 110, 285, 770);
            float y = Mathf.Max(head.y - 34, 110);
            PackUI.DrawBar(new Rect(x, y, 220, 34), request, TextAnchor.MiddleCenter);
        }
    }

    private void DrawInspection()
    {
        Inspection inspection = shop.Day.Inspection;
        if (inspection == null || !inspection.IsActive) return;
        List<string> visible = shop.Staff.Where(s => !s.IsHidden).Select(s => s.Character.name).ToList();
        string text;
        if (inspection.Seen != null)
        {
            text = $"The inspector saw {inspection.Seen.name}! Fine {shop.Day.Report.inspectorFine}.";
            if (GameState.Current.timesVampiresSeen + 1 == GameDefaults.Current.inspector.timesUntilCaught) text += " Next time you are caught!";
        }
        else
        {
            text = inspection.Stage == InspectionStage.Announced ? $"An inspector comes in {Mathf.CeilToInt(inspection.SecondsLeft)} s. " : "The inspector is here. ";
            text += visible.Count == 0 ? "Nobody is left to hide." : $"Hide with E: {string.Join(", ", visible)}";
        }
        PackUI.DrawBar(new Rect(290, 62, 700, 44), text, TextAnchor.MiddleCenter);
    }
}
