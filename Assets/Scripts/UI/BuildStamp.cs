using UnityEngine;
using TMPro;

// About / Build Info label: game title, version, build date and device.
// The build date is written to Resources/build_date.txt by Editor/BuildDateStamp.cs at build time.
public class BuildStamp : MonoBehaviour
{
    public TMP_Text label;
    public string gameTitle = "Ride or Die";

    const string BuildDateResource = "build_date";

    void Start()
    {
        string guid = Application.buildGUID;
        string id = guid.Length >= 8 ? guid.Substring(0, 8) : guid;
        double hz = Screen.currentResolution.refreshRateRatio.value;
        string built = BuildDate();
        label.text =
            $"{gameTitle}\n"
            + $"v{Application.version} ({id})  built {built}\n"
            + $"{SystemInfo.deviceModel}\n"
            + $"{SystemInfo.operatingSystem}\n"
            + $"{SystemInfo.systemMemorySize} MB RAM  "
            + $"{Screen.width}x{Screen.height} @ {hz:0} Hz";
        Debug.Log($"build={Application.version}/{id} built={built}");
    }

    static string BuildDate()
    {
        var file = Resources.Load<TextAsset>(BuildDateResource);
        if (file != null) return file.text.Trim();
        return Application.isEditor ? "in Editor" : "unknown";
    }
}
