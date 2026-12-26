using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// How one kind of box looks. Belongs to the picture with the same name.
[Serializable]
public class UiStyle
{
    public float scale;             // size of one picture pixel, on a 1280 x 720 screen
    public int border;              // corners and edges of the picture in picture pixels, they are never stretched
    public float padding;           // space between the edge and the text, on a 1280 x 720 screen
    public string textColor;        // "#RRGGBB"
    public string titleColor;       // titles, and the number on a button

    [NonSerialized] public Texture2D picture;
    [NonSerialized] public Color text = Color.white;
    [NonSerialized] public Color title = Color.white;
}

// The look of the UI: a folder in StreamingAssets/UiPacks with pack.json and pictures.
// Whatever a pack does not have comes from the "default" pack, so a pack can be just one picture.
[Serializable]
public class UiPack
{
    private const string DefaultFolder = "default";
    private const string SavedKey = "uiPack";

    public string name;                                     // shown on the switch button
    public float nightPortraitImageX = 0.54f;
    public float nightPortraitImageY = 0.915f;
    public float nightPortraitHeight = 520f;
    public float nightPortraitZoom = 2f;
    public bool pixelArt;                                   // true = keep hard pixels when a picture is enlarged
    public List<string> titleFonts = new List<string>();    // fonts installed on the computer, the first one found is used
    public List<string> textFonts = new List<string>();

    public UiStyle panel = new UiStyle();
    public UiStyle dialogue = new UiStyle();
    public UiStyle file = new UiStyle();            // papers about a resident
    public UiStyle bar = new UiStyle();             // status and hints
    public UiStyle button = new UiStyle();
    public UiStyle buttonHover = new UiStyle();     // the button under the mouse

    [NonSerialized] public Texture2D shopBackground;
    [NonSerialized] public Texture2D nightBackground;
    [NonSerialized] public Texture2D nightDoorClosed;
    [NonSerialized] public Texture2D nightDoorOpen;

    public bool UsesNightDoorBackgrounds => nightDoorClosed != null && nightDoorOpen != null;
    [NonSerialized] public Font titleFont;
    [NonSerialized] public Font textFont;

    private string folder;
    private readonly List<UnityEngine.Object> loaded = new List<UnityEngine.Object>();

    // ---- which pack is used ----

    private static UiPack current;
    public static UiPack Current => current ?? (current = Load(PlayerPrefs.GetString(SavedKey, DefaultFolder)));

    // Looks for new folders and reads the files again, so a pack can be added or changed while the game runs
    public static void SwitchToNext()
    {
        List<string> folders = Directory.Exists(Root)
            ? Directory.GetDirectories(Root).Select(Path.GetFileName).OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList()
            : new List<string>();
        if (folders.Count == 0) return;
        UiPack old = Current;
        current = Load(folders[(folders.IndexOf(old.folder) + 1) % folders.Count]);
        foreach (UnityEngine.Object o in old.loaded) UnityEngine.Object.Destroy(o);
        PlayerPrefs.SetString(SavedKey, current.folder);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        current = null;
    }

    // ---- loading ----

    private static string Root => Path.Combine(Application.streamingAssetsPath, "UiPacks");

    private static UiPack Load(string folder)
    {
        if (!Directory.Exists(Path.Combine(Root, folder))) folder = DefaultFolder;     // the chosen pack was deleted
        UiPack pack = new UiPack { folder = folder };
        ReadJson(DefaultFolder, pack);
        bool defaultPixelArt = pack.pixelArt;
        pack.name = folder;
        ReadJson(folder, pack);                                     // only changes the values it has

        pack.LoadPicture(pack.panel, "panel", null, defaultPixelArt);
        pack.LoadPicture(pack.dialogue, "dialogue", pack.panel, defaultPixelArt);
        pack.LoadPicture(pack.file, "file", pack.panel, defaultPixelArt);
        pack.LoadPicture(pack.bar, "bar", pack.panel, defaultPixelArt);
        pack.LoadPicture(pack.button, "button", null, defaultPixelArt);
        pack.LoadPicture(pack.buttonHover, "buttonHover", pack.button, defaultPixelArt);
        pack.shopBackground = pack.ReadPicture(folder, "shopBackground", pack.pixelArt) ?? pack.ReadPicture(DefaultFolder, "shopBackground", defaultPixelArt);
        pack.nightBackground = pack.ReadPicture(folder, "nightBackground", pack.pixelArt) ?? pack.ReadPicture(DefaultFolder, "nightBackground", defaultPixelArt);
        pack.LoadNightDoorPictures(folder, pack.pixelArt);
        if (!pack.UsesNightDoorBackgrounds && folder != DefaultFolder)
            pack.LoadNightDoorPictures(DefaultFolder, defaultPixelArt);

        pack.titleFont = pack.FindFont(pack.titleFonts);
        pack.textFont = pack.FindFont(pack.textFonts);
        return pack;
    }

