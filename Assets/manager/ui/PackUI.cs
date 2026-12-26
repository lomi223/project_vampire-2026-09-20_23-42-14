using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Draws boxes, buttons and text in the look of the current UiPack. Call the Draw methods in OnGUI.
// All places are on a 1280 x 720 screen, which is then enlarged to the real screen.
public static class PackUI
{
    public const float Width = 1280;
    public const float Height = 720;
    private const int SmallestText = 9;

    public static readonly Rect StatusRect = new Rect(20, 12, 1020, 44);

    private static GUIStyle textStyle;
    private static Rect heldRect;
    private static float nextRepeat;

    private static float Scale => Mathf.Min(Screen.width / Width, Screen.height / Height);
    private static Vector2 Offset => new Vector2((Screen.width - Width * Scale) / 2, (Screen.height - Height * Scale) / 2);

    public static Vector2 LogicalPoint(Vector2 screenPoint) => (screenPoint - Offset) / Scale;

    // ---- mouse and keyboard ----
    // OnGUI gets no clicks when a project uses only the new Input System, so the mouse is checked here

    // On the 1280 x 720 screen
    public static Vector2 MousePlace
    {
        get
        {
            if (Mouse.current == null) return new Vector2(-1000, -1000);
            Vector2 mouse = Mouse.current.position.ReadValue();
            // the mouse counts from the bottom, OnGUI from the top
            return new Vector2((mouse.x - Offset.x) / Scale, (Screen.height - mouse.y - Offset.y) / Scale);
        }
    }

    public static bool IsMouseOver(Rect rect) => rect.Contains(MousePlace);

