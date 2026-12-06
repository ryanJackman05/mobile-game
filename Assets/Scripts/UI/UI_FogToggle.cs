using UnityEngine;
using UnityEngine.UI;

// Menu toggle for distance fog. Wire the Toggle's On Value Changed to Toggle(bool).
public class UI_FogToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    void Start() => toggle.SetIsOnWithoutNotify(FogSetting.Enabled);

    public void Toggle(bool on) => FogSetting.Enabled = on;
}
