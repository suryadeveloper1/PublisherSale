using UnityEngine;

/// <summary>Section 3 - where leaks come from, and the two numbers worth carrying.</summary>
public class Q52LeakPanel : LabPanel
{
    public override string TabName { get { return "Three leaks, two numbers"; } }

    protected override void Build()
    {
        BuildLeaks();
        BuildNumbers();
    }

    void BuildLeaks()
    {
        var card = LabUI.Card(Root, "L", "Three places a leak comes from, and all three are one line", 0, 0, W, 452);

        Leak(card, LabUI.CardTop, LabTheme.Red, "1", "An event nobody unsubscribed from",
             "void OnEnable()  { GameEvents.OnScore += HandleScore; }\n" +
             "void OnDisable() { GameEvents.OnScore -= HandleScore; }   <color=#FB7185>// leaving this out is the leak</color>",
             "The event holds a reference to the subscriber, so the object is never collected - and its handler " +
             "still runs afterwards, reaching into something destroyed.");

        Leak(card, LabUI.CardTop + 116f, LabTheme.Amber, "2", "A static list nobody empties",
             "public static List<Enemy> All = new();\n" +
             "void OnDestroy() { All.Remove(this); }                    <color=#FFB454>// without this it just grows</color>",
             "A static field lives for the whole session, so anything in that list lives for the whole session too - " +
             "across every scene load.");

        Leak(card, LabUI.CardTop + 232f, LabTheme.Violet, "3", "A surviving manager holding old scene objects",
             "// DontDestroyOnLoad manager caches a reference into a scene\n" +
             "// that later unloads - and the whole old scene stays in memory",
             "This is the expensive one: a single reference can hold an entire scene's worth of textures and meshes " +
             "alive, long after it should be gone.");

        LabUI.Label(card, "f",
            "All three are the same shape: something long-lived is holding on to something short-lived. That " +
            "sentence is a better answer than the three examples, because it tells you where to look in code you " +
            "have never seen.",
            LabTheme.Body, LabTheme.InkMid).At(28, 396, W - 56, 44);
    }

    void Leak(Transform card, float y, Color c, string num, string name, string code, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 96);
        LabUI.Label(card, "n", num, 26, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 560, 28);
        LabUI.Label(card, "c", code, 15, LabTheme.InkMid).At(84, y + 34, 700, 64);
        LabUI.Label(card, "w", why, 16, LabTheme.InkMid).At(820, y, W - 876, 100);
    }

    void BuildNumbers()
    {
        var card = LabUI.Card(Root, "N", "Two numbers, and one thing not to do", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 172);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "0 B", 40, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 50);
        LabUI.Label(a.transform, "b",
            "GC Alloc in a normal gameplay frame. Even 200 bytes is 12 KB a second at 60 FPS, and that is a " +
            "collection every few minutes for nothing.",
            LabTheme.Body, LabTheme.InkMid).At(24, 76, cw - 48, 84);

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 12f, LabUI.CardTop, cw, 172);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "150 - 250 MB", 34, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 46);
        LabUI.Label(b.transform, "b",
            "The managed heap ceiling on a mid-range phone before the OS kills the app. The Editor will never show " +
            "you this - a PC has memory to spare.",
            LabTheme.Body, LabTheme.InkMid).At(24, 76, cw - 48, 84);

        var c = LabUI.Round(card, "C", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28 + (cw + 12f) * 2f, LabUI.CardTop, cw, 172);
        LabUI.Box(c.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(c.transform, "n", "Not GC.Collect()", 26, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 40);
        LabUI.Label(c.transform, "b",
            "Calling it mid-gameplay scans the whole heap and makes that frame worse, not better. It has exactly " +
            "one home: a loading screen, where the player is already waiting.",
            LabTheme.Body, LabTheme.InkMid).At(24, 76, cw - 48, 84);

        LabUI.Label(card, "f",
            "<b>And to prove a leak rather than suspect one:</b> install the Memory Profiler package, take a " +
            "snapshot at the menu, play, come back to the menu, take another, and compare. Anything from gameplay " +
            "still in the second snapshot is a leak - and the tool shows you the whole chain of references holding " +
            "it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }
}
