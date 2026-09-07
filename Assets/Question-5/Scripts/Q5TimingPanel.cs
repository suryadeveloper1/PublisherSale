using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - Destroy does not happen on the line you wrote it on.
///
/// The experiment runs for real and prints what Unity actually answered,
/// including the frame number each answer came from.
/// </summary>
public class Q5TimingPanel : LabPanel
{
    public override string TabName { get { return "Destroy runs late"; } }

    readonly List<string> _out = new List<string>();
    Text _console;

    GameObject _go;
    Q5Subject _subject;
    int _frameAtDestroy = -1;
    int _callsAtDestroy;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Exp", "Run the experiment", 0, 0, W, 430);
        LabUI.CardNote(card, "every line below is a real answer from Unity");

        LabUI.Chip(card, "Run it", 28, LabUI.CardTop, 200, 42, LabTheme.Green, Run, 16).AsAction();
        LabUI.Chip(card, "Clear",  244, LabUI.CardTop, 140, 42, LabTheme.Ink, Clear, 16).AsAction();

        LabUI.Label(card, "code",
            "<color=#97A6BE>// this is exactly what the button runs</color>\n" +
            "Debug.Log(enemy == null);   <color=#97A6BE>// before</color>\n" +
            "Destroy(enemy);\n" +
            "Debug.Log(enemy == null);   <color=#97A6BE>// after - still False!</color>",
            LabTheme.Small, LabTheme.Ink).At(420, LabUI.CardTop, 700, 100);

        var box = LabUI.Box(card, "Console", LabTheme.Bg).At(28, 180, W - 56, 220);
        _console = LabUI.Label(box.transform, "t", "", 17, LabTheme.InkMid).At(20, 16, W - 96, 190);

        BuildWhy();
        Clear();
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "Why this bites, and the one-line fix", 0, 454, W, 326);

        LabUI.Label(card, "body",
            "Destroy does not delete anything on the spot. Unity puts the object on a list and clears that list " +
            "at the <b>end of the frame</b>. Until then the object is alive in every way that matters: it is still " +
            "in the scene, still rendered, and <b>its Update still runs</b>.\n\n" +
            "That is where \"the object I already destroyed keeps shooting me\" comes from. The object got one more " +
            "turn after you killed it, and in that turn it did whatever its Update does.\n\n" +
            "The fix is not clever. Set a flag on the same line as Destroy and check it first thing in Update.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "code",
            "bool isDead;\n\n" +
            "void Die()\n" +
            "{\n" +
            "    isDead = true;          <color=#4ADE80>// same line, every time</color>\n" +
            "    Destroy(gameObject);\n" +
            "}\n\n" +
            "void Update()\n" +
            "{\n" +
            "    if (isDead) return;     <color=#4ADE80>// the extra turn does nothing</color>\n" +
            "    Shoot();\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 220);
    }

    // =========================================================================
    void Clear()
    {
        _out.Clear();
        _out.Add("<color=#97A6BE>Press \"Run it\".</color>");
        Paint();
        if (_go != null) Object.Destroy(_go);
        _frameAtDestroy = -1;
    }

    void Run()
    {
        if (_go != null) Object.Destroy(_go);
        _out.Clear();

        _go = new GameObject("Enemy");
        _subject = _go.AddComponent<Q5Subject>();

        Line("frame " + Time.frameCount, "created the object");
        Line("frame " + Time.frameCount, "before Destroy    enemy == null  ->  " + Green((_go == null).ToString()));

        _callsAtDestroy = Q5Subject.GlobalUpdateCalls;
        _frameAtDestroy = Time.frameCount;
        Object.Destroy(_go);

        Line("frame " + Time.frameCount, "Destroy(enemy) called");
        Line("frame " + Time.frameCount, "right after       enemy == null  ->  " + Red((_go == null).ToString()) +
                                          "   <color=#97A6BE>still alive</color>");
        Paint();
    }

    public override void OnShow() { Clear(); }

    public override void Tick()
    {
        if (_frameAtDestroy < 0 || Time.frameCount <= _frameAtDestroy) return;

        int extra = Q5Subject.GlobalUpdateCalls - _callsAtDestroy;

        Line("frame " + Time.frameCount, "next frame        enemy == null  ->  " + Green((_go == null).ToString()) +
                                          "   <color=#97A6BE>now it is really gone</color>");
        Line("", "");
        Line("", "Its Update ran " + LabTheme.Tag(LabTheme.Amber) + "<b>" + extra + "</b></color> more time" +
                 (extra == 1 ? "" : "s") + " after you called Destroy.");

        _frameAtDestroy = -1;
        Paint();
    }

    void Line(string stamp, string text)
    {
        _out.Add(string.IsNullOrEmpty(stamp) ? text
               : "<color=#5A6780>" + stamp + "</color>   " + text);
    }

    void Paint() { _console.text = string.Join("\n", _out.ToArray()); }

    static string Green(string s) { return LabTheme.Tag(LabTheme.Green) + "<b>" + s + "</b></color>"; }
    static string Red(string s)   { return LabTheme.Tag(LabTheme.Red)   + "<b>" + s + "</b></color>"; }
}
