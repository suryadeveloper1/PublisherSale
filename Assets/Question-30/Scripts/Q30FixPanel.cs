using UnityEngine;

/// <summary>Section 3 - the five fixes, and the world-space canvas trap.</summary>
public class Q30FixPanel : LabPanel
{
    public override string TabName { get { return "Five fixes, one trap"; } }

    protected override void Build()
    {
        BuildFixes();
        BuildCode();
        BuildTrap();
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "F", "Five fixes, and they are all about half an hour each", 0, 0, W, 300);

        float cw = (W - 56f - 48f) / 5f;
        Fix(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green,  "1", "Split the canvas",
            "Static background on one, changing numbers on another, popups on a third. Each sub-canvas rebuilds by itself.");
        Fix(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Blue,   "2", "Delete layout groups",
            "Anywhere the positions are actually fixed, set anchors instead. A layout group redoes the whole calculation on every rebuild.");
        Fix(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber,  "3", "Raycast Target off",
            "On every element that is not clickable - every label, every background image. It is on by default, and every touch walks the whole list.");
        Fix(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "CanvasGroup, not SetActive",
            "To hide a panel, set alpha to 0 and blocksRaycasts to false - or disable the Canvas component. SetActive forces a full rebuild coming back.");
        Fix(card, 28 + (cw + 12f) * 4f, cw, LabTheme.Cyan,   "5", "Write text only on change",
            "Assigning the same string still dirties the canvas, and ToString() allocates. Guard it with the value you last showed.");
    }

    void Fix(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "F", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 212);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 22, cw - 70, 46);
        LabUI.Label(box.transform, "b", body, LabTheme.Caption, LabTheme.InkMid).At(20, 76, cw - 40, 126);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Fix five, written out", 0, 324, W, 248);

        LabUI.Label(card, "code",
            "int shownScore = -1;\n" +
            "\n" +
            "void Update()\n" +
            "{\n" +
            "    if (score == shownScore) return;      <color=#4ADE80>// 99% of frames stop here</color>\n" +
            "    shownScore = score;\n" +
            "    scoreText.SetText(\"{0}\", score);      <color=#97A6BE>// TMP - no string allocated</color>\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 760, 160);

        LabUI.Label(card, "b",
            "Two separate wins in one guard. The obvious one is the canvas rebuild that no longer happens. The " +
            "quieter one is the string: <b>score.ToString()</b> allocates a new string every frame, sixty times a " +
            "second, forever - and that is a steady drip into the garbage collector for a number that changed twice.\n\n" +
            "TextMeshPro's <b>SetText</b> with a format argument avoids the allocation entirely, which is worth " +
            "knowing even when the guard is already there.",
            LabTheme.Body, LabTheme.InkMid).At(820, LabUI.CardTop, W - 876, 160);
    }

    void BuildTrap()
    {
        var card = LabUI.Card(Root, "T", "The world-space canvas trap", 0, 596, W, 184);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A health bar canvas above every enemy is a completely ordinary design, and on mobile it is very " +
            "expensive: <b>fifty enemies is fifty canvases</b>, each with its own rebuild and its own batch.",
            20, LabTheme.Ink).At(28, LabUI.CardTop, 820, 60);

        LabUI.Label(card, "b",
            "Two ways out, and both keep the look identical. Put all the health bars on one screen-space canvas and " +
            "set their positions from WorldToScreenPoint each frame. Or keep them in world space but as children of " +
            "a single shared canvas, rather than one canvas each.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 66f, 820, 74);

        LabUI.Label(card, "task",
            "<b>Six minutes, and it settles the argument</b>\n\n" +
            "Put 200 images on one canvas and change one text every frame. Find <b>Canvas.SendWillRenderCanvases</b> " +
            "in the Profiler and note the milliseconds. Move that one text onto its own small canvas and read the " +
            "same number again.",
            LabTheme.Body, LabTheme.InkMid).At(896, LabUI.CardTop, W - 952, 140);
    }
}