    // Call in Update
    public static bool IsClicked(Rect rect)
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && IsMouseOver(rect);
    }

    // Also true again and again while the mouse button stays down
    public static bool IsClickedOrHeld(Rect rect)
    {
        if (IsClicked(rect))
        {
            heldRect = rect;
            nextRepeat = Time.unscaledTime + 0.4f;
            return true;
        }
        if (Mouse.current == null || !Mouse.current.leftButton.isPressed || heldRect != rect
            || !IsMouseOver(rect) || Time.unscaledTime < nextRepeat) return false;
        nextRepeat = Time.unscaledTime + 0.05f;
        return true;
    }

    // Where something in the scene is on the 1280 x 720 screen
    public static Vector2 PlaceOf(Vector3 worldPosition)
    {
        Vector3 pixel = Camera.main.WorldToScreenPoint(worldPosition);
        return new Vector2((pixel.x - Offset.x) / Scale, (Screen.height - pixel.y - Offset.y) / Scale);
    }

    // ---- drawing ----

    // Text without a box, in the colors of a box. isTitle = the title color and font
    public static void DrawLabel(Rect rect, string text, int fontSize, UiStyle style, bool isTitle = false, TextAnchor place = TextAnchor.UpperLeft)
    {
        DrawText(rect, text, fontSize, isTitle ? style.title : style.text, isTitle ? UiPack.Current.titleFont : UiPack.Current.textFont, place);
    }

    // Over the whole window, also over the empty edges beside the 1280 x 720 screen
    public static void DrawShade(Color color)
    {
        Fill(new Rect(0, 0, Screen.width, Screen.height), color);
    }

    // value from 0 to 1, for volume, likeability and so on
    public static void DrawMeter(Rect rect, float value, UiStyle style) => DrawMeter(rect, value, style, style.title);

    public static void DrawMeter(Rect rect, float value, UiStyle style, Color full)
    {
        Color empty = style.text;
        empty.a = 0.25f;
        Fill(ToScreen(rect), empty);
        Fill(ToScreen(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(value), rect.height)), full);
    }

    // Like a rubber stamp on paper, a little crooked
    public static void DrawStamp(Rect rect, string text, Color color, int fontSize = 20)
    {
        Matrix4x4 before = GUI.matrix;
        GUIUtility.RotateAroundPivot(-7, ToScreen(rect).center);
        const float line = 3;
        Fill(ToScreen(new Rect(rect.x, rect.y, rect.width, line)), color);
        Fill(ToScreen(new Rect(rect.x, rect.yMax - line, rect.width, line)), color);
        Fill(ToScreen(new Rect(rect.x, rect.y, line, rect.height)), color);
        Fill(ToScreen(new Rect(rect.xMax - line, rect.y, line, rect.height)), color);
        DrawText(rect, text, fontSize, color, UiPack.Current.titleFont, TextAnchor.MiddleCenter);
        GUI.matrix = before;
    }

    // Whatever draw does is moved, turned, stretched and faded by an animation, see GameAnimations.
    // pivot = the point that stays in place while it turns and stretches
    public static void DrawMoved(MotionPose pose, Vector2 pivot, Action draw)
    {
        if (pose.alpha <= 0) return;
        Matrix4x4 matrixBefore = GUI.matrix;
        Color colorBefore = GUI.color;
        Vector3 center = Offset + pivot * Scale;
        Vector3 move = new Vector3(pose.move.x, -pose.move.y) * (100 * Scale);      // up is minus in OnGUI, and turning goes the other way
        // Unity refuses a matrix with a size of 0
        Vector3 scale = new Vector3(Mathf.Max(0.01f, pose.scale.x), Mathf.Max(0.01f, pose.scale.y), 1);
        GUI.matrix = matrixBefore * Matrix4x4.TRS(center + move, Quaternion.Euler(0, 0, -pose.turn), scale)
            * Matrix4x4.Translate(-center);
        GUI.color = colorBefore * new Color(1, 1, 1, pose.alpha);
        draw();
        GUI.matrix = matrixBefore;
        GUI.color = colorBefore;
    }

    // Without a box, but with a shadow so it can be read on everything
    public static void DrawFloatingText(Vector2 center, string text, int fontSize, Color color)
    {
        Rect rect = new Rect(center.x - 300, center.y - fontSize, 600, fontSize * 2);
        DrawText(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, fontSize, new Color(0.05f, 0.02f, 0.08f, 0.9f), UiPack.Current.titleFont, TextAnchor.MiddleCenter);
        DrawText(rect, text, fontSize, color, UiPack.Current.titleFont, TextAnchor.MiddleCenter);
    }

    // rect in real pixels. GUI.color still counts, so a fading screen fades this too.
    private static void Fill(Rect rect, Color color)
    {
        Color before = GUI.color;
        GUI.color = before * color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = before;
    }

    public static void DrawBar(Rect rect, string text, TextAnchor place = TextAnchor.MiddleLeft)
    {
        UiStyle style = UiPack.Current.bar;
        DrawBox(rect, style);
        DrawText(Inside(rect, style.padding, 4), text, 18, style.text, UiPack.Current.textFont, place);
    }

    // key = what to press on the keyboard, "" = only the mouse
    public static void DrawButton(Rect rect, string key, string text)
    {
        UiStyle style = IsMouseOver(rect) ? UiPack.Current.buttonHover : UiPack.Current.button;
        DrawBox(rect, style);
        Rect inside = Inside(rect, style.padding, 4);
        if (key != "")
        {
            DrawText(new Rect(inside.x, inside.y, 16, inside.height), key, 17, style.title, UiPack.Current.titleFont, TextAnchor.MiddleLeft);
            inside.xMin += 20;
        }
        DrawText(inside, text, 16, style.text, UiPack.Current.textFont, TextAnchor.MiddleLeft);
    }

    // For windows with many buttons: centered text and nearly no edge. selected = looks like the mouse is on it
    public static void DrawSmallButton(Rect rect, string text, bool enabled, bool selected)
    {
        UiStyle style = selected || enabled && IsMouseOver(rect) ? UiPack.Current.buttonHover : UiPack.Current.button;
        Color old = GUI.color;
        if (!enabled) GUI.color = new Color(1, 1, 1, 0.4f);
        DrawBox(rect, style);
        DrawText(Inside(rect, 4, 2), text, 15, style.text, UiPack.Current.textFont, TextAnchor.MiddleCenter);
        GUI.color = old;
    }

    // As large as possible in the middle of the area. null draws nothing.
    public static void DrawPicture(Rect area, Texture2D picture)
    {
        if (picture != null) GUI.DrawTexture(ToScreen(area), picture, ScaleMode.ScaleToFit);
    }

    // A box with a title and text. Text that is too long gets smaller. title "" = no title
    // letters = how much of the text is already there, for text that appears bit by bit
    public static void DrawPanel(Rect rect, UiStyle style, string title, string text, int fontSize, int letters = int.MaxValue)
    {
        DrawBox(rect, style);
        Rect inside = Inside(rect, style.padding, style.padding * 0.7f);
        if (title != "")
        {
            float titleHeight = fontSize * 1.8f;
            DrawText(new Rect(inside.x, inside.y, inside.width, titleHeight), title, Mathf.RoundToInt(fontSize * 1.25f),
                style.title, UiPack.Current.titleFont, TextAnchor.UpperLeft);
            inside.yMin += titleHeight;
        }
        DrawText(inside, text, fontSize, style.text, UiPack.Current.textFont, TextAnchor.UpperLeft, letters);
    }

    // The corners keep their size, the edges are stretched in one direction and the middle in both
    private static void DrawBox(Rect rect, UiStyle style)
    {
        if (style.picture == null || Event.current.type != EventType.Repaint) return;
        Rect place = ToScreen(rect);
        float widthPart = Mathf.Min(style.border / (float)style.picture.width, 0.5f);
        float heightPart = Mathf.Min(style.border / (float)style.picture.height, 0.5f);
        // smaller corners in a box that is too small for them
        float corner = Mathf.Min(style.border * style.scale * Scale, Mathf.Min(place.width, place.height) / 2);
        corner = Mathf.Round(corner);

        float[] x = { place.xMin, place.xMin + corner, place.xMax - corner, place.xMax };
        float[] y = { place.yMin, place.yMin + corner, place.yMax - corner, place.yMax };
        float[] u = { 0, widthPart, 1 - widthPart, 1 };
        float[] v = { 1, 1 - heightPart, heightPart, 0 };       // pictures count from the bottom
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                GUI.DrawTextureWithTexCoords(
                    Rect.MinMaxRect(x[column], y[row], x[column + 1], y[row + 1]), style.picture,
                    Rect.MinMaxRect(u[column], v[row + 1], u[column + 1], v[row]));
            }
        }
    }

    private static void DrawText(Rect rect, string text, int fontSize, Color color, Font font, TextAnchor place, int letters = int.MaxValue)
    {
        if (Event.current.type != EventType.Repaint) return;
        if (textStyle == null) textStyle = new GUIStyle { wordWrap = true, richText = false, clipping = TextClipping.Clip };
        textStyle.font = font;
        textStyle.alignment = place;
        textStyle.normal.textColor = color;

        Rect onScreen = ToScreen(rect);
        GUIContent content = new GUIContent(text);
        // enlarging the letters themselves would make them blurry, so the font size grows with the screen
        for (int size = fontSize; size >= SmallestText; size--)
        {
            textStyle.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * Scale));
            if (textStyle.CalcHeight(content, onScreen.width) <= onScreen.height) break;
        }
        // the size is for the whole text, so it does not change while the text appears
        if (letters < text.Length) content.text = text.Substring(0, letters);
        textStyle.Draw(onScreen, content, false, false, false, false);
    }

    // For pictures of characters: as large as possible, standing on the bottom of the area
    public static void DrawSprite(Rect area, Sprite sprite)
    {
        DrawSprite(area, sprite, sprite.rect);
    }

    public static void DrawSprite(Rect area, Sprite sprite, Rect part)
    {
        float scale = Mathf.Min(area.width / part.width, area.height / part.height);
        Rect place = new Rect(area.center.x - part.width * scale / 2, area.yMax - part.height * scale, part.width * scale, part.height * scale);
        Texture2D picture = sprite.texture;
        GUI.DrawTextureWithTexCoords(ToScreen(place), picture,
            new Rect(part.x / picture.width, part.y / picture.height, part.width / picture.width, part.height / picture.height));
    }

    // The space for text in a box
    public static Rect Inside(Rect rect, UiStyle style) => Inside(rect, style.padding, style.padding * 0.7f);

    private static Rect Inside(Rect rect, float sides, float topAndBottom)
    {
        return new Rect(rect.x + sides, rect.y + topAndBottom, rect.width - 2 * sides, rect.height - 2 * topAndBottom);
    }

    // Whole pixels, or thin lines in the pictures get blurry
    private static Rect ToScreen(Rect rect)
    {
        return Rect.MinMaxRect(
            Mathf.Round(Offset.x + rect.xMin * Scale), Mathf.Round(Offset.y + rect.yMin * Scale),
            Mathf.Round(Offset.x + rect.xMax * Scale), Mathf.Round(Offset.y + rect.yMax * Scale));
    }
}
