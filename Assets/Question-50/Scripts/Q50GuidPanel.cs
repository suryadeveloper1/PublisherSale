using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the GUID chain, read out of this project's own files while it
/// runs. Nothing here is a diagram.
/// </summary>
public class Q50GuidPanel : LabPanel
{
    public override string TabName { get { return "Read your own .meta"; } }

    Text _metaPath, _metaText, _guid, _sceneLine, _verdict;

    protected override void Build()
    {
        BuildChain();
        BuildLive();
        Read();
    }

    void BuildChain()
    {
        var card = LabUI.Card(Root, "C", "Every reference in Unity is a GUID, not a path", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float bw = 380f, gap = 70f;
        Node(card, 28,                     bw, LabTheme.Blue,  "Red.mat", "the asset itself");
        Wire(card, 28 + bw, gap, "described by");
        Node(card, 28 + bw + gap,          bw, LabTheme.Cyan,  "Red.mat.meta", "guid: 4f2a9c...");
        Wire(card, 28 + (bw + gap) * 2f - gap, gap, "referred to by");
        Node(card, 28 + (bw + gap) * 2f,   bw, LabTheme.Green, "Player.prefab", "\"my material: 4f2a9c...\"");

        LabUI.Label(card, "f",
            "<b>So the .meta file is not a side effect. It is the identity.</b>  Leave it out of a commit and the " +
            "next person's Unity generates a new GUID for that asset - and every reference to it, in every prefab " +
            "and every scene, becomes <b>Missing</b>. Nothing is corrupt; the pointers simply lead nowhere.",
            LabTheme.Body, LabTheme.InkMid).At(28, 202, W - 56, 56);
    }

    void Node(Transform card, float x, float w, Color c, string name, string sub)
    {
        var box = LabUI.Round(card, "N", c.A(0.12f), LabUI.CardRadius).At(x, LabUI.CardTop, w, 92);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, w - 48, 26);
        LabUI.Label(box.transform, "s", sub, LabTheme.Small, LabTheme.InkMid).At(24, 52, w - 48, 26);
    }

    void Wire(Transform card, float x, float gap, string label)
    {
        LabUI.Box(card, "w", LabTheme.Line).At(x + 10f, LabUI.CardTop + 46f, gap - 20f, 2);
        LabUI.Label(card, "wl", label, LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleCenter)
            .At(x - 20f, LabUI.CardTop + 52f, gap + 40f, 20);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And here is that chain, in this project, right now", 0, 292, W, 488);

        LabUI.Chip(card, "Read it again", 28, LabUI.CardTop, 180, 46, LabTheme.Blue, Read).AsAction();

        LabUI.Label(card, "pk", "THE META FILE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 62f, 900, 18);
        _metaPath = LabUI.Label(card, "p", "", 15, LabTheme.Cyan).At(28, LabUI.CardTop + 84f, 900, 26);

        var box = LabUI.Round(card, "M", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 116f, 900, 150);
        _metaText = LabUI.Label(box.transform, "m", "", 16, LabTheme.Ink).At(20, 16, 860, 120);

        LabUI.Label(card, "gk", "THE GUID INSIDE IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 282f, 900, 18);
        _guid = LabUI.Label(card, "g", "", 26, LabTheme.Amber, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 304f, 900, 36);

        LabUI.Label(card, "sk", "AND THE SAME GUID, FOUND INSIDE THE SCENE FILE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 348f, 900, 18);
        _sceneLine = LabUI.Label(card, "s", "", 16, LabTheme.Green).At(28, LabUI.CardTop + 370f, 900, 40);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 62f, W - 1024, 350);
    }

    void Read()
    {
        string metaPath = Path.Combine(Application.dataPath, "Question-50/Scripts/Q50Lab.cs.meta");
        string scenePath = Path.Combine(Application.dataPath, "Question-50/Question-50.unity");

        _metaPath.text = metaPath;

        if (!File.Exists(metaPath))
        {
            _metaText.text = "(not found - this reads the project folder, so it only works in the Editor)";
            _guid.text = "-";
            _sceneLine.text = "";
            _verdict.text = "This panel reads files out of the Assets folder, which exists in the Editor and not in " +
                            "a build. That is fine - the point is what is in them.";
            return;
        }

        string meta = File.ReadAllText(metaPath);
        _metaText.text = meta.Length > 400 ? meta.Substring(0, 400) : meta;

        var m = Regex.Match(meta, @"guid:\s*([0-9a-f]{32})");
        string guid = m.Success ? m.Groups[1].Value : null;
        _guid.text = guid ?? "(no guid found)";

        if (guid == null || !File.Exists(scenePath))
        {
            _sceneLine.text = "(scene file not found)";
            return;
        }

        string scene = File.ReadAllText(scenePath);
        int idx = scene.IndexOf(guid);
        if (idx < 0)
        {
            _sceneLine.text = "(not referenced in this scene)";
            _verdict.text = "The GUID was not found in the scene file, which would mean this script is not attached " +
                            "to anything in it.";
            return;
        }

        int start = scene.LastIndexOf('\n', idx) + 1;
        int end = scene.IndexOf('\n', idx);
        if (end < 0) end = scene.Length;
        _sceneLine.text = scene.Substring(start, end - start).Trim();

        _verdict.text =
            LabTheme.Tag(LabTheme.Green) + "<b>That is the whole reference system.</b></color>\n\n" +
            "The scene does not say \"Q50Lab.cs\". It says that GUID - and Unity looks up which file currently " +
            "carries it.\n\n" +
            "Which is why <b>renaming or moving an asset from Explorer breaks things</b> and doing it from inside " +
            "Unity does not: Unity moves the .meta with it, so the GUID travels and every reference still resolves.\n\n" +
            "And why <b>.meta files must be committed</b>. Without one, the next person's Unity mints a fresh GUID, " +
            "and every prefab and scene that pointed at the old one shows Missing.\n\n" +
            "<b>Six minutes, on your own project:</b> turn on hidden files, open any .mat.meta in a text editor, " +
            "note the guid, then open a prefab that uses it in the same editor. The same string is in both.";
    }
}