    private static void ReadJson(string folder, UiPack pack)
    {
        string path = Path.Combine(Root, folder, "pack.json");
        if (!File.Exists(path))
        {
            // fine for a pack with only pictures
            if (folder == DefaultFolder) Debug.LogError("Could not find the default UI pack at: " + path);
            return;
        }
        try
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path), pack);
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
        }
    }

    // First the pack's own picture, then a similar one of the same pack, then the default pack
    private void LoadPicture(UiStyle style, string pictureName, UiStyle similar, bool defaultPixelArt)
    {
        style.picture = ReadPicture(folder, pictureName, pixelArt);
        if (style.picture == null && similar != null && OwnsPicture(similar))
        {
            style.picture = similar.picture;
            style.scale = similar.scale;
            style.border = similar.border;
            style.padding = similar.padding;
            style.textColor = similar.textColor;
            style.titleColor = similar.titleColor;
        }
        if (style.picture == null) style.picture = ReadPicture(DefaultFolder, pictureName, defaultPixelArt);
        style.text = ReadColor(style.textColor, pictureName + ".textColor");
        style.title = ReadColor(style.titleColor, pictureName + ".titleColor");
        if (style.scale <= 0)
        {
            Debug.LogError($"[Error] {pictureName}.scale must be above 0 in: UiPacks/{folder}/pack.json");
            style.scale = 1;
        }
    }

    private void LoadNightDoorPictures(string from, bool hardPixels)
    {
        nightDoorClosed = ReadPicture(from, "nightDoorClosed", hardPixels);
        nightDoorOpen = ReadPicture(from, "nightDoorOpen", hardPixels);
        if (!UsesNightDoorBackgrounds)
        {
            nightDoorClosed = null;
            nightDoorOpen = null;
        }
    }

    private bool OwnsPicture(UiStyle style)
    {
        return folder != DefaultFolder && style.picture != null && style.picture.name.StartsWith(folder + "/");
    }

    private Texture2D ReadPicture(string from, string pictureName, bool hardPixels)
    {
        string path = Path.Combine(Root, from, pictureName + ".png");
        if (!File.Exists(path)) return null;
        Texture2D texture = new Texture2D(2, 2)
        {
            name = from + "/" + pictureName,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = hardPixels ? FilterMode.Point : FilterMode.Bilinear
        };
        loaded.Add(texture);
        if (texture.LoadImage(File.ReadAllBytes(path))) return texture;
        Debug.LogError("[Error] Not a PNG or JPG picture: " + path);
        return null;
    }

    private Color ReadColor(string text, string field)
    {
        if (ColorUtility.TryParseHtmlString(text, out Color color)) return color;
        Debug.LogError($"[Error] {field} is '{text}', but it should look like \"#FFCC00\" in: UiPacks/{folder}/pack.json");
        return Color.white;
    }

    // null = Unity's own font
    private Font FindFont(List<string> names)
    {
        string[] installed = Font.GetOSInstalledFontNames();
        string found = names.FirstOrDefault(n => installed.Contains(n));
        if (found == null) return null;
        Font font = Font.CreateDynamicFontFromOSFont(found, 16);
        loaded.Add(font);
        return font;
    }
}
