using UnityEngine;
using UnityEngine.InputSystem;

// The conversation with a customer in the shop. ShopTestUI calls Update and Draw while ShopManager.Talk is not null.
// Click a choice or press its number. Click anywhere, Space or Enter to go on.
public static class TalkView
{
    private const float PanelTop = 510;

    public static void Update(ShopManager shop)
    {
        Keyboard keys = Keyboard.current;
        int choices = shop.Talk.Choices.Count;
        if (choices == 0)
        {
            bool next = PackUI.IsClicked(new Rect(0, 0, PackUI.Width, PackUI.Height))
                || keys != null && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame);
            if (next) shop.NextInTalk();
            return;
        }
        for (int i = 0; i < choices; i++)
        {
            bool key = i < 9 && keys != null && keys[Key.Digit1 + i].wasPressedThisFrame;
            if (!key && !PackUI.IsClicked(ChoiceRect(i, choices))) continue;
            shop.ChooseInTalk(i);
            return;
        }
    }

    // On the right, the last choice is just above the text
    private static Rect ChoiceRect(int i, int count) => new Rect(780, PanelTop - 6 - (count - i) * 48, 480, 44);

    public static void Draw(ShopManager shop)
    {
        Conversation talk = shop.Talk;
        PackUI.DrawShade(new Color(0, 0, 0, 0.45f));
        if (talk.Portrait.Images.Exists(i => i.state == talk.PortraitState))
        {
            Sprite sprite = CharacterSprites.Get(talk.Portrait, talk.PortraitState, shop.CharacterPixelsPerUnit, Time.unscaledTime);
            if (sprite != null) PackUI.DrawSprite(new Rect(60, 130, 300, PanelTop - 130), sprite);
        }
        PackUI.DrawPanel(new Rect(20, PanelTop, 1240, 190), UiPack.Current.dialogue, talk.SpeakerName,
            talk.Text + (talk.Choices.Count == 0 ? "   ▼" : ""), 22);
        for (int i = 0; i < talk.Choices.Count; i++)
            PackUI.DrawButton(ChoiceRect(i, talk.Choices.Count), i < 9 ? $"{i + 1}" : "", talk.TextOf(talk.Choices[i]));
    }
}
