using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Builds a simple shop to try the shop phase: menu Tools > Vampire > Build shop test scene.
// Never overwrites an existing Shop scene, so your own changes to it are safe.
public static class ShopSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Shop.unity";
    private const string Folder = "Assets/Obj/shop/";       // placeholder pictures, replace them with your own
    private const int FloorSize = 8;
    private const float PixelsPerUnit = 128;                // one floor tile is 128 x 64 pixels = 1 x 0.5 units

    [MenuItem("Tools/Vampire/Build shop test scene")]
    public static void Build()
    {
        if (File.Exists(ScenePath))
        {
            Debug.LogWarning(ScenePath + " already exists. Rename or delete it first to build a new one.");
            return;
        }
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // first, because opening a scene unloads assets that nothing uses yet (the tile and the customer prefab)
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // pivot = the point that stands on the middle of a cell, 0 to 1 from the bottom left
        Sprite floorSprite = ImportSprite("floor.png", 0.5f);
        Sprite entranceSprite = ImportSprite("entrance.png", 0.5f);
        Sprite shelfSprite = ImportSprite("shelf.png", 32f / 136f);
        Sprite counterSprite = ImportSprite("counter.png", 32f / 104f);
        Sprite playerSprite = ImportSprite("player.png", 4f / 176f);

        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = floorSprite;
        AssetDatabase.CreateAsset(tile, Folder + "floor.asset");
        ShopCustomer customerPrefab = CreateCustomerPrefab();
        SortByHeightOnScreen();

        Camera camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 2.4f, -10);
        camera.orthographic = true;
        camera.orthographicSize = 3f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.15f, 0.14f, 0.18f);
        new GameObject("Global Light 2D").AddComponent<Light2D>().lightType = Light2D.LightType.Global;

        // floor
        Grid grid = new GameObject("Floor Grid").AddComponent<Grid>();
        grid.cellLayout = GridLayout.CellLayout.Isometric;
        grid.cellSize = new Vector3(1, 0.5f, 1);
        Tilemap floor = new GameObject("Floor", typeof(Tilemap), typeof(TilemapRenderer)).GetComponent<Tilemap>();
        floor.transform.SetParent(grid.transform, false);
        floor.GetComponent<TilemapRenderer>().sortingOrder = -100;
        for (int x = 0; x < FloorSize; x++)
        {
            for (int y = 0; y < FloorSize; y++) floor.SetTile(new Vector3Int(x, y, 0), tile);
        }

        // furniture
        ShopMap map = new GameObject("ShopMap").AddComponent<ShopMap>();
        map.floor = floor;
        for (int i = 0; i < 3; i++)
        {
            Shelf shelf = Place<Shelf>("Shelf " + (i + 1), map, new Vector2Int(2 + 2 * i, 7), shelfSprite);
            shelf.shelfId = "shelf_" + (i + 1);
        }
        Counter counter = Place<Counter>("Counter", map, new Vector2Int(7, 3), counterSprite);
        counter.lineDirection = Vector2Int.left;
        Entrance entrance = Place<Entrance>("Entrance", map, new Vector2Int(0, 0), entranceSprite);
        entrance.GetComponent<SpriteRenderer>().sortingOrder = -50;     // lies on the floor

        // rules, player and test UI
        GameObject managerObject = new GameObject("ShopManager");
        CharacterManager characters = managerObject.AddComponent<CharacterManager>();
        ShopManager manager = managerObject.AddComponent<ShopManager>();
        SerializedObject fields = new SerializedObject(manager);
        fields.FindProperty("characterManager").objectReferenceValue = characters;
        fields.FindProperty("map").objectReferenceValue = map;
        fields.FindProperty("customerPrefab").objectReferenceValue = customerPrefab;
        fields.ApplyModifiedPropertiesWithoutUndo();

        ShopPlayer player = CreateSprite("Player", playerSprite).AddComponent<ShopPlayer>();
        player.transform.position = map.CenterOf(new Vector2Int(3, 3));
        player.shop = manager;
        ShopTestUI ui = managerObject.AddComponent<ShopTestUI>();
        ui.shop = manager;
        ui.player = player;

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        AssetDatabase.SaveAssets();
        BuildSceneList.Refresh();
        Debug.Log("Built " + ScenePath);
    }

    private static T Place<T>(string name, ShopMap map, Vector2Int cell, Sprite sprite) where T : ShopObject
    {
        GameObject o = CreateSprite(name, sprite);
        o.transform.SetParent(map.transform, false);
        o.transform.position = map.CenterOf(cell);
        return o.AddComponent<T>();
    }

    private static GameObject CreateSprite(string name, Sprite sprite)
    {
        SpriteRenderer renderer = new GameObject(name).AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.spriteSortPoint = SpriteSortPoint.Pivot;       // sort by the feet, not by the middle of the picture
        return renderer.gameObject;
    }

    private static ShopCustomer CreateCustomerPrefab()
    {
        GameObject o = CreateSprite("ShopCustomer", null);
        o.AddComponent<ShopCustomer>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(o, Folder + "ShopCustomer.prefab");
        Object.DestroyImmediate(o);
        return prefab.GetComponent<ShopCustomer>();
    }

    private static Sprite ImportSprite(string fileName, float pivotY)
    {
        string path = Folder + fileName;
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = new Vector2(0.5f, pivotY);
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // People and furniture lower on the screen are drawn in front
    private static void SortByHeightOnScreen()
    {
        Object renderer = AssetDatabase.LoadMainAssetAtPath("Assets/Settings/Renderer2D.asset");
        SerializedObject fields = new SerializedObject(renderer);
        fields.FindProperty("m_TransparencySortMode").intValue = (int)TransparencySortMode.CustomAxis;
        fields.FindProperty("m_TransparencySortAxis").vector3Value = Vector3.up;
        fields.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(renderer);
    }
}
