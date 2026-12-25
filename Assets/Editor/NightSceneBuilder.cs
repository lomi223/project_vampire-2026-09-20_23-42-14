using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Builds a simple scene to try the night phase: menu Tools > Vampire > Build night test scene.
// Never overwrites an existing Night scene, so your own changes to it are safe.
public static class NightSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Night.unity";

    [MenuItem("Tools/Vampire/Build night test scene")]
    public static void Build()
    {
        if (File.Exists(ScenePath))
        {
            Debug.LogWarning(ScenePath + " already exists. Rename or delete it first to build a new one.");
            return;
        }
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.06f, 0.13f);

        GameObject managerObject = new GameObject("NightManager");
        CharacterManager characters = managerObject.AddComponent<CharacterManager>();
        NightManager manager = managerObject.AddComponent<NightManager>();
        SerializedObject fields = new SerializedObject(manager);
        fields.FindProperty("characterManager").objectReferenceValue = characters;
        fields.ApplyModifiedPropertiesWithoutUndo();
        managerObject.AddComponent<NightTestUI>().manager = manager;

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        BuildSceneList.Refresh();
        Debug.Log("Built " + ScenePath);
    }
}
