using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Tools > Chinese Garter > Build Android APK
/// Builds the enabled build scenes (MainMenu, Game) to Builds/Android/ChineseGarter.apk using
/// the Android SDK/NDK/JDK bundled with the editor, and writes Builds/Android/build_result.txt.
/// Switches the active build target to Android if needed (takes a while the first time).
/// </summary>
public static class AndroidBuild
{
    public const string OutputDir = "Builds/Android";
    public const string ApkPath = OutputDir + "/ChineseGarter.apk";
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
                   "\noutput=" + sum.outputPath + "\nsizeBytes=" + sum.totalSize +
                   "\nerrors=" + sum.totalErrors + "\nwarnings=" + sum.totalWarnings +
                   "\ntime=" + sum.totalTime + "\nunity=" + Application.unityVersion +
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
