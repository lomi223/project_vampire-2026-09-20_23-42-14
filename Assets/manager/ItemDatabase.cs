using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Every item, read from StreamingAssets/Items (one JSON file per item).
// No GameObject needed. Example: ItemDatabase.GetItems<SerumInfo>()
public static class ItemDatabase
{
    private static readonly Dictionary<string, ItemInfo> items = new Dictionary<string, ItemInfo>();

    // null if there is no such item
    public static ItemInfo Get(string id)
    {
        if (id == null) return null;
        items.TryGetValue(id, out ItemInfo item);
        return item;
    }

    public static List<T> GetItems<T>() where T : ItemInfo
    {
        return items.Values.OfType<T>().ToList();
    }

    // What one shop screen shows, e.g. GetItemsFrom("organization")
    public static List<ItemInfo> GetItemsFrom(string seller)
    {
        return items.Values.Where(item => item.seller == seller).ToList();
    }

    // Unity calls this every time the game starts, before any Awake or Start.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        items.Clear();
        string folder = Path.Combine(Application.streamingAssetsPath, "Items");
        if (!Directory.Exists(folder))
        {
            Debug.LogError("Could not find items folder at: " + folder);
            return;
        }
        // sorted, so the order is the same on every computer
        foreach (string path in Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories).OrderBy(p => p, System.StringComparer.Ordinal))
        {
            // one broken file should not stop the others from loading
            try
            {
                ItemInfo item = Parse(File.ReadAllText(path));
                List<string> errors = new List<string>();
                item.Validate(errors);
                if (!string.IsNullOrEmpty(item.id) && items.ContainsKey(item.id))
                    errors.Add($"Duplicate id '{item.id}'");

                foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
                if (errors.Count == 0) items.Add(item.id, item);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            }
        }
    }

    // JsonUtility can not choose a subclass, so read ItemType first and then read the file as that class.
    // A new item class needs a new case here.
    private static ItemInfo Parse(string json)
    {
        string type = JsonUtility.FromJson<ItemInfo>(json)?.ItemType;
        switch (type?.Trim().ToLowerInvariant())
        {
            case "goods":   return JsonUtility.FromJson<GoodsInfo>(json);
            case "ingredient": return JsonUtility.FromJson<IngredientInfo>(json);
            case "tool":    return JsonUtility.FromJson<ToolInfo>(json);
            case "serum":   return JsonUtility.FromJson<SerumInfo>(json);
            case "upgrade": return JsonUtility.FromJson<UpgradeInfo>(json);
            case "furniture": return ParseFurniture(json);
            default: throw new System.Exception($"unknown ItemType '{type}', use goods, ingredient, tool, serum, upgrade or furniture");
        }
    }

    [System.Serializable]
    private class FurnitureKind
    {
        public string kind;
    }

    private static ItemInfo ParseFurniture(string json)
    {
        string kind = JsonUtility.FromJson<FurnitureKind>(json).kind;
        switch (kind?.Trim().ToLowerInvariant())
        {
            case "storage":      return JsonUtility.FromJson<StorageInfo>(json);
            case "machine":      return JsonUtility.FromJson<MachineInfo>(json);
            case "boost":        return JsonUtility.FromJson<BoostInfo>(json);
            case "tips":         return JsonUtility.FromJson<TipJarInfo>(json);
            case "hiding_place": return JsonUtility.FromJson<HidingPlaceInfo>(json);
            default: throw new System.Exception($"unknown kind '{kind}', use storage, machine, boost, tips or hiding_place");
        }
    }
}
