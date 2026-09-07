using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the problem a ScriptableObject exists to solve.
///
/// Left: the numbers live inside every prefab, so changing them means opening
/// every prefab. Right: the numbers live in one asset and everybody reads it.
/// </summary>
public class Q9CopiesPanel : LabPanel
{
    public override string TabName { get { return "One copy, or thirty"; } }

    const int Copies = 3;
    const int Hidden = 27;      // "and 27 more in the project"

    readonly int[] _prefabDamage = new int[Copies];
    int _assetDamage;
    int _filesOpened;

    readonly Text[] _prefabVal = new Text[Copies];
    readonly Image[] _prefabBox = new Image[Copies];
    readonly Text[] _sharedVal = new Text[Copies];
    Text _assetVal, _story, _leftNote, _rightNote;

    protected override void Build()
    {
        BuildWithout();
        BuildWith();
        BuildStory();
        Reset();
    }

    void BuildWithout()
    {
        var card = LabUI.Card(Root, "Without", "Without a ScriptableObject", 0, 0, 884, 470);
        _leftNote = LabUI.CardNote(card, "");

        for (int i = 0; i < Copies; i++)
        {
            int idx = i;
            float y = 112 + i * 100;

            _prefabBox[i] = LabUI.Round(card, "p", LabTheme.Surface2, 10).At(28, y, 828, 88);
            var h = _prefabBox[i].transform;

            LabUI.Label(h, "n", "Goblin" + (i == 0 ? "" : "_" + (i + 1)) + ".prefab", 18, LabTheme.Ink,
                        TextAnchor.UpperLeft, FontStyle.Bold).At(20, 16, 300, 24);
            LabUI.Label(h, "s", "its own copy of the numbers", LabTheme.Caption, LabTheme.InkDim)
                .At(20, 44, 300, 20);

            LabUI.Label(h, "dl", "damage", LabTheme.Caption, LabTheme.InkDim).At(340, 18, 100, 18);
            _prefabVal[i] = LabUI.Label(h, "dv", "", 26, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(340, 38, 100, 34);

            LabUI.Label(h, "sl", "speed", LabTheme.Caption, LabTheme.InkDim).At(460, 18, 100, 18);
            LabUI.Label(h, "sv", "3", 26, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(460, 38, 100, 34);

            LabUI.Chip(card, "open it and set damage 12", 596, y + 22, 240, 44, LabTheme.Red,
                       () => EditPrefab(idx), 15).AsAction();
        }

        LabUI.Label(card, "more", "...and " + Hidden + " more enemy prefabs in the project, each with its own copy",
                    LabTheme.Small, LabTheme.Red).At(28, 424, 828, 30);
    }

    void BuildWith()
    {
        var card = LabUI.Card(Root, "With", "With a ScriptableObject", 908, 0, 884, 470);
        _rightNote = LabUI.CardNote(card, "");

        var asset = LabUI.Round(card, "a", LabTheme.Green.A(0.14f), 10).At(28, 100, 828, 108);
        LabUI.Label(asset.transform, "n", "GoblinStats.asset", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, 400, 26);
        LabUI.Label(asset.transform, "s", "one file in the project - not inside any prefab",
                    LabTheme.Caption, LabTheme.InkDim).At(20, 48, 400, 20);

        LabUI.Label(asset.transform, "dl", "damage", LabTheme.Caption, LabTheme.InkDim).At(440, 20, 100, 18);
        _assetVal = LabUI.Label(asset.transform, "dv", "", 30, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(440, 42, 100, 38);
        LabUI.Label(asset.transform, "sl", "speed", LabTheme.Caption, LabTheme.InkDim).At(560, 20, 100, 18);
        LabUI.Label(asset.transform, "sv", "3", 30, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(560, 42, 100, 38);

        LabUI.Chip(card, "set damage 12", 690, 122, 150, 44, LabTheme.Green, EditAsset, 15).AsAction();

        for (int i = 0; i < Copies; i++)
        {
            float y = 246 + i * 60;
            LabUI.Box(card, "line", LabTheme.Line).At(70, y - 14, 2, 14);

            var row = LabUI.Round(card, "g", LabTheme.Surface2, 8).At(28, y, 828, 48);
            LabUI.Label(row.transform, "n", "Goblin" + (i == 0 ? "" : "_" + (i + 1)) + ".prefab", 17, LabTheme.Ink,
                        TextAnchor.MiddleLeft).At(20, 0, 400, 48);
            LabUI.Label(row.transform, "r", "reads GoblinStats.asset", LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.MiddleLeft).At(340, 0, 300, 48);
            _sharedVal[i] = LabUI.Label(row.transform, "v", "", 22, LabTheme.Green,
                                        TextAnchor.MiddleRight, FontStyle.Bold).At(600, 0, 208, 48);
        }

        LabUI.Label(card, "more", "...and the other " + Hidden + " read the same file. One edit reaches all of them.",
                    LabTheme.Small, LabTheme.Green).At(28, 424, 828, 30);
    }

    void BuildStory()
    {
        var card = LabUI.Card(Root, "Story", "The whole point, in one sentence", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "<b>A ScriptableObject is an object that lives in the project as an asset, not in a scene.</b> " +
            "No Transform, no Update - just a box of data you can fill in the Inspector.\n\n" +
            "Take the numbers out of the prefab and put them in one asset, and the prefabs stop owning copies. " +
            "They hold a reference instead. That is the entire idea, and everything else about ScriptableObjects " +
            "follows from it.\n\n" +
            "It also means one copy in memory rather than one per enemy.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        _story = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 160);
        LabUI.Chip(card, "Start over", 960, 232, 200, 42, LabTheme.Ink, Reset, 16).AsAction();
    }

    // =========================================================================
    void EditPrefab(int i)
    {
        if (_prefabDamage[i] == 12) return;
        _prefabDamage[i] = 12;
        _filesOpened++;
        Refresh();
    }

    void EditAsset()
    {
        if (_assetDamage == 12) return;
        _assetDamage = 12;
        _filesOpened++;
        Refresh();
    }

    void Reset()
    {
        for (int i = 0; i < Copies; i++) _prefabDamage[i] = 10;
        _assetDamage = 10;
        _filesOpened = 0;
        Refresh();
    }

    public override void OnShow() { Reset(); }

    void Refresh()
    {
        int done = 0;
        for (int i = 0; i < Copies; i++)
        {
            _prefabVal[i].text = _prefabDamage[i].ToString();
            bool updated = _prefabDamage[i] == 12;
            if (updated) done++;
            _prefabVal[i].color = updated ? LabTheme.Green : LabTheme.Red;
            _prefabBox[i].color = updated ? LabTheme.Green.A(0.10f) : LabTheme.Surface2;
        }

        _assetVal.text = _assetDamage.ToString();
        for (int i = 0; i < Copies; i++) _sharedVal[i].text = "damage  " + _assetDamage;

        _leftNote.text  = done + " of " + (Copies + Hidden) + " updated";
        _rightNote.text = _assetDamage == 12 ? "all " + (Copies + Hidden) + " updated" : "nothing changed yet";

        bool leftDone  = done == Copies;
        bool rightDone = _assetDamage == 12;

        string s = "<b>Files you have opened so far: " + _filesOpened + "</b>\n\n";
        if (!leftDone && !rightDone)
            s += "Press a button on each side and compare the effort.";
        else if (leftDone && !rightDone)
            s += LabTheme.Tag(LabTheme.Red) + "Three files opened on the left</color> - and the other " + Hidden +
                 " prefabs are still on 10. Forgetting one of them is not a maybe, it is a matter of time.";
        else if (rightDone && !leftDone)
            s += LabTheme.Tag(LabTheme.Green) + "One file on the right</color>, and every enemy in the project " +
                 "already has the new number.";
        else
            s += "Left: " + LabTheme.Tag(LabTheme.Red) + "3 files, " + Hidden + " still wrong</color>.\n" +
                 "Right: " + LabTheme.Tag(LabTheme.Green) + "1 file, all done</color>.\n\n" +
                 "Now imagine the designer wants to try five different numbers this afternoon.";
        _story.text = s;
    }
}
