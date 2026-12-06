using UnityEngine;

// The Game's "Real" graphics toggle
public class DeviceTier : MonoBehaviour
{
    public const int Low = 0, Mid = 1, High = 2;   // tiers, as saved in "tier_override"
    static readonly string[] TierNames = { "Low", "Mid", "High" };

    public static int Current { get; private set; } = Mid; // read by PerformanceMode, which sets the frame rate and render scale

    void Awake()
    {
        Current = Mathf.Clamp(PlayerPrefs.GetInt("tier_override", Detect()), Low, High);
        QualitySettings.SetQualityLevel(QualityIndex(Current), true);
        // frame rate is set by PerformanceMode.Start (runs after this Awake), so the tier and the High FPS toggle can't overwrite each other
        Debug.Log($"tier={QualitySettings.names[QualitySettings.GetQualityLevel()]} ram={SystemInfo.systemMemorySize}MB cores={SystemInfo.processorCount}");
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
