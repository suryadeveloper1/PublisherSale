using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Section 2 - two of the seven causes, checked against this project while it
/// runs: what is actually in the build settings, and which paths are writable.
/// </summary>
public class Q57LivePanel : LabPanel
{
    public override string TabName { get { return "Check this project"; } }

    Transform _scenes;
    Text _sceneCount, _dataPath, _persistPath, _dataResult, _persistResult, _verdict;

    protected override void Build()
    {
        BuildScenes();
        BuildPaths();
        ReadScenes();
        TestPaths();
    }

    void BuildScenes()
    {
        var card = LabUI.Card(Root, "S", "Cause one, answered: what is actually in Build Settings", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);
        _sceneCount = LabUI.CardNote(card, "");

        LabUI.Chip(card, "Read the build list", 28, LabUI.CardTop, 230, 46, LabTheme.Blue, ReadScenes).AsAction();

        LabUI.Label(card, "note",
            "SceneManager.sceneCountInBuildSettings and SceneUtility.GetScenePathByBuildIndex are readable at " +
            "runtime, so a build can tell you what it contains.",
            LabTheme.Small, LabTheme.InkDim).At(274, LabUI.CardTop + 8f, 700, 44);

        _scenes = LabUI.NewRect(card, "List").At(28, LabUI.CardTop + 66f, 900, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 66f, W - 1024, 250);
    }

    void BuildPaths()
    {
        var card = LabUI.Card(Root, "P", "Cause four, answered: which path can actually be written to", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Blue).At(0, 0, W, 3);

        LabUI.Chip(card, "Try writing to both", 28, LabUI.CardTop, 240, 46, LabTheme.Blue, TestPaths).AsAction();

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 62f, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Application.dataPath", 20, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        _dataPath = LabUI.Label(a.transform, "p", "", 14, LabTheme.InkDim).At(24, 50, cw - 48, 44);
        _dataResult = LabUI.Label(a.transform, "r", "", 18, LabTheme.Ink).At(24, 100, cw - 48, 86);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop + 62f, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Application.persistentDataPath", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 26);
        _persistPath = LabUI.Label(b.transform, "p", "", 14, LabTheme.InkDim).At(24, 50, cw - 48, 44);
        _persistResult = LabUI.Label(b.transform, "r", "", 18, LabTheme.Ink).At(24, 100, cw - 48, 86);

        LabUI.Label(card, "f",
            "In the Editor both usually work, which is exactly why this bug survives to the build. On Android and " +
            "iOS the first is read-only, and on desktop it sits inside the app folder - so an update wipes it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 292, W - 56, 56);
    }

    void ReadScenes()
    {
        int n = SceneManager.sceneCountInBuildSettings;
        _sceneCount.text = n + " scene" + (n == 1 ? "" : "s") + " in Build Settings";

        BeginPool();
        int shown = Mathf.Min(n, 11);
        for (int i = 0; i < shown; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            var t = PoolText(_scenes);
            t.text = i + "    " + path;
            t.fontSize = 16;
            t.color = LabTheme.InkMid;
            t.alignment = TextAnchor.MiddleLeft;
            t.At(0, i * 22f, 900, 20);
        }
        if (n > shown)
        {
            var more = PoolText(_scenes);
            more.text = "... and " + (n - shown) + " more";
            more.fontSize = 16; more.color = LabTheme.InkDim;
            more.alignment = TextAnchor.MiddleLeft;
            more.At(0, shown * 22f, 900, 20);
        }
        EndPool();

        string current = SceneManager.GetActiveScene().name;
        bool listed = false;
        for (int i = 0; i < n; i++)
            if (SceneUtility.GetScenePathByBuildIndex(i).Contains(current)) listed = true;

        _verdict.text = n == 0
            ? LabTheme.Tag(LabTheme.Red) + "<b>Nothing is in Build Settings.</b></color>\n\n" +
              "Every LoadScene call in this project would fail in a build. In the Editor they work, because the " +
              "Editor can load any scene in the project - which is precisely why this is cause number one."
            : listed
            ? LabTheme.Tag(LabTheme.Green) + "<b>This scene is in the list.</b></color>\n\n" +
              "So it would load in a build. Check the same thing for every scene you load by name - and remember " +
              "that a scene can be in the list with its tick off, which counts as not being there."
            : LabTheme.Tag(LabTheme.Amber) + "<b>This scene (" + current + ") is not in the list.</b></color>\n\n" +
              "It runs perfectly in the Editor and would not exist in a build. That is exactly the shape of this " +
              "whole question: the Editor is more forgiving than the thing you ship.";
    }

    void TestPaths()
    {
        _dataPath.text = Application.dataPath;
        _persistPath.text = Application.persistentDataPath;
        _dataResult.text = TryWrite(Application.dataPath, out bool okA);
        _dataResult.color = okA ? LabTheme.Amber : LabTheme.Red;
        _persistResult.text = TryWrite(Application.persistentDataPath, out bool okB);
        _persistResult.color = okB ? LabTheme.Green : LabTheme.Red;
    }

    static string TryWrite(string dir, out bool ok)
    {
        ok = false;
        try
        {
            string f = Path.Combine(dir, "q57_write_test.tmp");
            File.WriteAllText(f, "test");
            File.Delete(f);
            ok = true;
            return "writable here";
        }
        catch (Exception e)
        {
            return "not writable: " + e.GetType().Name;
        }
    }
}
