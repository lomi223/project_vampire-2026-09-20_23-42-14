using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Turns the frames of a character's picture into Sprites. Each file and each frame is only loaded once.
public static class CharacterSprites
{
    private static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
    private static readonly Dictionary<(string folder, string state, int frame), Sprite> loaded
        = new Dictionary<(string folder, string state, int frame), Sprite>();

    // seconds = how long this state is shown already, for animations. "speed" in animations.json counts for them too.
    // null if the character has no picture for this state.
    public static Sprite Get(CharacterInfo character, string state, float pixelsPerUnit, float seconds = 0)
    {
        ImageInfo image = character.Images.Find(i => i.state == state);
        if (image == null)
        {
            Debug.LogError($"[Error] {character.folderName} has no image state '{state}'");
            return null;
        }
        int frame = image.FrameAt(seconds * AnimationData.Current.speed);
        if (loaded.TryGetValue((character.folderName, state, frame), out Sprite sprite)) return sprite;

        string path = Path.Combine(Application.streamingAssetsPath, "Ch", character.folderName, image.spriteSheetFileName);
        Texture2D texture = GetPicture(path);
        Rect rect = new Rect(0, 0, texture.width, texture.height);
        if (image.frames.Count > 0)
        {
            // x and y in the JSON count from the bottom left corner, the same as in Unity
            FrameData f = image.frames[frame];
            Rect part = new Rect(f.x, f.y, f.width, f.height);
            if (part.xMin < 0 || part.yMin < 0 || part.xMax > texture.width || part.yMax > texture.height)
                Debug.LogError($"[Error] frame {frame + 1} of state '{state}' is outside the picture: {path}");
            else
                rect = part;
        }
        // pivot at the feet, so characters stand on their cell and sort correctly
        sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0f), pixelsPerUnit);
        loaded.Add((character.folderName, state, frame), sprite);
        return sprite;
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
