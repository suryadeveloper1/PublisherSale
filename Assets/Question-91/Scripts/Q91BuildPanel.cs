using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what a build script needs, read out of this project, and what
/// caching the Library folder is actually worth.
/// </summary>
public class Q91BuildPanel : LabPanel
{
    public override string TabName { get { return "Build as code"; } }

    protected override void Build()
    {
        BuildInputs();
        BuildCode();
    }

    void BuildInputs()
    {
        var card = LabUI.Card(Root, "I", "Everything the script needs is already in the project", 0, 0, W, 428);
        LabUI.CardNote(card, "read from this project");

        // ---- the scene list ----
        int n = SceneManager.sceneCountInBuildSettings;
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < n && i < 8; i++)
            sb.Append(i).Append("   ").Append(SceneUtility.GetScenePathByBuildIndex(i)).Append('\n');
        if (n > 8) sb.Append("and ").Append(n - 8).Append(" more");
        if (n == 0) sb.Append("No scenes in the build list.\nLoadScene would fail in a build.");

        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, 700, 300);
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, 700, 3);
        LabUI.Label(box.transform, "k", "SCENES IN THE BUILD  (" + n + ")", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 652, 18);
        LabUI.Label(box.transform, "v", sb.ToString(), 15, LabTheme.Ink, TextAnchor.UpperLeft)
            .At(24, 56, 652, 226);

        // ---- what caching is worth ----
        long lib = FolderSize(Path.GetFullPath(Path.Combine(Application.dataPath, "../Library")), 30000);

        var box2 = LabUI.Round(card, "L", LabTheme.Surface2, LabUI.CardRadius).At(760, LabUI.CardTop, 560, 300);
        LabUI.Box(box2.transform, "acc", LabTheme.Amber).At(0, 0, 560, 3);
        LabUI.Label(box2.transform, "k", "AND WHAT A CI CACHE WOULD HOLD", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 512, 18);
        LabUI.Label(box2.transform, "v",
            "Library folder on this machine\n" +
            "   " + (lib < 0 ? "not readable from here" : Pretty(lib)) + "\n\n" +
            "product   " + Application.productName + "\n" +
            "company   " + Application.companyName + "\n" +
            "version   " + Application.version + "\n" +
            "unity     " + Application.unityVersion,
            16, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 512, 220);

        LabUI.Label(card, "b",
            "<b>That is a fresh CI machine's first job</b>: rebuilding everything in Library from scratch - every " +
            "texture reimported, every shader recompiled. Cache it between runs, or put a <b>Unity Accelerator</b> " +
            "on the network, and a forty-five minute build becomes something like eight.\n\n" +
            "<b>And the scene list is not a detail either.</b>  A build script that hardcodes scene paths goes wrong " +
            "the first time somebody adds a level; one that reads EditorBuildSettings.scenes and filters by enabled " +
            "never does.",
            LabTheme.Body, LabTheme.InkMid).At(1352, LabUI.CardTop, W - 1408, 300);
    }

    static long FolderSize(string path, int maxFiles)
    {
        try
        {
            if (!Directory.Exists(path)) return -1;
            long total = 0;
            int seen = 0;
            var stack = new System.Collections.Generic.Stack<string>();
            stack.Push(path);
            while (stack.Count > 0 && seen < maxFiles)
            {
                string dir = stack.Pop();
                string[] files;
                try { files = Directory.GetFiles(dir); } catch (IOException) { continue; }
                for (int i = 0; i < files.Length && seen < maxFiles; i++)
                {
                    try { total += new FileInfo(files[i]).Length; } catch (IOException) { }
                    seen++;
                }
                string[] dirs;
                try { dirs = Directory.GetDirectories(dir); } catch (IOException) { continue; }
                for (int i = 0; i < dirs.Length; i++) stack.Push(dirs[i]);
            }
            return total;
        }
        catch (IOException) { return -1; }
    }

    static string Pretty(long b)
    {
        if (b >= 1024L * 1024L * 1024L) return (b / (1024f * 1024f * 1024f)).ToString("0.00") + " GB";
        if (b >= 1024L * 1024L) return (b / (1024f * 1024f)).ToString("0") + " MB";
        return (b / 1024f).ToString("0") + " KB";
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "A build becomes code, and stops being somebody's memory", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public static class Build\n" +
            "{\n" +
            "    public static void Android()          <color=#97A6BE>// -executeMethod Build.Android</color>\n" +
            "    {\n" +
            "        var opts = new BuildPlayerOptions\n" +
            "        {\n" +
            "            scenes = EditorBuildSettings.scenes.Where(s => s.enabled)\n" +
            "                                               .Select(s => s.path).ToArray(),\n" +
            "            target = BuildTarget.Android,\n" +
            "            locationPathName = \"build/game.apk\",\n" +
            "        };\n" +
            "\n" +
            "        PlayerSettings.bundleVersion = GetArg(\"-version\") ?? \"0.0.0\";\n" +
            "\n" +
            "        var r = BuildPipeline.BuildPlayer(opts);\n" +
            "        if (r.summary.result != BuildResult.Succeeded)\n" +
            "            EditorApplication.Exit(1);    <color=#FB7185>// so CI knows it failed</color>\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 940, 250);

        LabUI.Label(card, "b",
            "<b>The exit code is the line that matters most.</b>  Without it a failed build looks like a successful " +
            "one to the machine running it, and the broken artefact goes to QA.\n\n" +
            "<b>And then it runs headless:</b>\n\n" +
            "<b>Unity.exe -batchmode -quit -executeMethod Build.Android -version 1.4.2</b>\n\n" +
            "No editor window, no person. From there, any machine can make the build - which is the actual answer to " +
            "the question, and everything after it is refinement.",
            LabTheme.Body, LabTheme.InkMid).At(1000, LabUI.CardTop, W - 1056, 250);
    }
}
