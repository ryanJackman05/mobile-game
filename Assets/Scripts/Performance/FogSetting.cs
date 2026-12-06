using UnityEngine;
using UnityEngine.SceneManagement;

// Player setting for distance fog (on by default). Each scene authors its own fog in Lighting settings;
// when the player turns fog off, it's switched off on every scene load (and immediately when toggled).
public static class FogSetting
{
    const string Key = "fog";

    public static bool Enabled
    {
        get => PlayerPrefs.GetInt(Key, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
            Apply();
        }
    }

    static bool sceneFog; // the fog state the current scene was authored with

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (_, _) => { sceneFog = RenderSettings.fog; Apply(); };
        sceneFog = RenderSettings.fog;
        Apply();
    }

    static void Apply() => RenderSettings.fog = sceneFog && Enabled;
}
