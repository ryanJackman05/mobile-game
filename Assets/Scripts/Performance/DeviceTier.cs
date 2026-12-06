using UnityEngine;

// The Game's "Real" graphics toggle
public class DeviceTier : MonoBehaviour
{
    public const int Low = 0, Mid = 1, High = 2;   // tiers, as saved in "tier_override"
    static readonly string[] TierNames = { "Low", "Mid", "High" };

    void Awake()
    {
        int tier = Mathf.Clamp(PlayerPrefs.GetInt("tier_override", Detect()), Low, High);
        QualitySettings.SetQualityLevel(QualityIndex(tier), true);
        Application.targetFrameRate = tier == Low ? 30 : 60;
        Debug.Log($"tier={QualitySettings.names[QualitySettings.GetQualityLevel()]}");
    }

    // Quality Settings also holds a "PC" level, so look the tier up by name instead of assuming its index.
    static int QualityIndex(int tier)
    {
        int i = System.Array.IndexOf(QualitySettings.names, TierNames[tier]);
        return i >= 0 ? i : QualitySettings.GetQualityLevel();
    }

    static int Detect()
    {
        int ram = SystemInfo.systemMemorySize;   // MB
        int cores = SystemInfo.processorCount;
        if (ram >= 8192 && cores >= 8) return High;
        if (ram >= 4096 && cores >= 6) return Mid;
        return Low;
    }
}
