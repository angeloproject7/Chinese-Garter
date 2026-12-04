using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

/// <summary>
/// Tools > Chinese Garter > Run EditMode Tests: runs every EditMode test through the Unity Test
/// Framework and writes a plain-text report (one line per test + totals) to
/// Project_Submission/Week_15/AS3/evidence/editmode_test_results.txt. Used for AS3 evidence.
/// </summary>
public static class TestRunHook
{
    public const string ReportPath = "Project_Submission/Week_15/AS3/evidence/editmode_test_results.txt";

    [MenuItem("Tools/Chinese Garter/Run EditMode Tests")]
    public static void RunEditMode()
    {
        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new Writer());
        api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }));
        Debug.Log("[TestRunHook] EditMode tests started");
    }

    class Writer : ICallbacks
    {
        readonly StringBuilder lines = new StringBuilder();
        int passed, failed, skipped;

        public void RunStarted(ITestAdaptor testsToRun) { }

        public void TestStarted(ITestAdaptor test) { }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.HasChildren)
                return;
            string status = result.TestStatus.ToString().ToUpperInvariant();
            if (result.TestStatus == TestStatus.Passed) passed++;
            else if (result.TestStatus == TestStatus.Failed) failed++;
            else skipped++;
            lines.AppendLine(status + "  " + result.FullName + "  (" + result.Duration.ToString("0.000") + " s)");
            if (result.TestStatus == TestStatus.Failed)
                lines.AppendLine("      " + (result.Message ?? "").Replace("\n", "\n      "));
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Chinese Garter - EditMode test run");
            sb.AppendLine("Run at (local time): " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Unity: " + Application.unityVersion + "   App version: " + Application.version);
            sb.AppendLine("Totals: " + passed + " passed, " + failed + " failed, " + skipped + " skipped");
            sb.AppendLine();
            sb.Append(lines);
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, sb.ToString());
            Debug.Log("[TestRunHook] EditMode tests finished: " + passed + " passed, " + failed + " failed -> " + ReportPath);
        }
    }
}
