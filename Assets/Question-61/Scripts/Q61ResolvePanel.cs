using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the recovery technique, working. It reads the GUIDs this scene
/// asks for and looks each one up in the project's real .meta files.
/// </summary>
public class Q61ResolvePanel : LabPanel
{
    public override string TabName { get { return "Resolve a GUID"; } }

    Transform _rows;
    Text _summary, _verdict;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "R", "Every script GUID this scene asks for, looked up in the project", 0, 0, W, 500);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);
        _summary = LabUI.CardNote(card, "");

        LabUI.Chip(card, "Resolve them", 28, LabUI.CardTop, 220, 46, LabTheme.Blue, Resolve).AsAction();
        LabUI.Label(card, "n",
            "This is the recovery technique itself: pull the GUID out of the asset that is complaining, and search " +
            "the project's .meta files for it.",
            LabTheme.Small, LabTheme.InkDim).At(264, LabUI.CardTop + 8f, 700, 44);

        LabUI.Hairline(card, 28, LabUI.CardTop + 62f, W - 56);
        LabUI.Label(card, "h1", "GUID THE SCENE ASKS FOR", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop + 74f, 400, 18);
        LabUI.Label(card, "h2", "WHICH .meta FILE HAS IT",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(468, LabUI.CardTop + 74f, W - 524, 18);

        _rows = LabUI.NewRect(card, "Rows").At(28, LabUI.CardTop + 100f, W - 56, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 420, W - 56, 66);

        BuildHow();
        Resolve();
    }

    void BuildHow()
    {
        var card = LabUI.Card(Root, "H", "The same procedure, when a prefab is already broken", 0, 524, W, 256);

        float cw = (W - 56f - 24f) / 3f;
        Step(card, 28, cw, LabTheme.Blue, "1", "Open the prefab as text",
             "It is YAML. Find the line that reads m_Script: {fileID: 11500000, guid: a91f4c...}. That GUID is what " +
             "it is looking for.");
        Step(card, 28 + cw + 12f, cw, LabTheme.Amber, "2", "Search the project for that GUID",
             "In every .meta file. If you find it, the script simply moved and nothing is really broken - Unity will " +
             "reconnect on its own.");
        Step(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "3", "If it is nowhere, paste it back in",
             "Put the old GUID into the correct script's .meta file and refresh. Every prefab that referenced it " +
             "comes back at once.");

        LabUI.Label(card, "f",
            "That last step is the one worth knowing. Half a project's prefabs showing Missing looks like a " +
            "catastrophe and is usually one line in one file.",
            LabTheme.Body, LabTheme.InkMid).At(28, 206, W - 56, 44);
    }

    void Step(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 124);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 24, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, 28, 30);
        LabUI.Label(box.transform, "h", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 20, cw - 70, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Caption, LabTheme.InkMid).At(20, 52, cw - 40, 64);
    }

    void Resolve()
    {
        string root = Application.dataPath;
        string scenePath = Path.Combine(root, "..", SceneManager.GetActiveScene().path);

        var found = new List<string>();
        var names = new List<string>();

        try
        {
            // Build a guid -> file map out of the project's real .meta files.
            var map = new Dictionary<string, string>();
            var metas = Directory.GetFiles(root, "*.cs.meta", SearchOption.AllDirectories);
            for (int i = 0; i < metas.Length; i++)
            {
                var m = Regex.Match(File.ReadAllText(metas[i]), @"guid:\s*([0-9a-f]{32})");
                if (m.Success && !map.ContainsKey(m.Groups[1].Value))
                    map[m.Groups[1].Value] = metas[i].Substring(root.Length + 1).Replace(".meta", "");
            }

            string scene = File.ReadAllText(scenePath);
            foreach (Match m in Regex.Matches(scene, @"m_Script: \{fileID: \d+, guid: ([0-9a-f]{32})"))
            {
                string g = m.Groups[1].Value;
                if (found.Contains(g)) continue;
                found.Add(g);
                names.Add(map.ContainsKey(g) ? map[g] : "(no .meta in this project has this GUID)");
            }

            _summary.text = metas.Length + " script .meta files scanned";
        }
        catch (System.Exception e)
        {
            _summary.text = "could not read: " + e.GetType().Name;
        }

        BeginPool();
        for (int i = 0; i < found.Count && i < 10; i++)
        {
            var g = PoolText(_rows);
            g.text = found[i]; g.fontSize = 16; g.color = LabTheme.Amber;
            g.alignment = TextAnchor.MiddleLeft; g.fontStyle = FontStyle.Bold;
            g.At(0, i * 24f, 420, 22);

            bool ok = !names[i].StartsWith("(");
            var n = PoolText(_rows);
            n.text = names[i]; n.fontSize = 16; n.color = ok ? LabTheme.Green : LabTheme.Red;
            n.alignment = TextAnchor.MiddleLeft; n.fontStyle = FontStyle.Normal;
            n.At(440, i * 24f, W - 496, 22);
        }
        EndPool();

        int unresolved = 0;
        for (int i = 0; i < names.Count; i++) if (names[i].StartsWith("(")) unresolved++;

        _verdict.text = found.Count == 0
            ? "No script references found in this scene file - which would be unusual. This panel reads the Assets " +
              "folder, so it works in the Editor and not in a build."
            : unresolved == 0
            ? LabTheme.Tag(LabTheme.Green) + "<b>All " + found.Count + " resolved.</b></color>  Every GUID this " +
              "scene asks for is present in a .meta file in the project - which is exactly what \"nothing is " +
              "Missing\" means, expressed as a lookup rather than as a green tick."
            : LabTheme.Tag(LabTheme.Red) + "<b>" + unresolved + " unresolved.</b></color>  The scene is asking for " +
              "a GUID that no .meta file in this project carries. That is precisely what Missing (Mono Script) " +
              "is - and now you have the number to search for.";
    }
}
