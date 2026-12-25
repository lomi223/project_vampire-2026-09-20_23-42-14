using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Every conversation, read from StreamingAssets/Dialogue (one CSV file per conversation).
// No GameObject needed. The file name without .csv is the dialogueId.
public static class DialogueDatabase
{
    private static readonly Dictionary<string, DialogueFile> files = new Dictionary<string, DialogueFile>();

    // null if there is no such conversation, or if it has errors
    public static DialogueFile Get(string dialogueId)
    {
        if (dialogueId == null) return null;
        files.TryGetValue(dialogueId, out DialogueFile file);
        return file;
    }

    // Unity calls this every time the game starts, before any Awake or Start.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        files.Clear();
        string folder = Path.Combine(Application.streamingAssetsPath, "Dialogue");
        if (!Directory.Exists(folder))
        {
            Debug.LogError("Could not find dialogue folder at: " + folder);
            return;
        }
        foreach (string path in Directory.GetFiles(folder, "*.csv", SearchOption.AllDirectories).OrderBy(p => p, System.StringComparer.Ordinal))
        {
            // one broken file should not stop the others from loading
            try
            {
                string id = Path.GetFileNameWithoutExtension(path);
                List<string> errors = new List<string>();
                string csv = ReadText(path);
                if (csv.Contains('\uFFFD')) errors.Add("some letters can not be read, save the file as CSV UTF-8");
                DialogueFile file = new DialogueFile(id, csv, errors);
                if (files.ContainsKey(id)) errors.Add($"Duplicate dialogue '{id}'");

                foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
                if (errors.Count == 0) files.Add(id, file);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            }
        }
    }

    // Works while the file is still open in Excel, which File.ReadAllText does not
    private static string ReadText(string path)
    {
        using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        using (StreamReader reader = new StreamReader(stream))
        {
            return reader.ReadToEnd();
        }
    }
}
