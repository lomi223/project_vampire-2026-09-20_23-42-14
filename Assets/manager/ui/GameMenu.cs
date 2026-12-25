using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// The title screen, the pause menu and the title cards, over every scene. Creates itself, so it is in no scene.
// Texts and buttons come from StreamingAssets/Json/menu.json.
//
// A screen that reads the mouse or keyboard:
//   Update: if (GameMenu.UsesInput()) return;
//   OnGUI:  GameMenu.DrawButton();
//   If it uses Esc itself (e.g. to close a window): GameMenu.EscapeIsUsed();
[DefaultExecutionOrder(1000)]       // after every other screen, so they can say that they used Esc
public class GameMenu : MonoBehaviour
{
    private enum Page { Main, CaseBook, Settings, Controls, Save, Load, Question }

    private const float FadeSeconds = 0.15f;
    private const float CardFadeSeconds = 0.7f;

    private static readonly Rect ButtonRect = new Rect(1050, 14, 210, 40);
    private static readonly Rect LargeArea = new Rect(60, 70, 1160, 560);
    private static readonly Rect SavesPanel = new Rect(300, 50, 680, 620);
    private static readonly Rect VolumeRect = new Rect(640, 190, 260, 24);

    private static GameMenu menu;
    private static int escapeUsedFrame;

    private readonly List<(Rect rect, string key, string text, Action action)> buttons = new List<(Rect, string, string, Action)>();
    private readonly CaseBook caseBook = new CaseBook();
    private bool isOpen;
    private Page page;
    private float openedAt;
    private float timeScaleBefore;
    private bool draggingVolume;
    private bool onTitle;               // the title screen is this menu, always open, in an empty scene
    private SaveFile latest;            // for "Continue" on the title screen
    private Rect mainPanel;

    // save and load pages
    private List<SaveSlot> slots = new List<SaveSlot>();
    private string saveMessage;

    // question page
    private string questionTitle, questionText, questionYes;
    private Action questionAction;
    private Page questionBack;

    private TitleCard card;             // null = no title card on the screen
    private int cardDay;
    private float cardSecondsLeft;      // below 0 = fading out

    // ---- for the other screens ----

    // The game stands still
    public static bool IsOpen => menu != null && menu.isOpen;

    // True = this click or key is not for the screens below
    public static bool UsesInput() => IsInFront() || EventView.IsOpen;

    // Only the menu, the title card and the menu button
    public static bool IsInFront()
    {
        return menu != null && (menu.isOpen || menu.IsCardWaiting || PackUI.IsClicked(ButtonRect));
    }

    // Call in the frame in which Esc did something else, so it does not also open the menu
    public static void EscapeIsUsed()
    {
        escapeUsedFrame = Time.frameCount;
    }

    public static void DrawButton()
    {
        PackUI.DrawButton(ButtonRect, "", "Menu (Esc)");
    }

    // ---- start ----

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        escapeUsedFrame = -1;
        menu = new GameObject("GameMenu").AddComponent<GameMenu>();
        DontDestroyOnLoad(menu.gameObject);
        GameSettings.Apply();
        menu.SceneStarted(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (isOpen) Close();        // the game must not stay frozen
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneStarted(scene.name);
    }

