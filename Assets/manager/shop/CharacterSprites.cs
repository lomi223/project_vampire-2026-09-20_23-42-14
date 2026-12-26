using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Turns the frames of a character's picture into Sprites. Each file and each frame is only loaded once.
public static class CharacterSprites
{
    public const int FrameWidth = 256;
    public const int FrameHeight = 512;
    public const float DefaultPixelsPerUnit = 320f;

    private static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
    private static readonly Dictionary<(string folder, string state, int frame, float pixelsPerUnit, bool preserveResolution), Sprite> loaded
        = new Dictionary<(string folder, string state, int frame, float pixelsPerUnit, bool preserveResolution), Sprite>();

    // seconds = how long this state is shown already, for animations. "speed" in animations.json counts for them too.
    // null if the character has no picture for this state.
    public static Sprite Get(CharacterInfo character, string state, float pixelsPerUnit, float seconds = 0, bool preserveResolution = false)
    {
        ImageInfo image = character.Images.Find(i => i.state == state);
        if (image == null)
        {
            Debug.LogError($"[Error] {character.folderName} has no image state '{state}'");
            return null;
        }
        int frame = image.FrameAt(seconds * AnimationData.Current.speed);
        var key = (character.folderName, state, frame, pixelsPerUnit, preserveResolution);
        if (loaded.TryGetValue(key, out Sprite sprite)) return sprite;

        string path = Path.Combine(Application.streamingAssetsPath, "Ch", character.folderName, image.spriteSheetFileName);
        Texture2D texture = GetPicture(path);
        Rect rect = new Rect(0, 0, texture.width, texture.height);
        if (image.frames.Count > 0)
        {
            // x and y in the JSON count from the bottom left corner, the same as in Unity
            FrameData f = image.frames[frame];
            float scale = SourceScale(character, image.spriteSheetFileName, texture);
            bool singleFrame = scale <= 0f && (long)texture.width * FrameHeight == (long)texture.height * FrameWidth;
            if (!singleFrame)
            {
                if (scale <= 0f) scale = 1f;
                Rect part = Rect.MinMaxRect(
                    Mathf.RoundToInt(f.x * scale), Mathf.RoundToInt(f.y * scale),
                    Mathf.RoundToInt((f.x + f.width) * scale), Mathf.RoundToInt((f.y + f.height) * scale));
                if (part.xMin < 0 || part.yMin < 0 || part.xMax > texture.width || part.yMax > texture.height)
                    Debug.LogError($"[Error] frame {frame + 1} of state '{state}' is outside the picture: {path}");
                else
                    rect = part;
            }
        }
        if ((!preserveResolution || rect.width < FrameWidth || rect.height < FrameHeight)
            && (rect.width != FrameWidth || rect.height != FrameHeight))
        {
            texture = NormalizeFrame(texture, rect);
            rect = new Rect(0, 0, FrameWidth, FrameHeight);
        }

        // pivot at the feet, so characters stand on their cell and sort correctly
        float effectivePixelsPerUnit = preserveResolution ? pixelsPerUnit * rect.height / FrameHeight : pixelsPerUnit;
        sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0f), effectivePixelsPerUnit);
        loaded.Add(key, sprite);
        return sprite;
    }

    private static float SourceScale(CharacterInfo character, string file, Texture2D texture)
    {
        float maxX = 0, maxY = 0;
        bool standardGrid = true;
        foreach (ImageInfo image in character.Images)
        {
            if (image.spriteSheetFileName != file || image.frames == null) continue;
            foreach (FrameData frame in image.frames)
            {
                standardGrid &= frame.width == FrameWidth && frame.height == FrameHeight;
                maxX = Mathf.Max(maxX, frame.x + frame.width);
                maxY = Mathf.Max(maxY, frame.y + frame.height);
            }
        }
        if (!standardGrid || maxX <= 0f || maxY <= 0f) return 0f;
        float scaleX = texture.width / maxX;
        float scaleY = texture.height / maxY;
        return Mathf.Approximately(scaleX, scaleY) ? scaleX : 0f;
    }

    private static Texture2D NormalizeFrame(Texture2D source, Rect rect)
    {
        int x = Mathf.RoundToInt(rect.x), y = Mathf.RoundToInt(rect.y);
        int width = Mathf.RoundToInt(rect.width), height = Mathf.RoundToInt(rect.height);
        float fit = Mathf.Min((float)FrameWidth / width, (float)FrameHeight / height);
        int drawWidth = Mathf.Clamp(Mathf.RoundToInt(width * fit), 1, FrameWidth);
        int drawHeight = Mathf.Clamp(Mathf.RoundToInt(height * fit), 1, FrameHeight);
        int left = (FrameWidth - drawWidth) / 2;
        Color32[] input = source.GetPixels32();
        Color32[] output = new Color32[FrameWidth * FrameHeight];
        for (int row = 0; row < drawHeight; row++)
        {
            int sourceY = y + row * height / drawHeight;
            for (int column = 0; column < drawWidth; column++)
            {
                int sourceX = x + column * width / drawWidth;
                output[row * FrameWidth + left + column] = input[sourceY * source.width + sourceX];
            }
        }
        Texture2D normalized = new Texture2D(FrameWidth, FrameHeight, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = source.filterMode
        };
        normalized.SetPixels32(output);
        normalized.Apply(false);
        return normalized;
    }

    private static Texture2D GetPicture(string path)
    {
        if (pictures.TryGetValue(path, out Texture2D texture)) return texture;
        texture = new Texture2D(2, 2) { wrapMode = TextureWrapMode.Clamp };   // or the opposite edge shows as a thin line
        texture.LoadImage(File.ReadAllBytes(path));
        pictures.Add(path, texture);
        return texture;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        pictures.Clear();
        loaded.Clear();
    }
}
