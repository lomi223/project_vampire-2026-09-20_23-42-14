using System.Collections.Generic;
using UnityEngine;

// What the player sees at a door: the door, who stands behind it, and the text that appears letter by letter.
// It only watches the conversation and never changes it.
public class DoorScene
{
    private static readonly Rect Area = new Rect(400, 66, 380, 480);
    private static Rect PortraitArea
    {
        get
        {
            UiPack pack = UiPack.Current;
            if (!pack.UsesNightDoorBackgrounds) return Area;
            Rect scene = BackgroundRect(pack.nightDoorOpen);
            Vector2 feet = PackUI.LogicalPoint(new Vector2(
                scene.x + scene.width * pack.nightPortraitImageX,
                scene.y + scene.height * pack.nightPortraitImageY));
            float baseHeight = Mathf.Max(1f, pack.nightPortraitHeight);
            float height = baseHeight * Mathf.Max(1f, pack.nightPortraitZoom);
            float top = Mathf.Max(66f, feet.y - baseHeight);
            return new Rect(feet.x - height * 0.4f, top, height * 0.8f, height);
        }
    }

    private static Vector2 Feet
    {
        get
        {
            Rect area = PortraitArea;
            return new Vector2(area.center.x, UiPack.Current.UsesNightDoorBackgrounds ? Mathf.Min(area.yMax, 546f) : area.yMax);
        }
    }

    private static Vector2 Middle
    {
        get
        {
            Rect area = PortraitArea;
            float bottom = UiPack.Current.UsesNightDoorBackgrounds ? Mathf.Min(area.yMax, 546f) : area.yMax;
            return new Vector2(area.center.x, (area.yMin + bottom) / 2f);
        }
    }
    private static readonly Vector2 Hinge = new Vector2(Area.x, Area.center.y);

    private readonly Dictionary<Sprite, Rect> visibleParts = new Dictionary<Sprite, Rect>();

    private Conversation talk;              // the one on the screen, null = none
    private string leaveMoment;             // not null = the visit is over and its last picture is on the screen
    private float leaveAt;

    private bool isOpen;                    // the door
    private float doorAt = float.NegativeInfinity;      // when it opened or closed

    private CharacterInfo portrait;
    private string portraitState;
    private float portraitAt;               // when the picture changed

    private DialogueRow line;
    private float lineAt;
    private bool showsWholeText;
    private int likeability;

    public bool IsLeaving => leaveMoment != null;
    public bool IsTyping => talk != null && Letters < talk.Text.Length;

    // How much of the text is there
    public int Letters
    {
        get
        {
            float speed = AnimationData.Current.lettersPerSecond * AnimationData.Current.speed;
            return showsWholeText || speed <= 0 ? int.MaxValue : Mathf.FloorToInt((Time.time - lineAt) * speed);
        }
    }

    public void ShowWholeText()
    {
        showsWholeText = true;
    }

    // ---- what happens ----

    // Call in LateUpdate, so the end of a visit is known before anything is drawn. current = null when nobody is talking
    public void Update(Conversation current)
    {
        if (IsLeaving && Time.time - leaveAt >= GameAnimations.GetSeconds(leaveMoment)) leaveMoment = null;
        if (current != talk)
        {
            if (talk != null) Leave();
            talk = current;
            if (talk != null) Begin();
        }
        if (talk == null) return;

        if (talk.Line != line) StartLine();
        if (talk.Portrait != portrait || talk.PortraitState != portraitState) ShowPortrait();
        int now = Likeability;
        if (now != likeability)
            GameAnimations.PlayOnScreen(now > likeability ? "likes_more" : "likes_less", Middle, (now - likeability).ToString("+0;-0"));
        likeability = now;
    }

    public void UseTool(ToolInfo tool)
    {
        GameAnimations.PlayOnScreen("tool_used", Middle, null, tool);
    }

    // The player does not want to wait
    public void Skip()
    {
        leaveMoment = null;
    }

    private int Likeability => GameState.Current.GetCharacter(talk.Character).likeability;

    private void Begin()
    {
        leaveMoment = null;
        isOpen = false;
        doorAt = float.NegativeInfinity;
        line = null;
        portrait = talk.Portrait;
        portraitState = talk.PortraitState;
        portraitAt = float.NegativeInfinity;
        likeability = Likeability;
        GameAnimations.PlayOnScreen("visit_starts", Middle);
    }

    private void StartLine()
    {
        line = talk.Line;
        lineAt = Time.time;
        showsWholeText = false;
        if (line == null) return;
        bool isNarration = line.speaker == "" || line.speaker == DialogueFile.Player;
        if (!isNarration) MoveDoor(true);
        else if (line.state == "door_opens") MoveDoor(true);
        else if (line.state == "door_closes") MoveDoor(false);
        else if (line.state != "") GameAnimations.PlayOnScreen(line.state, Middle);
    }

    private void MoveDoor(bool open)
    {
        if (isOpen == open) return;
        isOpen = open;
        doorAt = Time.time;
        GameAnimations.PlayOnScreen(open ? "door_opens" : "door_closes", Middle);
    }

