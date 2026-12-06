using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Writes the build date to Assets/Resources/build_date.txt before every player build,
// so BuildStamp can show it on the About / Build Info screen. Doesn't touch any build settings.
// The file is regenerated each build and is ignored by git.
public class BuildDateStamp : IPreprocessBuildWithReport
{
    const string AssetPath = "Assets/Resources/build_date.txt";

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
        File.WriteAllText(AssetPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport);
    }
}
