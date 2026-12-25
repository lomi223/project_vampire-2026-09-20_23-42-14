using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// The game can only change to scenes in the build list (File > Build Profiles > Scene List).
// The first scene in the list is the one a finished build starts with.
public static class BuildSceneList
{
    private static readonly string[] GameScenes = { "Assets/Scenes/Title.unity", "Assets/Scenes/Shop.unity", "Assets/Scenes/Night.unity" };

    // Puts the game's scenes first and keeps all other scenes after them
    [MenuItem("Tools/Vampire/Add scenes to the build list")]
    public static void Refresh()
    {
        List<EditorBuildSettingsScene> scenes = GameScenes.Where(File.Exists)
            .Select(path => new EditorBuildSettingsScene(path, true)).ToList();
        scenes.AddRange(EditorBuildSettings.scenes.Where(s => !GameScenes.Contains(s.path)));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("Scenes in the build list: " + string.Join(", ", scenes.Select(s => s.path)));
    }
}
