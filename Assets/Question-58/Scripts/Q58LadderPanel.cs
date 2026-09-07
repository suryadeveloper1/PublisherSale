using UnityEngine;

/// <summary>Section 2 - the four tools, cheapest first, and when each is the right one.</summary>
public class Q58LadderPanel : LabPanel
{
    public override string TabName { get { return "Cheapest tool first"; } }

    protected override void Build()
    {
        BuildLadder();
        BuildCode();
    }

    void BuildLadder()
    {
        var card = LabUI.Card(Root, "L", "Four tools, and most projects only ever need the first two", 0, 0, W, 396);

        Rung(card, LabUI.CardTop, LabTheme.Green, "Attributes",
             "one line each",
             "[Range] [Min] [Tooltip] [Header]",
             "Nine mistakes in ten stop here, because a slider cannot produce a wrong number and a tooltip answers " +
             "the question before it is asked. Free, and immediate.");

        Rung(card, LabUI.CardTop + 84f, LabTheme.Blue, "OnValidate",
             "two or three lines",
             "runs on every change, in the editor only",
             "\"Speed cannot be zero.\"  \"This prefab has no Rigidbody.\"  Checks that run as the value is typed, " +
             "rather than when the game is played.");

        Rung(card, LabUI.CardTop + 168f, LabTheme.Amber, "CustomPropertyDrawer",
             "a bit more",
             "changes how one type looks, everywhere",
             "When your own Health struct or Range type should render the same way in every Inspector it appears " +
             "in. Written once, applies project-wide.");

        Rung(card, LabUI.CardTop + 252f, LabTheme.Red, "CustomEditor",
             "the most work",
             "a whole panel for one component",
             "Buttons, previews, reorderable lists. Worth it only when several people touch that one component " +
             "every day - and it is a maintenance cost from then on.");

        LabUI.Label(card, "f",
            "The order matters more than the list. Reaching for a CustomEditor when three attributes would have " +
            "done is the commonest way to spend a day and help nobody.",
            LabTheme.Body, LabTheme.InkMid).At(28, 344, W - 56, 44);
    }

    void Rung(Transform card, float y, Color c, string name, string cost, string what, string when)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 62);
        LabUI.Label(card, "n", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 28);
        LabUI.Label(card, "c", cost, LabTheme.Caption, LabTheme.InkDim).At(46, y + 30, 340, 20);
        LabUI.Label(card, "w", what, 16, LabTheme.Ink).At(400, y + 4, 420, 52);
        LabUI.Label(card, "y", when, 16, LabTheme.InkMid).At(848, y, W - 904, 66);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "What that looks like written out", 0, 420, W, 360);

        LabUI.Label(card, "code",
            "public class EnemyConfig : MonoBehaviour\n" +
            "{\n" +
            "    [Header(\"Movement\")]\n" +
            "    [Tooltip(\"Metres per second. The player moves at 5.\")]\n" +
            "    [Range(0.5f, 12f)] public float speed = 3f;      <color=#4ADE80>// a slider, not a text box</color>\n" +
            "\n" +
            "    [Min(1)] public int hp = 30;\n" +
            "    [SerializeField] GameObject deathVfx;\n" +
            "\n" +
            "    void OnValidate()                                <color=#4ADE80>// runs as the value is typed</color>\n" +
            "    {\n" +
            "        if (deathVfx != null && !deathVfx.GetComponent<ParticleSystem>())\n" +
            "            Debug.LogError($\"{name}: deathVfx has no ParticleSystem\", this);\n" +
            "    }\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 250);

        LabUI.Label(card, "b",
            "<b>And two things not to do in OnValidate</b>\n\n" +
            "No heavy work - it can run on every keystroke.\n\n" +
            "No Destroy, no Instantiate, no changing the scene. Unity will warn you, and the reason is that " +
            "OnValidate runs during serialization, where the scene is not in a state to be modified.\n\n" +
            "Checking and clamping. That is the whole remit, and it is enough.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 250);
    }
}