    private void ShowPortrait()
    {
        portrait = talk.Portrait;
        portraitState = talk.PortraitState;
        portraitAt = Time.time;
    }

    private void Leave()
    {
        switch (talk.Result)
        {
            case ConversationResult.Reported: leaveMoment = "visit_reported"; break;
            case ConversationResult.Signed:   leaveMoment = "visit_signed"; break;
            case ConversationResult.Killed:   leaveMoment = "visit_killed"; break;
            default:                          leaveMoment = "visit_over"; break;
        }
        leaveAt = Time.time;
        showsWholeText = true;
        GameAnimations.PlayOnScreen(leaveMoment, Middle);
        if (GameAnimations.GetSeconds(leaveMoment) <= 0) leaveMoment = null;
    }

    // ---- drawing ----

    public void DrawBackground()
    {
        UiPack pack = UiPack.Current;
        if (!pack.UsesNightDoorBackgrounds) return;
        bool open = ((talk != null || IsLeaving) && isOpen) || leaveMoment == "visit_killed";
        Texture2D picture = open ? pack.nightDoorOpen : pack.nightDoorClosed;
        Color before = GUI.color;
        GUI.color = before * PackBackground.Tint;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.DrawTexture(BackgroundRect(picture), picture, ScaleMode.StretchToFill);
        GUI.color = before;
    }

    private static Rect BackgroundRect(Texture2D picture)
    {
        float scale = Mathf.Min((float)Screen.width / picture.width, (float)Screen.height / picture.height);
        float width = picture.width * scale;
        float height = picture.height * scale;
        return new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
    }

    // Call in OnGUI
    public void Draw()
    {
        if (portrait == null) return;       // the first Update comes after this
        if (UiPack.Current.UsesNightDoorBackgrounds)
        {
            if (isOpen || leaveMoment == "visit_killed")
                PackUI.DrawMoved(PortraitPose(), Feet, DrawPortrait);
            return;
        }
        PackUI.DrawPicture(Area, GamePictures.Get("Effects/doorway.png"));
        float doorTime = Time.time - doorAt;
        bool doorMoves = doorTime < GameAnimations.GetSeconds("door_closes");
        if (leaveMoment != "visit_killed" && (isOpen || doorMoves))
            PackUI.DrawMoved(PortraitPose(), Feet, DrawPortrait);
        // a door that is open and does not move anymore stays at the last key of "door_opens"
        PackUI.DrawMoved(isOpen || doorMoves ? GameAnimations.GetPose(isOpen ? "door_opens" : "door_closes", doorTime) : MotionPose.Still,
            Hinge, () => PackUI.DrawPicture(Area, GamePictures.Get("Effects/door.png")));
        if (leaveMoment == "visit_killed") PackUI.DrawMoved(PortraitPose(), Feet, DrawPortrait);       // comes out of the door
    }

    private MotionPose PortraitPose()
    {
        if (IsLeaving) return GameAnimations.GetPose(leaveMoment, Time.time - leaveAt);
        float seconds = Time.time - portraitAt;
        if (seconds < GameAnimations.GetSeconds("portrait_changes")) return GameAnimations.GetPose("portrait_changes", seconds);
        bool talks = IsTyping && line != null && line.speaker != "" && line.speaker != DialogueFile.Player;
        return GameAnimations.GetPose(talks ? "portrait_talks" : "portrait_waits", Time.time);
    }

    private void DrawPortrait()
    {
        if (!portrait.Images.Exists(i => i.state == portraitState)) return;
        Sprite sprite = CharacterSprites.Get(portrait, portraitState, CharacterSprites.DefaultPixelsPerUnit, Time.time, true);
        if (sprite == null) return;
        if (UiPack.Current.UsesNightDoorBackgrounds)
            PackUI.DrawSprite(PortraitArea, sprite, VisiblePart(sprite));
        else
            PackUI.DrawSprite(PortraitArea, sprite);
    }

    private Rect VisiblePart(Sprite sprite)
    {
        if (visibleParts.TryGetValue(sprite, out Rect part)) return part;
        part = sprite.rect;
        Texture2D texture = sprite.texture;
        if (texture.isReadable)
        {
            Color32[] pixels = texture.GetPixels32();
            int left = Mathf.RoundToInt(part.xMin);
            int right = Mathf.RoundToInt(part.xMax);
            int bottom = Mathf.RoundToInt(part.yMin);
            int top = Mathf.RoundToInt(part.yMax);
            int minX = right, maxX = left - 1, minY = top, maxY = bottom - 1;
            for (int y = bottom; y < top; y++)
            {
                for (int x = left; x < right; x++)
                {
                    if (pixels[y * texture.width + x].a <= 32) continue;
                    minX = Mathf.Min(minX, x);
                    maxX = Mathf.Max(maxX, x);
                    minY = Mathf.Min(minY, y);
                    maxY = Mathf.Max(maxY, y);
                }
            }
            if (maxX >= minX && maxY >= minY)
                part = Rect.MinMaxRect(Mathf.Max(left, minX - 2), Mathf.Max(bottom, minY - 2),
                    Mathf.Min(right, maxX + 3), Mathf.Min(top, maxY + 3));
        }
        visibleParts[sprite] = part;
        return part;
    }
}
