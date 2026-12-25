using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Shows the special event of this day or night: the window with its text and choices,
// and a small button to read it again. ShopManager and NightManager create it.
public class EventView : MonoBehaviour
{
    private const float MessageSeconds = 5;

    private static readonly Rect Window = new Rect(320, 60, 640, 600);
    private static readonly Rect ShopButton = new Rect(20, 664, 400, 44);
    private static readonly Rect NightButton = new Rect(800, 656, 460, 44);

    private static EventView view;

    private readonly List<(string text, Action action)> options = new List<(string, Action)>();
    private Func<bool> isBusy;          // true = no room for the small button
    private Action onAnswer;
    private Rect smallButton;
    private bool isOpen;
    private float openSeconds;          // for the animation when the window opens
    private int closedFrame = -1;
    private bool wasClosed;             // the player has read it
    private bool wasHappening;
    private string message;             // e.g. "The lights go out!"
    private float messageUntil;

    // True = clicks and keys are not for the screens below. Also in the frame of the click that closes the window.
    public static bool IsOpen => view != null && (view.isOpen || view.closedFrame == Time.frameCount);

    // onAnswer is called after a choice, because it can change the rules of the night
    public static void Create(string scene, Func<bool> isBusy = null, Action onAnswer = null)
    {
        if (GameEvents.Today == null) return;
        view = new GameObject("Event").AddComponent<EventView>();
        view.isBusy = isBusy;
        view.onAnswer = onAnswer;
        view.smallButton = scene == GameFlow.ShopScene ? ShopButton : NightButton;
        view.isOpen = true;
        view.gameObject.AddComponent<EventLook>();
    }

    void OnDestroy()
    {
        if (view == this) view = null;
    }

    // ---- input ----

    void Update()
    {
        UpdateMessage();
        if (GameMenu.IsInFront()) return;       // the title card comes first
        if (!isOpen)
        {
            if (HasSmallButton && PackUI.IsClicked(smallButton)) Open();
            return;
        }
        openSeconds += Time.deltaTime;
        FillOptions();
        Keyboard keys = Keyboard.current;
        for (int i = 0; i < options.Count; i++)
        {
            bool key = keys != null && (keys[Key.Digit1 + i].wasPressedThisFrame
                || options.Count == 1 && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame));
            if (!key && !PackUI.IsClicked(OptionRect(i))) continue;
            options[i].action();
            FillOptions();
            return;
        }
    }

    private bool HasSmallButton => isBusy == null || !isBusy();

    private void FillOptions()
    {
        options.Clear();
        foreach (EventChoice choice in GameEvents.GetChoices(GameState.Current)) options.Add((choice.text, () => Answer(choice)));
        if (options.Count == 0) options.Add(("OK", Close));
    }

    private void Answer(EventChoice choice)
    {
        GameEvents.Choose(choice, GameState.Current);
        onAnswer?.Invoke();
    }

    private void Open()
    {
        isOpen = true;
        openSeconds = 0;
    }

    private void Close()
    {
        isOpen = false;
        closedFrame = Time.frameCount;
        if (wasClosed) return;
        wasClosed = true;
        if (GameEvents.IsHappening) PlayMoment();
    }

    private static void PlayMoment()
    {
        string moment = GameEvents.Today.moment;
        if (!string.IsNullOrEmpty(moment)) GameAnimations.PlayOnScreen(moment, new Vector2(PackUI.Width / 2, PackUI.Height / 2));
    }

    // For events that begin and end while the shop is open
    private void UpdateMessage()
    {
        bool isHappening = GameEvents.IsHappening;
        if (isHappening != wasHappening && GameEvents.Today.IsTimed)
        {
            message = isHappening ? GameEvents.Today.startText : GameEvents.Today.endText;
            messageUntil = Time.time + MessageSeconds;
            if (isHappening) PlayMoment();
        }
        wasHappening = isHappening;
        if (Time.time > messageUntil) message = null;
    }

    // ---- drawing ----

    private Rect OptionRect(int i) => new Rect(Window.x + 40, Window.yMax - 24 - (options.Count - i) * 50, Window.width - 80, 44);

    void OnGUI()
    {
        GUI.depth = -50;        // in front of the shop and night screens, behind the menu
        if (isOpen)
        {
            PackUI.DrawShade(new Color(0.02f, 0.01f, 0.05f, 0.6f));
            PackUI.DrawMoved(GameAnimations.GetPose("window_opens", openSeconds), Window.center, DrawWindow);
        }
        else if (HasSmallButton) PackUI.DrawButton(smallButton, "", "Today: " + GameEvents.Today.name);
        if (HasSmallButton && !string.IsNullOrEmpty(message)) PackUI.DrawBar(new Rect(340, 612, 600, 44), message, TextAnchor.MiddleCenter);
    }

    private void DrawWindow()
    {
        if (options.Count == 0) FillOptions();
        UiStyle style = UiPack.Current.panel;
        PackUI.DrawPanel(Window, style, "", "", 18);

        DayEvent today = GameEvents.Today;
        float left = Window.x + 40, width = Window.width - 80, y = Window.y + 26;
        if (today.Picture != null)
        {
            PackUI.DrawPicture(new Rect(left, y, width, 200), today.Picture);
            y += 210;
        }
        PackUI.DrawLabel(new Rect(left, y, width, 44), today.name, 30, style, true, TextAnchor.MiddleCenter);
        y += 50;
        // two in each row, so no text breaks in the middle
        List<string> texts = GameEvents.Describe();
        string changes = string.Join("\n", texts.Where((t, i) => i % 2 == 0).Select((t, i) => string.Join("      ", texts.Skip(i * 2).Take(2))));
        float changesTop = OptionRect(0).y - (changes == "" ? 6 : 54);
        bool isAnswered = GameEvents.Choice != null && !string.IsNullOrEmpty(GameEvents.Choice.result);
        PackUI.DrawLabel(new Rect(left, y, width, changesTop - y), isAnswered ? GameEvents.Choice.result : today.text, 19, style, false, TextAnchor.UpperCenter);
        PackUI.DrawLabel(new Rect(left, changesTop, width, 46), changes, 15, style, true, TextAnchor.MiddleCenter);
        for (int i = 0; i < options.Count; i++) PackUI.DrawButton(OptionRect(i), (i + 1).ToString(), options[i].text);
    }
}
