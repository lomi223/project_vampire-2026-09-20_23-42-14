using System;
using System.Collections.Generic;
using UnityEngine;

// Main class of the windows that open when the player uses furniture.
// Build describes the whole window every frame. ShopTestUI calls Update and Draw.
public abstract class ShopScreen
{
    private class ScreenButton
    {
        public Rect rect;
        public string text;
        public Action action;
        public bool enabled, selected, repeats;
    }

    // All places are on a 1280 x 720 screen, see PackUI
    private static readonly Rect Area = new Rect(290, 112, 700, 540);
    protected const float Left = 318;
    protected const float Right = 962;
    protected const float ListTop = 210;
    protected const float RowHeight = 62;
    private const int RowsPerPage = 6;

    protected readonly ShopManager shop;
    protected static GameState Game => GameState.Current;

    private readonly List<ScreenButton> buttons = new List<ScreenButton>();
    private readonly List<Action> drawings = new List<Action>();
    private int page;

    protected ShopScreen(ShopManager shop)
    {
        this.shop = shop;
    }

    protected abstract string Title { get; }
    protected abstract void Build();

    public void Update()
    {
        Rebuild();
        foreach (ScreenButton b in buttons)
        {
            if (!b.enabled || !(b.repeats ? PackUI.IsClickedOrHeld(b.rect) : PackUI.IsClicked(b.rect))) continue;
            b.action();
            Rebuild();
            return;
        }
    }

    private void Rebuild()
    {
        buttons.Clear();
        drawings.Clear();
        AddButton(new Rect(Right - 70, 128, 70, 30), "Close", shop.CloseScreen);
        Build();
    }

    // Call in OnGUI
    public void Draw()
    {
        PackUI.DrawPanel(Area, UiPack.Current.panel, Title, "", 19);
        foreach (Action drawing in drawings) drawing();
        foreach (ScreenButton b in buttons) PackUI.DrawSmallButton(b.rect, b.text, b.enabled, b.selected);
    }

    // ---- for Build ----

    // repeats = goes on while the mouse button stays down
    protected void AddButton(Rect rect, string text, Action action, bool enabled = true, bool selected = false, bool repeats = false)
    {
        buttons.Add(new ScreenButton { rect = rect, text = text, action = action, enabled = enabled, selected = selected, repeats = repeats });
    }

    protected void AddLabel(Rect rect, string text, int fontSize = 15, TextAnchor place = TextAnchor.MiddleLeft, bool isTitle = false)
    {
        drawings.Add(() => PackUI.DrawLabel(rect, text, fontSize, UiPack.Current.panel, isTitle, place));
    }

    protected void AddPicture(Rect rect, Texture2D picture)
    {
        drawings.Add(() => PackUI.DrawPicture(rect, picture));
    }

    protected void AddSprite(Rect rect, Sprite sprite)
    {
        if (sprite != null) drawings.Add(() => PackUI.DrawSprite(rect, sprite));
    }

    protected void AddMeter(Rect rect, float part, Color color)
    {
        drawings.Add(() => PackUI.DrawMeter(rect, part, UiPack.Current.panel, color));
    }

    // Calls addRow(item, y) for the items of the current page, and adds buttons if there are more pages
    // Higher rows = fewer of them on a page
    protected void AddList<T>(List<T> items, Action<T, float> addRow, float rowHeight = RowHeight)
    {
        int rows = Mathf.Max(1, Mathf.FloorToInt(RowsPerPage * RowHeight / rowHeight));
        int pages = Mathf.Max(1, (items.Count + rows - 1) / rows);
        page = Mathf.Clamp(page, 0, pages - 1);
        for (int i = 0; i < rows && page * rows + i < items.Count; i++)
        {
            addRow(items[page * rows + i], ListTop + i * rowHeight);
        }
        if (pages == 1) return;
        float y = ListTop + RowsPerPage * RowHeight + 8;
        AddButton(new Rect(Left, y, 90, 30), "Previous", () => page--, page > 0);
        AddLabel(new Rect(Left + 100, y, 120, 30), $"Page {page + 1} of {pages}", 15, TextAnchor.MiddleCenter);
        AddButton(new Rect(Left + 230, y, 90, 30), "Next", () => page++, page < pages - 1);
    }

    protected void ShowFirstPage()
    {
        page = 0;
    }
}
