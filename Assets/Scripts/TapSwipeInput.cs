using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class TapSwipeInput : MonoBehaviour
{
    public float swipeDp = 50f;     // distance in dp, not pixels
    public float tapMax = 0.3f;     // seconds
    public float holdMinTime = 0.1f; // Minimum time required for a long press

    public static float xAxisHold = 0;

    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Update()
    {
        if (LifecycleGuard.IsPaused) return; // PAUSE MENU CHECK

        GameManager.current.playerCar.currentTurn = 0;
        double now = InputState.currentTime; // same clock as Touch.startTime
        foreach (var t in Touch.activeTouches)
        {
            // Check for an ongoing hold
            if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
            {
                // If it's been held long enough. Measured against the current input time, not t.time:
                // t.time only updates when the touch sends an event, so a finger held still never passed holdMinTime.
                if (now - t.startTime >= holdMinTime)
                {
                    int lr = t.screenPosition.x > Screen.width * 0.5f ? 1 : -1;
                    GameManager.current.playerCar.currentTurn = lr;
                }
                continue; // Keep skipping the rest of the loop for active touches
            }
            
            float px = swipeDp * Mathf.Max(Screen.dpi, 160f) / 160f;
            Vector2 d = t.screenPosition - t.startScreenPosition;
            
            //if (d.magnitude >= px) Debug.Log("Swiped " + d.normalized); // TODO - do I need to remove swipe detection for end-of-hold? (Refer to Lab 2A)
            //else if (t.time - t.startTime < tapMax) Debug.Log("Tap");
        }
    }
}