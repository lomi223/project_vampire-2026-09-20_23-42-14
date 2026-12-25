using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Loads pictures from StreamingAssets, so they can be replaced without Unity. Each file is only read once.
// Characters have their own class, see CharacterSprites.
public static class GamePictures
{
    private static readonly Dictionary<string, Texture2D> loaded = new Dictionary<string, Texture2D>();
    private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    // file is a path in StreamingAssets, e.g. "Items/Pictures/bread.png". null if there is no such picture.
    public static Texture2D Get(string file)
    {
        if (loaded.TryGetValue(file, out Texture2D picture)) return picture;
        string path = Path.Combine(Application.streamingAssetsPath, file);
        if (File.Exists(path))
        {
            picture = new Texture2D(2, 2) { wrapMode = TextureWrapMode.Clamp };
            if (!picture.LoadImage(File.ReadAllBytes(path)))
            {
                Debug.LogError("[Error] Not a PNG or JPG picture: " + path);
                picture = null;
            }
        }
        else Debug.LogError("[Error] Could not find picture: " + path);
        loaded.Add(file, picture);      // null too, so a missing file is reported only once
        return picture;
    }

    // pivot = the point that stands on the floor, in picture pixels from the bottom
    public static Sprite GetSprite(string file, float pivot, float pixelsPerUnit)
    {
        if (sprites.TryGetValue(file, out Sprite sprite)) return sprite;
        Texture2D picture = Get(file);
        if (picture == null) return null;
        sprite = Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height),
            new Vector2(0.5f, pivot / picture.height), pixelsPerUnit);
        sprites.Add(file, sprite);
        return sprite;
    }

    // Domain reload is off in this project, and Unity destroys the pictures when the game stops.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        loaded.Clear();
        sprites.Clear();
    }
}
