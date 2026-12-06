using System.Threading;
using UnityEngine;

// Lab 11A Part C test harness: a one-shot "boss" timer that must fire exactly once, never while paused,
// and never again after it has fired. Attach to an empty object, press Home at second 3, come back at second 10:
// Logcat shows one "Boss spawned" five seconds after Resume.
public class ResumeGuard : MonoBehaviour
{
    private CancellationTokenSource _cts = new();
    private bool _paused, _done;
    private void Start() => _ = BossTimerAsync(_cts.Token);
    private void OnDestroy() => _cts.Cancel();
    private void OnApplicationPause(bool paused)
    {
        if (paused == _paused) return;   // repeat, or launch (false)
        _paused = paused; _cts.Cancel(); _cts = new(); // stop awaits
        if (paused) { PlayerPrefs.Save(); return; }    // save state
        if (!_done) _ = BossTimerAsync(_cts.Token); // if not fired
    }
    private async Awaitable BossTimerAsync(CancellationToken ct)
    {
        try { await Awaitable.WaitForSecondsAsync(5f, ct); Spawn(); }
        catch (System.OperationCanceledException) { }   // on pause
    }
    private void Spawn() { _done = true; Debug.Log("Boss spawned"); }
}
