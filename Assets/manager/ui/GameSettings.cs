using UnityEngine;

// What the player chose on the settings page. Saved on the computer, so it is still there the next time.
// The look is saved by UiPack.
public static class GameSettings
{
    private const string VolumeKey = "volume";
    private const string BackgroundKey = "pauseInBackground";

    // 0 to 100, for every sound in the game
    public static int Volume
    {
        get => PlayerPrefs.GetInt(VolumeKey, MenuData.Current.settings.volume);
        set
        {
            PlayerPrefs.SetInt(VolumeKey, Mathf.Clamp(value, 0, 100));
            Apply();
        }
    }

    public static bool PauseInBackground
    {
        get => PlayerPrefs.GetInt(BackgroundKey, MenuData.Current.settings.pauseInBackground ? 1 : 0) == 1;
        set => PlayerPrefs.SetInt(BackgroundKey, value ? 1 : 0);
    }

    // Unity remembers this one itself. Changes nothing in the editor.
    public static bool FullScreen
    {
        get => Screen.fullScreen;
        set
        {
            Resolution display = Screen.currentResolution;
            if (value) Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(display.width * 3 / 4, display.height * 3 / 4, FullScreenMode.Windowed);
        }
    }

    // Call once when the game starts
    public static void Apply()
    {
        AudioListener.volume = Volume / 100f;
    }

    // Back to the values in menu.json
    public static void Reset()
    {
        PlayerPrefs.DeleteKey(VolumeKey);
        PlayerPrefs.DeleteKey(BackgroundKey);
        Apply();
    }
}
