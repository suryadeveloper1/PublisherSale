using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the two hidden costs of a struct, both measured: boxing onto the
/// heap, and copying a large one.
/// </summary>
public class Q51BoxingPanel : LabPanel
{
    public override string TabName { get { return "Boxing, and big structs"; } }

    const int Reps = 200000;

    Text _boxBytes, _cleanBytes, _bigTime, _inTime, _verdict;
    int _sink;
    float _fsink;

    protected override void Build()
    {
        BuildBoxing();
        BuildBig();
    }

    void BuildBoxing()
    {
        var card = LabUI.Card(Root, "B", "Cost one: boxing puts the struct on the heap after all", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "The whole point of a struct is that it does not go on the heap. But C# will put one there when it has " +
            "to - and that is an allocation, in the middle of code that looks like it has none.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 780, 70);

        LabUI.Label(card, "list",
            "<b>The three places it happens most</b>\n\n" +
            "<b>1.</b>  Putting a struct into an <b>object</b> or an interface - including " +
            "Debug.Log(\"x \" + myVector3), which boxes and then builds a string.\n\n" +
            "<b>2.</b>  Using an <b>enum</b> as a Dictionary key without a custom comparer.\n\n" +
            "<b>3.</b>  Any non-generic collection - ArrayList, Hashtable. These should never appear in Unity code; " +
            "List&lt;T&gt; and Dictionary&lt;K,V&gt; always.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 80f, 780, 200);

        LabUI.Chip(card, "Box " + (Reps / 1000) + "K Vector3s", 28, LabUI.CardTop + 290f, 260, 46, LabTheme.Red, RunBoxing).AsAction();

        float bw = (W - 56f - 840f - 12f) / 2f;
        _boxBytes   = Stat(card, 840,            bw, LabUI.CardTop, "BOXED INTO object", LabTheme.Red);
        _cleanBytes = Stat(card, 840 + bw + 12f, bw, LabUI.CardTop, "LEFT AS A STRUCT", LabTheme.Green);

        LabUI.Label(card, "note",
            "Both loops do the same arithmetic the same number of times. The only difference is that one of them " +
            "assigns the Vector3 to an <b>object</b> along the way.",
            LabTheme.Body, LabTheme.InkMid).At(840, LabUI.CardTop + 190f, W - 896, 100);
    }

    Text Stat(Transform card, float x, float w, float y, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, y, w, 170);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 22, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 36, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 50, w - 40, 100);
    }

    void BuildBig()
    {
        var card = LabUI.Card(Root, "G", "Cost two: a big struct is copied, every single time", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "A struct is copied whenever it is passed to a method, returned, or pulled out of a list. Copying " +
            "sixteen bytes is nothing. Copying two hundred, a thousand times a frame, is two hundred kilobytes of " +
            "memory traffic for no reason.\n\n" +
            "<b>The rule of thumb:</b> make it a struct when it is under roughly 16 to 24 bytes and does not change. " +
            "Past that, use a class - or pass it with <b>in</b>.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 700, 150);

        LabUI.Label(card, "code",
            "void Apply(Q51Big d)        <color=#FFB454>// copies all 208 bytes</color>\n" +
            "void Apply(in Q51Big d)     <color=#4ADE80>// passes a reference, read-only</color>",
            17, LabTheme.InkMid).At(28, LabUI.CardTop + 160f, 700, 60);

        LabUI.Chip(card, "Pass a 208-byte struct " + (Reps / 1000) + "K times", 28, LabUI.CardTop + 232f, 340, 46,
                   LabTheme.Amber, RunBig).AsAction();

        float bw = (W - 56f - 760f - 12f) / 2f;
        _bigTime = Stat(card, 760,            bw, LabUI.CardTop, "BY VALUE", LabTheme.Amber);
        _inTime  = Stat(card, 760 + bw + 12f, bw, LabUI.CardTop, "WITH  in", LabTheme.Green);

        _verdict = LabUI.Label(card, "v",
            "Press both buttons. The absolute figures are a desktop editor - the ratios are the part that travels.",
            LabTheme.Body, LabTheme.InkMid).At(760, LabUI.CardTop + 190f, W - 816, 130);
    }

    // ---- measurements ------------------------------------------------------
    void RunBoxing()
    {
        var v = new Vector3(1f, 2f, 3f);

        Settle();
        long before = GC.GetTotalMemory(false);
        object boxed = null;
        for (int i = 0; i < Reps; i++) { boxed = v; }
        long boxedBytes = GC.GetTotalMemory(false) - before;
        _sink += boxed == null ? 0 : 1;

        Settle();
        before = GC.GetTotalMemory(false);
        Vector3 kept = default(Vector3);
        for (int i = 0; i < Reps; i++) { kept = v; }
        long cleanBytes = GC.GetTotalMemory(false) - before;
        _fsink += kept.x;

        _boxBytes.text = Pretty(Math.Max(0, boxedBytes));
        _cleanBytes.text = Pretty(Math.Max(0, cleanBytes));
    }

    void RunBig()
    {
        var big = new Q51Big();
        var sw = new Stopwatch();

        for (int i = 0; i < 1000; i++) _fsink += ByValue(big);
        sw.Restart();
        for (int i = 0; i < Reps; i++) _fsink += ByValue(big);
        sw.Stop();
        double byValue = sw.Elapsed.TotalMilliseconds;

        for (int i = 0; i < 1000; i++) _fsink += ByIn(in big);
        sw.Restart();
        for (int i = 0; i < Reps; i++) _fsink += ByIn(in big);
        sw.Stop();
        double byIn = sw.Elapsed.TotalMilliseconds;

        _bigTime.text = byValue.ToString("0.0") + " ms";
        _inTime.text  = byIn.ToString("0.0") + " ms";

        double ratio = byValue / Math.Max(0.0001, byIn);
        _verdict.text =
            "<b>" + ratio.ToString("0.0") + " times</b> the cost, for the same arithmetic on the same data.\n\n" +
            "Every call by value copies 208 bytes onto the stack before the method body starts. With <b>in</b> the " +
            "compiler passes a reference instead - and makes the parameter read-only so nothing can change it " +
            "behind your back.\n\n" +
            "This is why Job System and Burst code is full of <b>readonly struct</b> and <b>in</b>.";
    }

    static float ByValue(Q51Big d)    { return d.Sum(); }
    static float ByIn(in Q51Big d)    { return d.Sum(); }

    static void Settle()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    static string Pretty(long b)
    {
        if (b >= 1048576) return (b / 1048576f).ToString("0.0") + " MB";
        if (b >= 1024)    return (b / 1024f).ToString("0.0") + " KB";
        return b + " B";
    }
}
