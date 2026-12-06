using UnityEngine;

public class MobileBootstrap : MonoBehaviour
{
    void Awake()
    {
        // Frame rate is set once by PerformanceMode in Boot (device tier + High FPS toggle).
        // Setting 60 here used to undo the Low tier's 30 fps cap every time the Game scene loaded (bug B2).
        // vSyncCount is ignored on Android; keep it at 0.
        QualitySettings.vSyncCount = 0;
        // Keep the screen on while the game is in the foreground.
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Debug.Log($"[Boot] {SystemInfo.deviceModel} | " +
                  $"{SystemInfo.operatingSystem} | " +
                  $"{SystemInfo.graphicsDeviceType} | " +
                  $"{Screen.width}x{Screen.height} @ {Screen.dpi} dpi");
    }
}