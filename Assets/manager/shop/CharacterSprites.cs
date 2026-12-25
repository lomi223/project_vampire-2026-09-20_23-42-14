using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Turns a character's picture file into a Sprite. Each picture is only loaded once.
public static class CharacterSprites
{
    private static readonly Dictionary<string, Sprite> loaded = new Dictionary<string, Sprite>();

    // null if the character has no picture for this state. Shows the first frame, animation is not coded yet.
    public static Sprite Get(CharacterInfo character, string state, float pixelsPerUnit)
    {
        string key = character.folderName + "/" + state;
        if (loaded.TryGetValue(key, out Sprite sprite)) return sprite;

        ImageInfo image = character.Images.Find(i => i.state == state);
        if (image == null)
        {
            Debug.LogError($"[Error] {character.folderName} has no image state '{state}'");
            return null;
        }
        string path = Path.Combine(Application.streamingAssetsPath, "Ch", character.folderName, image.spriteSheetFileName);
        Texture2D texture = new Texture2D(2, 2) { wrapMode = TextureWrapMode.Clamp };   // or the opposite edge shows as a thin line
        texture.LoadImage(File.ReadAllBytes(path));

        Rect rect = new Rect(0, 0, texture.width, texture.height);
        if (image.frames.Count > 0)
        {
            // x and y in the JSON count from the bottom left corner, the same as in Unity
            FrameData f = image.frames[0];
            Rect frame = new Rect(f.x, f.y, f.width, f.height);
            if (frame.xMin < 0 || frame.yMin < 0 || frame.xMax > texture.width || frame.yMax > texture.height)
                Debug.LogError($"[Error] frame is outside the picture: {path}");
            else
                rect = frame;
        }
        // pivot at the feet, so characters stand on their cell and sort correctly
        sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0f), pixelsPerUnit);
        loaded.Add(key, sprite);
        return sprite;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        loaded.Clear();
    }
}
