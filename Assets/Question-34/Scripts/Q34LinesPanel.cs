using UnityEngine;

/// <summary>Section 2 - the list, and what to write instead of each one.</summary>
public class Q34LinesPanel : LabPanel
{
    public override string TabName { get { return "Ten ordinary lines"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "L", "Ten lines that look completely normal and are not", 0, 0, W, 780);
        LabUI.CardNote(card, "all of these are things people write in Update");

        LabUI.Label(card, "h1", "THE LINE",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h2", "WHY IT ALLOCATES", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(528, LabUI.CardTop, 620, 18);
        LabUI.Label(card, "h3", "WHAT TO WRITE INSTEAD", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1168, LabUI.CardTop, W - 1224, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Red,    "\"Score: \" + score",
            "A new string object every frame. Strings are immutable, so there is no reuse.",
            "TMP's SetText(\"Score: {0}\", score) - and only when the value changed.");
        Row(card, 172, LabTheme.Amber,  "GetComponent<Rigidbody>()",
            "Does not allocate, but it does search the object every call.",
            "Cache it in Awake into a field.");
        Row(card, 238, LabTheme.Red,    "GameObject.Find(\"Player\")",
            "Walks the entire scene, by name, every frame.",
            "Never in Update. Wire the reference in the Inspector, or find it once.");
        Row(card, 304, LabTheme.Red,    "Physics.RaycastAll(...)",
            "Returns a fresh array on every call.",
            "RaycastNonAlloc with a buffer you keep as a field.");
        Row(card, 370, LabTheme.Amber,  "foreach over a Dictionary or interface",
            "The enumerator is boxed onto the heap.",
            "A for loop over a List, or foreach over the concrete type.");
        Row(card, 436, LabTheme.Red,    "Debug.Log(\"hp \" + hp)",
            "Builds a string and a stack trace - in release builds too.",
            "Strip logging from release, or guard it behind a define.");
        Row(card, 502, LabTheme.Amber,  "new WaitForSeconds(1f) in a loop",
            "A new object on every pass of the loop.",
            "Create one instance in Awake and yield the same one.");
        Row(card, 568, LabTheme.Amber,  "transform.position.x, repeatedly",
            "Each access returns a fresh Vector3.",
            "Read it into a local once, then use the local.");
        Row(card, 634, LabTheme.Red,    "obj.tag == \"Enemy\"",
            "The tag property allocates a managed string each time.",
            "CompareTag, which compares on the engine side.");
        Row(card, 700, LabTheme.Amber,  "A lambda that captures a local",
            "Creates a closure object to hold the captured variable.",
            "Avoid inside loops. Hoist the delegate, or pass state as an argument.");
    }

    void Row(Transform card, float y, Color c, string line, string why, string instead)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 46);
        LabUI.Label(card, "l", line,    17, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,   y, 480, 46);
        LabUI.Label(card, "w", why,     16, LabTheme.Ink,    TextAnchor.UpperLeft).At(528,  y, 620, 46);
        LabUI.Label(card, "i", instead, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(1168, y, W - 1224, 46);
    }
}
