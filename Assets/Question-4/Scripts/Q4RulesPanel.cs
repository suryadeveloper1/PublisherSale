using UnityEngine;

/// <summary>Section 3 - the short version you can act on.</summary>
public class Q4RulesPanel : LabPanel
{
    public override string TabName { get { return "The rules"; } }

    protected override void Build()
    {
        BuildOperatorTable();
        BuildInstead();
        BuildInterview();
    }

    void BuildOperatorTable()
    {
        var card = LabUI.Card(Root, "Ops", "Which null checks can be trusted on a Unity object", 0, 0, W, 352);
        LabUI.CardNote(card, "only the first two ask Unity");

        LabUI.Label(card, "h1", "CHECK",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 400, 20);
        LabUI.Label(card, "h2", "VERDICT",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(460, LabUI.CardTop, 200, 20);
        LabUI.Label(card, "h3", "WHY",      LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, 1064, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 104, true,  "obj == null",                   "Unity's overload runs and checks the native half.");
        Row(card, 144, true,  "if (obj)  /  if (!obj)",        "The implicit bool conversion is the same overload.");
        Row(card, 184, false, "obj is null",                   "Pattern matching. Pure C#, the overload never runs.");
        Row(card, 224, false, "obj?.Method()",                 "Null-conditional. Pure C#, then it touches a dead object.");
        Row(card, 264, false, "obj ?? fallback  /  obj ??= x", "Null-coalescing. Pure C#, same trap.");
        Row(card, 304, false, "ReferenceEquals(obj, null)",    "Asks about the reference, not about the object's life.");
    }

    void Row(Transform card, float y, bool ok, string check, string why)
    {
        Color c = ok ? LabTheme.Green : LabTheme.Red;
        LabUI.Box(card, "dot", c).At(28, y + 6, 4, 20);
        LabUI.Label(card, "c", check, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 400, 26);
        LabUI.Label(card, "v", ok ? "safe" : "unsafe", 17, c, TextAnchor.UpperLeft, FontStyle.Bold).At(460, y, 200, 26);
        LabUI.Label(card, "w", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(700, y, 1064, 26);
    }

    void BuildInstead()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Instead", "What to write instead of new", 0, 376, cw, 404);

        Item(card, cw, 68,  LabTheme.Green,  "go.AddComponent<Enemy>()",
             "Builds both halves and attaches the script to an object that already exists in the scene.");
        Item(card, cw, 148, LabTheme.Green,  "Instantiate(prefab)",
             "Clones a prefab, native half and all. The usual way to spawn anything at runtime.");
        Item(card, cw, 228, LabTheme.Green,  "ScriptableObject.CreateInstance<T>()",
             "The equivalent for ScriptableObjects - they are Unity objects too, so new is wrong there as well.");
        Item(card, cw, 308, LabTheme.Blue,   "new DamageTable()",
             "A plain C# class with no MonoBehaviour base has no native half, so new is exactly right.");
    }

    void Item(Transform card, float cw, float y, Color c, string code, string body)
    {
        LabUI.Label(card, "c", code, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, cw - 56, 26);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(28, y + 28, cw - 56, 46);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Interview", "Say this in an interview", cw + 24f, 376, cw, 404);

        LabUI.Label(card, "t",
            "\"Every MonoBehaviour is two objects: a C# object the garbage collector owns, and a native C++ object " +
            "that Destroy owns.\n\n" +
            "<b>new</b> only builds the C# half, so there is no GameObject behind it - no Update, no transform. " +
            "That is why you use AddComponent or Instantiate.\n\n" +
            "After <b>Destroy</b>, the native half is gone but the C# reference is still in your variable. Unity " +
            "overloads == so that object reports itself as null, which is what you want.\n\n" +
            "The catch is that <b>?.</b>, <b>??</b> and <b>is null</b> are C# language features - they bypass the " +
            "overload entirely, so a destroyed object looks alive and you crash a few lines later. So on Unity " +
            "objects I always write == null.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);
    }
}
