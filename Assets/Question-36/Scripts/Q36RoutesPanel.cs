using UnityEngine;

/// <summary>Section 3 - the three better routes, easiest first.</summary>
public class Q36RoutesPanel : LabPanel
{
    public override string TabName { get { return "Three better routes"; } }

    protected override void Build()
    {
        BuildRoutes();
        BuildRegister();
    }

    void BuildRoutes()
    {
        var card = LabUI.Card(Root, "R", "Three routes, easiest first", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 3f;

        Route(card, 28, cw, LabTheme.Green, "1", "Drag it in the Inspector",
              "[SerializeField] private Health playerHealth;",
              "The cheapest and the clearest. It costs nothing at runtime, it documents the dependency, and Unity " +
              "tells you in the Inspector if it ever breaks.",
              "Use it whenever the thing you need exists before the game starts.");

        Route(card, 28 + cw + 12f, cw, LabTheme.Blue, "2", "Cache it in Awake",
              "void Awake() => rb = GetComponent<Rigidbody>();",
              "For components on your own object. One lookup for the whole lifetime, and everything afterwards is a " +
              "field access.",
              "Use it when the component is on this object, so there is nothing to drag.");

        Route(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "3", "Turn the arrow around",
              "void Start() => EnemyManager.Register(this);",
              "The object announces itself instead of the manager going looking. The manager then already has a " +
              "list, so there is nothing to search at all.",
              "Use it when things appear and disappear during play - spawned enemies, pickups, targets.");
    }

    void Route(Transform card, float x, float cw, Color c, string num, string name, string code, string why, string when)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 234);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 28, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 32, 36);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(56, 22, cw - 78, 28);
        LabUI.Label(box.transform, "c", code, 15, LabTheme.Ink).At(22, 62, cw - 44, 42);
        LabUI.Label(box.transform, "w", why, LabTheme.Small, LabTheme.InkMid).At(22, 110, cw - 44, 82);
        LabUI.Hairline(box.transform, 22, 194, cw - 44);
        LabUI.Label(box.transform, "wh", when, LabTheme.Caption, LabTheme.InkDim).At(22, 202, cw - 44, 26);
    }

    void BuildRegister()
    {
        var card = LabUI.Card(Root, "G", "The third one, written out - it is the one worth knowing", 0, 360, W, 420);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public class EnemyManager : MonoBehaviour\n" +
            "{\n" +
            "    static readonly List<Enemy> All = new List<Enemy>();\n" +
            "\n" +
            "    public static void Register(Enemy e)   { All.Add(e); }\n" +
            "    public static void Unregister(Enemy e) { All.Remove(e); }\n" +
            "\n" +
            "    public static Enemy Nearest(Vector3 p)\n" +
            "    {\n" +
            "        <color=#97A6BE>// no searching - the list already exists</color>\n" +
            "        Enemy best = null; float bestSqr = float.MaxValue;\n" +
            "        for (int i = 0; i < All.Count; i++)\n" +
            "        {\n" +
            "            float d = (All[i].transform.position - p).sqrMagnitude;\n" +
            "            if (d < bestSqr) { bestSqr = d; best = All[i]; }\n" +
            "        }\n" +
            "        return best;\n" +
            "    }\n" +
            "}\n" +
            "\n" +
            "<color=#4ADE80>// and in Enemy - the matched pair again</color>\n" +
            "void OnEnable()  => EnemyManager.Register(this);\n" +
            "void OnDisable() => EnemyManager.Unregister(this);",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 860, 330);

        LabUI.Label(card, "b",
            "<b>Why this is the answer that sounds senior</b>\n\n" +
            "It does not make the search faster. It removes the search.\n\n" +
            "Every enemy spawner, target-selection system and proximity check in a shipped game is built this way, " +
            "because the alternative - asking the scene who exists, every frame - gets slower as the game gets " +
            "bigger, which is exactly backwards.\n\n" +
            "<b>Note the pair.</b>  Register in OnEnable, unregister in OnDisable - the same rule as question one, " +
            "and the same bug if you get it wrong. Miss the unregister and the list fills with destroyed objects, " +
            "which is both a leak and a source of fake-null exceptions later.\n\n" +
            "<b>And note sqrMagnitude.</b>  Comparing squared distances avoids a square root per enemy, per frame. " +
            "Small, free, and the kind of thing an interviewer notices in a code sample.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 330);
    }
}
