using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Tools > Chinese Garter > Build Android APK
/// Builds the enabled build scenes (MainMenu, Game) to
/// Build/Asset/ChineseGarter_v{version}_Android.apk (version = Player Settings > Version, e.g.
/// ChineseGarter_v1.0.0_Android.apk) using the Android SDK/NDK/JDK bundled with the editor, and
/// writes Build/Asset/build_result.txt. The installed app's name is Player Settings > Product Name.
/// Switches the active build target to Android if needed (takes a while the first time).
/// </summary>
public static class AndroidBuild
{
    public const string OutputDir = "Build/Asset";
    public const string ApkDir = "Build/Asset";  // required release folder at the project root (not Unity's Assets/)

    /// <summary>Recognisable file name: ChineseGarter_v1.0.0_Android.apk.</summary>
    public static string ApkPath
    {
        get { return ApkDir + "/ChineseGarter_v" + PlayerSettings.bundleVersion + "_Android.apk"; }
    }
    public const string ResultPath = OutputDir + "/build_result.txt";

    [MenuItem("Tools/Chinese Garter/Build Android APK")]
    public static void BuildMenu()
    {
        Build();
    }

    /// <summary>Runs the build on the next editor tick (safe to trigger from automation).</summary>
    public static string BuildDeferred()
    {
        Directory.CreateDirectory(OutputDir);
        File.WriteAllText(ResultPath, "RUNNING\n");
        EditorApplication.delayCall += Build;
        return "scheduled";
    }

    public static void Build()
    {
        Directory.CreateDirectory(OutputDir);
        Directory.CreateDirectory(ApkDir);

        var scenes = new System.Collections.Generic.List<string>();
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            if (s.enabled) scenes.Add(s.path);

        EditorUserBuildSettings.buildAppBundle = false;

        var options = new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = ApkPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        string text;
        try
        {
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary sum = report.summary;
            text = "result=" + sum.result + "\nscenes=" + string.Join(", ", scenes) +
                   "\noutput=" + sum.outputPath + "\nsizeBytes=" + (File.Exists(ApkPath) ? new FileInfo(ApkPath).Length : 0) +
                   " (APK on disk; BuildReport totalSize " + sum.totalSize + ")" +
                   "\nerrors=" + sum.totalErrors + "\nwarnings=" + sum.totalWarnings +
                   "\ntime=" + sum.totalTime + "\nunity=" + Application.unityVersion +
                   "\nproductName=" + PlayerSettings.productName + "\nversion=" + PlayerSettings.bundleVersion +
                   "\nversionCode=" + PlayerSettings.Android.bundleVersionCode +
                   "\napplicationId=" + PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android) + "\n";
            foreach (BuildStep step in report.steps)
                foreach (BuildStepMessage m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        text += "ERROR: " + m.content + "\n";
        }
        catch (System.Exception e)
        {
            text = "result=Exception\n" + e;
        }

        File.WriteAllText(ResultPath, text);
        Debug.Log("[AndroidBuild] " + text);
    }
}
