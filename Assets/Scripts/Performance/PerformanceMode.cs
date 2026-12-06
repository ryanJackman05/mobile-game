using UnityEngine;
using UnityEngine.Rendering.Universal;

// should still work on top of the deviceTier toggle
public enum PerfMode {Balanced = 0, HighFPS = 1, LowFPS = 2};
public class PerformanceMode : MonoBehaviour
{
    const string Key = "perf_mode";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() => Apply((PerfMode)PlayerPrefs.GetInt(Key, 0));

    // Update is called once per frame
    // The one place that sets frame rate and render scale, from the device tier plus the High FPS toggle.
    // Low tier (e.g. the A13): a steady 30 fps instead of alternating between 60 and 30 pacing (bug B2),
    // and a lower render scale because it's GPU-bound (bug B1). High FPS mode trades more resolution for 60.
    public void Apply(PerfMode mode) // wire to a UI toggle
    {
        bool high = mode == PerfMode.HighFPS;
        bool lowTier = DeviceTier.Current == DeviceTier.Low;

        Application.targetFrameRate = lowTier ? (high ? 60 : 30) : (high ? 120 : 60);
        var urp = UniversalRenderPipeline.asset;
        if (urp != null) urp.renderScale = lowTier ? (high ? .7f : .8f) : (high ? .75f : 1f);

        PlayerPrefs.SetInt(Key, (int)mode);
        PlayerPrefs.Save();
        Debug.Log($"perf_mode={mode}, tier={DeviceTier.Current}, fps={Application.targetFrameRate}, scale={(urp != null ? urp.renderScale : 1f)}");
    }
    
    public void SetHighFps(bool on) =>
        Apply(on ? PerfMode.HighFPS : PerfMode.Balanced);

}
