using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;


public class CharacterManager : MonoBehaviour
{
    // SerializeReference keeps the subclass fields (e.g. CustomerInfo.itemIds) visible in the Inspector
    [SerializeReference] public List<CharacterInfo> characters = new List<CharacterInfo>();
    public List<HouseholdInfo> households = new List<HouseholdInfo>();
    private HashSet<string> loadedFolderPath = new HashSet<string> ();

    void Start()
    {
        LoadHouseholds();   // first, because residents are checked against it
        LoadCharacters();
        foreach (ResidentInfo r in GetCharacters<ResidentInfo>()) r.householdSize = GetHouseholdMembers(r.householdId).Count;
    }

    // null if there is no such character
    public CharacterInfo GetCharacter(string folderName)
    {
        return characters.Find(c => c.folderName == folderName);
    }

    // e.g. GetCharacters<CustomerInfo>() for the store phase, GetCharacters<ResidentInfo>() for the night phase
    public List<T> GetCharacters<T>() where T : CharacterInfo
    {
        return characters.OfType<T>().ToList();
    }

    public List<ResidentInfo> GetHouseholdMembers(string householdId)
    {
        return GetCharacters<ResidentInfo>().FindAll(r => r.householdId == householdId);
    }

    void LoadHouseholds()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Json", "households.json");
        if (!File.Exists(path))
        {
            Debug.LogError("Could not find households file at: " + path);
            return;
        }
        try
        {
            HouseholdList list = JsonUtility.FromJson<HouseholdList>(File.ReadAllText(path));
            if (list == null) throw new System.Exception("file is empty");
            foreach (HouseholdInfo h in list.households)
            {
                if (string.IsNullOrEmpty(h.id))
                    Debug.LogError($"[Error] missing data (id) in: {path}");
                else if (households.Exists(other => other.id == h.id))
                    Debug.LogError($"[Error] Duplicate household id '{h.id}' in: {path}");
                else
                    households.Add(h);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
        }
    }

    void LoadCharacters()
    {
        string CharacterFolderPath = Application.streamingAssetsPath + "/Ch";
        if (Directory.Exists(CharacterFolderPath))
        {
            string[] jsonFiles = Directory.GetFiles(CharacterFolderPath, "*.json", SearchOption.AllDirectories);
            foreach (string jsonFilePath in jsonFiles) 
            {
                // one broken file should not stop the others from loading
                try
                {
                    CharacterInfo Config = Parse(File.ReadAllText(jsonFilePath));
                    if (Validate(Config, jsonFilePath))
                    {
                        characters.Add(Config);
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[Error] Could not load {jsonFilePath}: {e.Message}");
                }
            }
        }
        else
        {
            Debug.LogError("Could not find folder 'Ch' at: " + Application.streamingAssetsPath);
        }

    }   
    
    // JsonUtility can not choose a subclass, so read CharacterType first and then read the file as that class.
    // A new character class needs a new case here.
    private CharacterInfo Parse(string json)
    {
        string type = JsonUtility.FromJson<CharacterInfo>(json)?.CharacterType;
        switch (type?.Trim().ToLowerInvariant())
        {
            case "player":   return JsonUtility.FromJson<PlayerInfo>(json);
            case "customer": return JsonUtility.FromJson<CustomerInfo>(json);
            case "resident": return JsonUtility.FromJson<ResidentInfo>(json);
            case "npc":      return JsonUtility.FromJson<NpcInfo>(json);
            default: throw new System.Exception($"unknown CharacterType '{type}', use player, customer, resident or npc");
        }
    }

    private bool Validate(CharacterInfo config, string filePath)
    {
        //character setting validation
        bool isValid = true;
        List<string> errors = new List<string>();
        config.Validate(errors);
        if (config is ResidentInfo resident && !string.IsNullOrEmpty(resident.householdId)
            && !households.Exists(h => h.id == resident.householdId))
        {
            errors.Add($"householdId '{resident.householdId}' is not in households.json");
        }
        foreach (string error in errors)
        {
            Debug.LogError($"[Error] {error} in: {filePath}");
            isValid = false;
        }
        if (!string.IsNullOrEmpty(config.folderName))
        {
            if (Path.GetFileName(Path.GetDirectoryName(filePath)) != config.folderName)
            {
                Debug.LogError($"[Error] folderName '{config.folderName}' does not match its directory: {filePath}");
                isValid = false;
            }
            if (loadedFolderPath.Contains(config.folderName))
            {
                Debug.LogError($"[Error] Duplicate folderName '{config.folderName}' found in: {filePath}");
                isValid = false;
            }
        }
        
        // image validation
        HashSet<string> states = new HashSet<string>();
        foreach(ImageInfo i in config.Images)
        {
            if (!string.IsNullOrEmpty(i.state))
            {
                if (states.Contains(i.state))
                {
                    Debug.LogError($"[Error] Duplicate image state '{i.state}' found in character '{config.name}'");
                    isValid = false;
                }
                else
                {
                    states.Add(i.state);
                }
            }
            else
            {
                Debug.LogError($"[Error] Image state missing for character '{config.name}'");
                isValid = false;
            }

            if (string.IsNullOrEmpty(i.spriteSheetFileName))
            {
                Debug.LogError($"[Error] Missing spriteSheetFileName for state '{i.state}' in character '{config.name}'");
                isValid = false;
            }

            if(!string.IsNullOrEmpty(config.folderName) && !string.IsNullOrEmpty(i.spriteSheetFileName))
            {
                if(!ImageCheck(config.folderName, i.spriteSheetFileName))
                {
                    Debug.LogError($"[Error] Image with name '{i.spriteSheetFileName} can not be found in {config.folderName}'");
                    isValid = false;
                }
            }


            if (i.isAnimation && (i.frames == null || i.frames.Count == 0))
            {
                Debug.LogError($"[Error] isAnimation is true, but there are no frames in state '{i.state}' of character '{config.name}'");
                isValid = false;
            }

            if (i.frames != null)
            {
                foreach(FrameData f in i.frames)
                {
                    if (f.width <= 0 || f.height <= 0)
                    {
                        Debug.LogError($"[Error] Invalid or missing width/height in frame for state '{i.state}'");
                        isValid = false;
                    }
                    if (i.isAnimation)
                    {
                        if (f.durationInSeconds <= 0)
                        {
                            Debug.LogError($"[Error] isAnimation is true, but durationInSeconds is missing or 0 in state '{i.state}'");
                            isValid = false;
                        }
                    }
                    else
                    {
                        if (f.durationInSeconds > 0)
                        {
                            f.durationInSeconds = 0;
                        }
                    }
                }
            }
        }
        if (isValid) loadedFolderPath.Add(config.folderName);
        return isValid;
    }

    private bool ImageCheck(string folderPath, string imgName)
    {
        bool isValid = true;
        string imgPath = Path.Combine(Application.streamingAssetsPath, "Ch", folderPath, imgName);
        if (!File.Exists(imgPath)) { isValid = false; }
        return isValid;
    }
}