    private void SceneStarted(string scene)
    {
        timeScaleBefore = 1;        // the last scene may have stopped the time, e.g. for a conversation in the shop
        if (isOpen) Close();        // the menu stays open until the new scene is there
        onTitle = scene == GameFlow.TitleScene;
        if (onTitle)
        {
            PackBackground.Create(pack => pack.nightBackground);
            Open();
        }
        else ShowCard(scene);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !isOpen && GameSettings.PauseInBackground) Open();
    }

    // ---- open and close ----

    private void Open()
    {
        isOpen = true;
        openedAt = Time.unscaledTime;
        timeScaleBefore = Time.timeScale;
        Time.timeScale = 0;
        AudioListener.pause = true;
        card = null;
        GoTo(Page.Main);
    }

    private void Close()
    {
        isOpen = false;
        draggingVolume = false;
        Time.timeScale = timeScaleBefore;
        AudioListener.pause = false;
        PlayerPrefs.Save();
    }

    private void GoTo(Page next)
    {
        page = next;
        draggingVolume = false;
        saveMessage = null;
        if (page == Page.CaseBook) caseBook.Refresh();
        if (page == Page.Main && onTitle) latest = SaveGames.GetLatest();
        if (page == Page.Save || page == Page.Load) slots = SaveGames.GetSlots(page == Page.Load);
        FillButtons();
    }

    // The safe answer comes first. Go back and Esc lead to the page that asked.
    private void Ask(string title, string text, string yes, Action action)
    {
        questionTitle = title;
        questionText = text;
        questionYes = yes;
        questionAction = action;
        questionBack = page;
        GoTo(Page.Question);
    }

    private void Save(SaveSlot slot)
    {
        string problem = SaveGames.Save(slot.name);
        GoTo(Page.Save);
        saveMessage = problem == null ? $"Saved in {slot.title.ToLower()}." : $"Could not save: {problem}";
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- input ----

    void Update()
    {
        Keyboard keys = Keyboard.current;
        bool escape = keys != null && keys.escapeKey.wasPressedThisFrame && escapeUsedFrame != Time.frameCount;
        if (keys != null && keys.pKey.wasPressedThisFrame) UiPack.SwitchToNext();

        if (!isOpen)
        {
            if (escape || PackUI.IsClicked(ButtonRect)) Open();
            else if (card != null) UpdateCard();
            return;
        }
        if (escape)
        {
            if (page == Page.Question) GoTo(questionBack);
            else if (page != Page.Main) GoTo(Page.Main);
            else if (!onTitle) Close();
            return;
        }
        if (page == Page.Settings) UpdateVolume();

        FillButtons();
        for (int i = 0; i < buttons.Count; i++)
        {
            bool key = i < 9 && buttons[i].key != "" && keys != null && keys[Key.Digit1 + i].wasPressedThisFrame;
            if (!key && !PackUI.IsClicked(buttons[i].rect)) continue;
            buttons[i].action();
            if (isOpen) FillButtons();
            return;
        }
    }

    // Click or drag
    private void UpdateVolume()
    {
        if (PackUI.IsClicked(VolumeRect)) draggingVolume = true;
        if (Mouse.current == null || !Mouse.current.leftButton.isPressed) draggingVolume = false;
        if (draggingVolume) GameSettings.Volume = Mathf.RoundToInt((PackUI.MousePlace.x - VolumeRect.x) / VolumeRect.width * 20) * 5;
    }

    private static bool PressedAnything()
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
            || Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
    }

    // ---- what the player can do ----

    private void FillButtons()
    {
        buttons.Clear();
        switch (page)
        {
            case Page.Main:
                PlaceMainButtons((onTitle ? MenuData.Current.titleButtons : MenuData.Current.buttons)
                    .Select(GetMainButton).Where(b => b.action != null).ToList());
                break;
            case Page.Save:
            case Page.Load:
                for (int i = 0; i < slots.Count; i++)
                {
                    SaveSlot slot = slots[i];
                    if (page == Page.Save) Add(SlotRect(i), TextOf(slot), () => ChooseToSave(slot));
                    else if (slot.file != null) Add(SlotRect(i), TextOf(slot), () => ChooseToLoad(slot));
                }
                Add(new Rect(510, 612, 260, 44), "Back", () => GoTo(Page.Main));
                break;
            case Page.CaseBook:
                Add(new Rect(540, 645, 200, 44), "Back", () => GoTo(Page.Main));
                if (caseBook.Page > 0) Add(new Rect(330, 645, 200, 44), "Earlier cases", () => caseBook.Page--);
                if (caseBook.Page < caseBook.PageCount - 1) Add(new Rect(750, 645, 200, 44), "More cases", () => caseBook.Page++);
                break;
            case Page.Settings:
                Add(new Rect(640, 235, 260, 42), GameSettings.FullScreen ? "On" : "Off", () => GameSettings.FullScreen = !GameSettings.FullScreen);
                Add(new Rect(640, 289, 260, 42), UiPack.Current.name, UiPack.SwitchToNext);
                Add(new Rect(640, 343, 260, 42), GameSettings.PauseInBackground ? "On" : "Off", () => GameSettings.PauseInBackground = !GameSettings.PauseInBackground);
                Add(new Rect(380, 505, 255, 44), "Default settings", GameSettings.Reset);
                Add(new Rect(645, 505, 255, 44), "Back", () => GoTo(Page.Main));
                break;
            case Page.Controls:
                Add(new Rect(510, 555, 260, 44), "Back", () => GoTo(Page.Main));
                break;
            case Page.Question:
                Add(new Rect(430, 400, 205, 46), "Go back", () => GoTo(questionBack));
                Add(new Rect(645, 400, 205, 46), questionYes, questionAction);
                break;
        }
    }

    private void Add(Rect rect, string text, Action action)
    {
        buttons.Add((rect, (buttons.Count + 1).ToString(), text, action));
    }

    // The names from menu.json. No action = there is nothing to do right now, so the button is hidden.
    private (string text, Action action) GetMainButton(string name)
    {
        switch (name)
        {
            case "continue":
                if (!onTitle) return ("Continue", Close);
                if (latest == null) return ("", null);
                return ($"Continue: {latest.Place}, money {latest.state.player.money}", () => GameFlow.LoadGame(latest));
            case "save":     return ("Save game", SaveGames.CanSave ? () => GoTo(Page.Save) : (Action)null);
            case "load":     return ("Load game", () => GoTo(Page.Load));
            case "casebook": return ("Case book", () => GoTo(Page.CaseBook));
            case "settings": return ("Settings", () => GoTo(Page.Settings));
            case "controls": return ("Controls", () => GoTo(Page.Controls));
            case "newgame":
                if (onTitle) return ("New game", GameFlow.StartNewGame);
                return ("New game", () => Ask("Start again?", SaveGames.WhatIsKept(), "Start again", GameFlow.StartNewGame));
            case "title":    return ("Title screen", () => Ask("Leave this game?", SaveGames.WhatIsKept(), "Title screen", GameFlow.ShowTitle));
            case "quit":
                if (onTitle) return ("Quit", Quit);
                return ("Quit", () => Ask("Quit?", SaveGames.WhatIsKept(), "Quit", Quit));
            default:         return ("", null);     // MenuData has reported it
        }
    }

    // The panel is as high as its buttons need. Many buttons move closer together.
    private void PlaceMainButtons(List<(string text, Action action)> list)
    {
        float top = onTitle ? 250 : 50;
        float above = onTitle ? 34 : 125;       // space for the title in the panel
        const float below = 24;
        float row = Mathf.Min(60, (690 - top - above - below) / Mathf.Max(1, list.Count));
        mainPanel = new Rect(420, top, 440, above + row * list.Count + below);
        for (int i = 0; i < list.Count; i++)
            Add(new Rect(mainPanel.x + 40, mainPanel.y + above + i * row, mainPanel.width - 80, row - 10), list[i].text, list[i].action);
    }

    // ---- save and load ----

    private Rect SlotRect(int i)
    {
        float row = Mathf.Min(56, 400f / Mathf.Max(1, slots.Count));
        return new Rect(SavesPanel.x + 40, 200 + i * row, SavesPanel.width - 80, row - 8);
    }

    private static string TextOf(SaveSlot slot)
    {
        if (slot.problem != null) return $"{slot.title}: can not be read";
        if (slot.file == null) return $"{slot.title}: empty";
        return $"{slot.title}: {slot.file.Place}, money {slot.file.state.player.money}   ({slot.file.LocalTime})";
    }

    private void ChooseToSave(SaveSlot slot)
    {
        if (slot.IsEmpty) Save(slot);
        else Ask($"Replace {slot.title.ToLower()}?", TextOf(slot), "Replace", () => Save(slot));
    }

    private void ChooseToLoad(SaveSlot slot)
    {
        if (onTitle || !SaveGames.CanSave) GameFlow.LoadGame(slot.file);
        else Ask($"Load {slot.title.ToLower()}?", SaveGames.WhatIsKept(), "Load", () => GameFlow.LoadGame(slot.file));
    }

    // ---- drawing ----

    void OnGUI()
    {
        GUI.depth = -100;       // in front of the other screens
        if (isOpen) DrawMenu();
        else if (card != null) DrawCard();
    }

    private void DrawMenu()
    {
        float shown = Mathf.Clamp01((Time.unscaledTime - openedAt) / FadeSeconds);
        // the case book fills the screen, so almost nothing behind it may show through
        float darkness = page == Page.CaseBook ? 0.97f : onTitle ? 0.45f : 0.78f;
        PackUI.DrawShade(new Color(0.02f, 0.01f, 0.05f, darkness * shown));
        GUI.color = new Color(1, 1, 1, shown);
        switch (page)
        {
            case Page.Main:
                if (onTitle)
                {
                    PackUI.DrawLabel(new Rect(90, 70, 1100, 100), MenuData.Current.title, 68, UiPack.Current.panel, true, TextAnchor.MiddleCenter);
                    PackUI.DrawLabel(new Rect(190, 172, 900, 40), MenuData.Current.subtitle, 22, UiPack.Current.panel, false, TextAnchor.MiddleCenter);
                    PackUI.DrawPanel(mainPanel, UiPack.Current.panel, "", "", 18);
                    break;
                }
                DrawTitlePanel(mainPanel, "Paused");
                PackUI.DrawLabel(new Rect(mainPanel.x + 40, mainPanel.y + 78, mainPanel.width - 80, 30), Summary(), 16,
                    UiPack.Current.panel, false, TextAnchor.MiddleCenter);
                break;
            case Page.Save:
            case Page.Load:
                DrawSaves();
                break;
            case Page.CaseBook:
                PackUI.DrawLabel(new Rect(340, 16, 600, 46), "Case book", 30, UiPack.Current.panel, true, TextAnchor.MiddleCenter);
                caseBook.Draw(LargeArea);
                break;
            case Page.Settings:
                DrawSettings();
                break;
            case Page.Controls:
                DrawControls();
                break;
            case Page.Question:
                DrawQuestion(questionTitle, questionText);
                break;
        }
        foreach ((Rect rect, string key, string text, Action action) b in buttons) PackUI.DrawButton(b.rect, b.key, b.text);
        GUI.color = Color.white;
    }

    private static string Summary()
    {
        string place = SceneManager.GetActiveScene().name;
        return $"Day {GameState.Current.day}   {place}   Money {GameState.Current.player.money}";
    }

    private static void DrawTitlePanel(Rect rect, string title)
    {
        PackUI.DrawPanel(rect, UiPack.Current.panel, "", "", 18);
        PackUI.DrawLabel(new Rect(rect.x + 30, rect.y + 24, rect.width - 60, 48), title, 32, UiPack.Current.panel, true, TextAnchor.MiddleCenter);
    }

    private static void DrawQuestion(string title, string text)
    {
        Rect rect = new Rect(400, 230, 480, 240);
        DrawTitlePanel(rect, title);
        PackUI.DrawLabel(new Rect(rect.x + 40, rect.y + 80, rect.width - 80, 76), text, 18, UiPack.Current.panel, false, TextAnchor.MiddleCenter);
    }

    private void DrawSaves()
    {
        DrawTitlePanel(SavesPanel, page == Page.Save ? "Save game" : "Load game");
        string text = saveMessage;
        if (text == null && page == Page.Save) text = $"Saves the start of {SaveGames.StartPlace}. What you did after that is not in the save.";
        if (text == null) text = "The game saves itself at the start of every day and night.";
        PackUI.DrawLabel(new Rect(SavesPanel.x + 40, 126, SavesPanel.width - 80, 56), text, 17, UiPack.Current.panel, false, TextAnchor.MiddleCenter);
        if (page == Page.Save) return;
        // the others are buttons
        for (int i = 0; i < slots.Count; i++)
        {
            Rect rect = SlotRect(i);
            if (slots[i].file == null)
                PackUI.DrawLabel(new Rect(rect.x + 20, rect.y, rect.width - 40, rect.height), TextOf(slots[i]), 16, UiPack.Current.panel, false, TextAnchor.MiddleLeft);
        }
    }

    private static void DrawSettings()
    {
        DrawTitlePanel(new Rect(340, 90, 600, 490), "Settings");
        DrawSettingName(190 - 9, "Volume");
        PackUI.DrawMeter(VolumeRect, GameSettings.Volume / 100f, UiPack.Current.panel);
        PackUI.DrawLabel(new Rect(VolumeRect.x, VolumeRect.y - 26, VolumeRect.width, 24), $"{GameSettings.Volume}", 15, UiPack.Current.panel, false, TextAnchor.MiddleRight);
        DrawSettingName(235, "Full screen");
        DrawSettingName(289, "Look");
        DrawSettingName(343, "Pause in the background");
        string note = "Pause in the background: the game pauses when you switch to another window.";
        if (Application.isEditor) note += "\nFull screen only works in a finished build, not in the Unity editor.";
        PackUI.DrawLabel(new Rect(380, 402, 520, 90), note, 15, UiPack.Current.panel);
    }

    private static void DrawSettingName(float y, string text)
    {
        PackUI.DrawLabel(new Rect(380, y, 250, 42), text, 18, UiPack.Current.panel, false, TextAnchor.MiddleLeft);
    }

    private static void DrawControls()
    {
        DrawTitlePanel(new Rect(340, 90, 600, 530), "Controls");
        List<ControlHint> hints = MenuData.Current.controls;
        float height = Mathf.Min(46, 370f / Mathf.Max(1, hints.Count));
        for (int i = 0; i < hints.Count; i++)
        {
            float y = 175 + i * height;
            PackUI.DrawLabel(new Rect(380, y, 200, height), hints[i].keys, 18, UiPack.Current.panel, true, TextAnchor.MiddleLeft);
            PackUI.DrawLabel(new Rect(590, y, 310, height), hints[i].action, 17, UiPack.Current.panel, false, TextAnchor.MiddleLeft);
        }
    }

    // ---- title cards ----

    // Until it fades out, clicks and keys only skip the card
    private bool IsCardWaiting => card != null && cardSecondsLeft > 0;

    private void UpdateCard()
    {
        if (IsCardWaiting && PressedAnything()) cardSecondsLeft = 0;
        // a slow frame while the scene loads must not use up the card
        cardSecondsLeft -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        if (cardSecondsLeft <= -CardFadeSeconds) card = null;
    }

    private void ShowCard(string scene)
    {
        cardDay = GameState.Current.day;
        card = MenuData.Current.GetTitleCard(scene, cardDay);
        cardSecondsLeft = MenuData.Current.titleCardSeconds;
    }

    private void DrawCard()
    {
        float faded = Mathf.Clamp01(-cardSecondsLeft / CardFadeSeconds);
        PackUI.DrawShade(new Color(0.02f, 0.01f, 0.05f, 1 - faded));
        GUI.color = new Color(1, 1, 1, 1 - faded);
        PackUI.DrawLabel(new Rect(140, 250, 1000, 100), card.title.Replace("{day}", cardDay.ToString()), 64, UiPack.Current.panel, true, TextAnchor.MiddleCenter);
        PackUI.DrawLabel(new Rect(190, 365, 900, 60), card.text.Replace("{day}", cardDay.ToString()), 22, UiPack.Current.panel, false, TextAnchor.MiddleCenter);
        GUI.color = Color.white;
    }
}
