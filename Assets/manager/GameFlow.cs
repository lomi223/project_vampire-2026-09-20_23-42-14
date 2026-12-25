using UnityEngine;
using UnityEngine.SceneManagement;

// The order of the game: title screen, shop day, night, next shop day...
// GameState.Current keeps money, items, staff, loans and the story while the scenes change.
public static class GameFlow
{
    // All three scenes have to be in the build list: menu Tools > Vampire > Add scenes to the build list
    public const string TitleScene = "Title";
    public const string ShopScene = "Shop";
    public const string NightScene = "Night";

    public static void ShowTitle()
    {
        Load(TitleScene);
    }

    public static void StartNight()
    {
        Load(NightScene);
    }

    public static void StartNextDay()
    {
        if (Load(ShopScene)) GameState.Current.day++;
    }

    // From the menu or after an ending
    public static void StartNewGame()
    {
        if (Load(ShopScene)) GameState.StartNewGame();
    }

    public static void LoadGame(SaveFile file)
    {
        if (Load(file.scene)) GameState.GoOnWith(file.state);
    }

    // The scene changes at the start of the next frame
    private static bool Load(string scene)
    {
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"[Error] Scene '{scene}' is not in the build list, use the menu Tools > Vampire > Add scenes to the build list");
            return false;
        }
        SceneManager.LoadScene(scene);
        return true;
    }
}
