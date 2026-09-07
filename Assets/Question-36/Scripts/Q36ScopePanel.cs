using UnityEngine;

/// <summary>Section 2 - the scopes, and the pair of lines that says it all.</summary>
public class Q36ScopePanel : LabPanel
{
    public override string TabName { get { return "Scope decides the price"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "The bigger the search, the higher the bill", 0, 0, W, 452);

        LabUI.Label(card, "h1", "CALL",           LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h2", "WHAT IT LOOKS AT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(468,  LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "THE HONEST VERDICT", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(968, LabUI.CardTop, W - 1024, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Blue, "GetComponent<T>()",
            "This one GameObject's component list. Nothing else.",
            "Not expensive in itself. Expensive when it happens 500 times a frame for an answer that never changes.");
        Row(card, 178, LabTheme.Amber, "GetComponentInChildren<T>()",
            "The entire subtree beneath this object.",
            "Grows with depth. Fine in Awake on a small prefab; not something to repeat.");
        Row(card, 248, LabTheme.Red, "GameObject.Find(\"x\")",
            "Every active object in the scene, matched by name.",
            "Expensive, and fragile: rename the object and it silently returns null forever.");
        Row(card, 318, LabTheme.Red, "FindAnyObjectByType<T>()",
            "Every object in the scene, matched by type.",
            "The dearest of the lot. Start-up and editor tooling only - never in a gameplay loop.");
        Row(card, 388, LabTheme.Green, "TryGetComponent<T>()",
            "The same list as GetComponent.",
            "The same work, without allocating on a miss - and without the editor warning. Prefer it.");
    }

    void Row(Transform card, float y, Color c, string call, string looks, string verdict)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "n", call,    18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 420, 26);
        LabUI.Label(card, "l", looks,   16, LabTheme.Ink,    TextAnchor.UpperLeft).At(468, y, 480, 52);
        LabUI.Label(card, "v", verdict, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(968, y, W - 1024, 52);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "The two versions, side by side", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 180);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "SEARCHES THE WHOLE SCENE, SIXTY TIMES A SECOND", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "void Update()\n" +
            "{\n" +
            "    var player = GameObject.Find(\"Player\");\n" +
            "    var hp = player.GetComponent<Health>();\n" +
            "    if (hp.value < 20) Flee();\n" +
            "}",
            17, LabTheme.InkMid).At(24, 48, cw - 48, 122);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 180);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "SEARCHES NOTHING, EVER", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "[SerializeField] Health playerHealth;   <color=#97A6BE>// dragged in</color>\n\n" +
            "void Update()\n" +
            "{\n" +
            "    if (playerHealth.value < 20) Flee();\n" +
            "}",
            17, LabTheme.InkMid).At(24, 48, cw - 48, 122);

        LabUI.Label(card, "f",
            "The right-hand version is also the one that fails loudly. If the reference is not set, Unity shows " +
            "<b>Missing</b> in the Inspector before you press Play - whereas Find returns null at runtime, in a " +
            "build, once, on somebody else's machine.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, W - 56, 44);
    }
}
