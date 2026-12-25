using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Where one piece of furniture stands
[System.Serializable]
public class FurniturePlace
{
    public static readonly List<string> Types = new List<string> { "shelf", "counter", "computer", "entrance" };

    public string type;                 // one of Types
    public string id;                   // only for shelves, the stock is saved under this name
    public int x;                       // (0, 0) is the front corner of the floor, x grows to the right and y to the left
    public int y;
    public string picture;              // file in StreamingAssets/Shop, left out = the picture from the scene
}

// How the shop looks at one shop level
[System.Serializable]
public class ShopLevelLayout
{
    public int width;                   // floor tiles in the x direction
    public int height;                  // floor tiles in the y direction
    public List<FurniturePlace> furniture = new List<FurniturePlace>();
}

// Floor size and furniture for each shop level, read from StreamingAssets/Json/shopLayout.json.
// The first entry is level 0. A level that is not in the file looks like the last one.
// Without the file the shop stays as it is in the scene.
[System.Serializable]
public class ShopLayout
{
    private const float PixelsPerUnit = 128;    // of furniture pictures, one floor tile is 128 x 64 pixels
    private const float PicturePivot = 32;      // the middle of the floor tile is 32 pixels above the bottom of the picture

    private static ShopLayout current = new ShopLayout();

    public List<ShopLevelLayout> levels = new List<ShopLevelLayout>();

    public static ShopLevelLayout Get(int level)
    {
        return current.levels.Count == 0 ? null : current.levels[Mathf.Clamp(level, 0, current.levels.Count - 1)];
    }

    // ---- building ----

    // Call map.Refresh afterwards
    public static void Apply(ShopMap map, int level, bool animate)
    {
        ShopLevelLayout layout = Get(level);
        if (layout != null)
        {
            map.GrowFloor(layout.width, layout.height, animate);
            foreach (FurniturePlace place in layout.furniture)
            {
                ShopObject o = Find(map, place) ?? Create(map, place);
                if (o == null) continue;
                o.transform.position = map.CenterOf(new Vector2Int(place.x, place.y));
                if (string.IsNullOrEmpty(place.picture)) continue;
                Sprite sprite = GamePictures.GetSprite("Shop/" + place.picture, PicturePivot, PixelsPerUnit);
                if (sprite != null) o.GetComponent<SpriteRenderer>().sprite = sprite;
            }
            ShopCamera.Show(map, layout, Get(0), animate);
        }
        foreach (Shelf shelf in map.GetComponentsInChildren<Shelf>())
        {
            if (shelf.GetComponent<ShelfDisplay>() == null) shelf.gameObject.AddComponent<ShelfDisplay>();
        }
    }

    private static ShopObject Find(ShopMap map, FurniturePlace place)
    {
        switch (place.type)
        {
            case "shelf":    return map.GetComponentsInChildren<Shelf>().FirstOrDefault(s => s.shelfId == place.id);
            case "counter":  return map.GetComponentsInChildren<Counter>().FirstOrDefault();
            case "computer": return map.GetComponentsInChildren<ShopComputer>().FirstOrDefault();
            case "entrance": return map.GetComponentsInChildren<Entrance>().FirstOrDefault();
            default:         return null;
        }
    }

    // New furniture looks like a shelf of the scene until it gets its own picture
    private static ShopObject Create(ShopMap map, FurniturePlace place)
    {
        SpriteRenderer example = map.GetComponentsInChildren<Shelf>().Select(s => s.GetComponent<SpriteRenderer>()).FirstOrDefault();
        if (example == null || place.type != "shelf" && place.type != "computer")
        {
            Debug.LogError($"[Error] The Shop scene needs {(example == null ? "at least one shelf" : "a " + place.type)} below ShopMap");
            return null;
        }
        SpriteRenderer picture = new GameObject(place.type == "shelf" ? "Shelf " + place.id : "Computer").AddComponent<SpriteRenderer>();
        picture.transform.SetParent(map.transform, false);
        picture.sprite = example.sprite;
        picture.sharedMaterial = example.sharedMaterial;
        picture.spriteSortPoint = SpriteSortPoint.Pivot;
        if (place.type == "computer") return picture.gameObject.AddComponent<ShopComputer>();
        Shelf shelf = picture.gameObject.AddComponent<Shelf>();
        shelf.shelfId = place.id;
        return shelf;
    }

    // ---- loading ----

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        current = new ShopLayout();
        string path = Path.Combine(Application.streamingAssetsPath, "Json", "shopLayout.json");
        if (!File.Exists(path)) return;
        try
        {
            ShopLayout loaded = JsonUtility.FromJson<ShopLayout>(File.ReadAllText(path));
            if (loaded == null) throw new System.Exception("file is empty");
            List<string> errors = new List<string>();
            for (int i = 0; i < loaded.levels.Count; i++) Validate(loaded.levels[i], $"level {i}", errors);
            foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
            if (errors.Count == 0) current = loaded;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
        }
    }

    private static void Validate(ShopLevelLayout layout, string name, List<string> errors)
    {
        if (layout.width <= 0 || layout.height <= 0) errors.Add($"width and height must be above 0 ({name})");
        foreach (FurniturePlace f in layout.furniture)
        {
            if (!FurniturePlace.Types.Contains(f.type))
                errors.Add($"unknown type '{f.type}', use one of: {string.Join(", ", FurniturePlace.Types)} ({name})");
            if (f.type == "shelf" && string.IsNullOrEmpty(f.id)) errors.Add($"a shelf has no id ({name})");
            if (f.x < 0 || f.y < 0 || f.x >= layout.width || f.y >= layout.height)
                errors.Add($"{f.type} {f.id} at ({f.x}, {f.y}) is outside the floor ({name})");
        }
        foreach (var same in layout.furniture.GroupBy(f => (f.x, f.y)).Where(g => g.Count() > 1))
            errors.Add($"more than one thing stands at ({same.Key.x}, {same.Key.y}) ({name})");
        foreach (var same in layout.furniture.GroupBy(f => (f.type, f.type == "shelf" ? f.id : "")).Where(g => g.Count() > 1))
            errors.Add($"{same.Key.Item1} {same.Key.Item2} is there more than once ({name})");
    }
}
