using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - which fields Unity saves, and which it drops without a word.
///
/// The mock Inspector on the right only lists the ones that survive. Click the
/// private int to add or remove [SerializeField] and watch it appear.
/// </summary>
public class Q12FieldsPanel : LabPanel
{
    public override string TabName { get { return "What gets saved"; } }

    class Field
    {
        public string Decl;
        public string Name;
        public string Why;
        public bool Serialized;
        public bool Toggleable;
        public Image Bg;
        public Text Mark, Note;
    }

    Field[] _f;
    RectTransform _inspector;
    Text _count;

    protected override void Build()
    {
        _f = new[]
        {
            F("public int ammo;",                          "Ammo",     true,  "public, and a type Unity understands"),
            F("private int shots;",                        "Shots",    false, "private with no attribute - skipped", true),
            F("[SerializeField] private float speed;",     "Speed",    true,  "the attribute is all it needed"),
            F("public Vector3 spawnPoint;",                "Spawn Point", true, "Unity's own types are fine"),
            F("public List<int> waveSizes;",               "Wave Sizes", true, "a List of something serializable"),
            F("public GameObject bulletPrefab;",           "Bullet Prefab", true, "a reference to a UnityEngine.Object"),
            F("public static int totalKills;",             "-",        false, "static belongs to the class, not the object"),
            F("public readonly int seed;",                 "-",        false, "readonly and const are never serialized"),
            F("public int Health { get; set; }",           "-",        false, "a property is not a field"),
            F("public Dictionary<string,int> loot;",       "-",        false, "Dictionary is never serialized - no error either"),
            F("public IDamageable target;",                "-",        false, "an interface field needs [SerializeReference]"),
            F("public LootEntry entry;",                   "-",        false, "your own class needs [System.Serializable]"),
        };

        BuildList();
        BuildInspector();
        BuildNote();
        Refresh();
    }

    Field F(string decl, string name, bool ser, string why, bool toggleable = false)
    {
        return new Field { Decl = decl, Name = name, Serialized = ser, Why = why, Toggleable = toggleable };
    }

    void BuildList()
    {
        var card = LabUI.Card(Root, "List", "Twelve fields on one script", 0, 0, 1100, 470);
        LabUI.CardNote(card, "click the second one to add or remove [SerializeField]");

        for (int i = 0; i < _f.Length; i++)
        {
            int idx = i;
            var f = _f[i];
            float y = LabUI.CardTop + i * 32;

            if (f.Toggleable)
            {
                var chip = LabUI.Chip(card, "", 28, y, 1044, 30, LabTheme.Green, () => Toggle(idx));
                chip.Label.gameObject.SetActive(false);
                f.Bg = chip.Bg;
            }
            else
            {
                f.Bg = LabUI.Round(card, "r", LabTheme.Surface2.A(0.45f), 6).At(28, y, 1044, 30);
            }

            f.Mark = LabUI.Label(f.Bg.transform, "m", "", 15, LabTheme.Ink,
                                 TextAnchor.MiddleLeft, FontStyle.Bold).At(12, 0, 30, 30);
            LabUI.Label(f.Bg.transform, "d", f.Decl, 15, LabTheme.Ink, TextAnchor.MiddleLeft).At(46, 0, 460, 30);
            f.Note = LabUI.Label(f.Bg.transform, "w", f.Why, LabTheme.Caption, LabTheme.InkDim,
                                 TextAnchor.MiddleLeft).At(520, 0, 512, 30);
        }
    }

    void BuildInspector()
    {
        var card = LabUI.Card(Root, "Insp", "What the Inspector shows", 1124, 0, 668, 470);
        _count = LabUI.CardNote(card, "");

        var panel = LabUI.Round(card, "p", LabTheme.Surface2, 10).At(28, LabUI.CardTop, 612, 366);
        LabUI.Label(panel.transform, "h", "Player Controller  (Script)", 16, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 16, 570, 22);
        LabUI.Hairline(panel.transform, 20, 44, 570);

        _inspector = LabUI.NewRect(panel.transform, "Rows").At(20, 58, 572, 290);
    }

    void BuildNote()
    {
        var card = LabUI.Card(Root, "Note", "The rule underneath all of it", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "Unity's serializer is deliberately simple. It saves a field when the field is <b>public or marked " +
            "[SerializeField]</b>, and the type is something it can write straight into a file.\n\n" +
            "Everything else it skips, and this is the part that hurts: <b>it never warns you</b>. No error, no " +
            "message in the console. The field just quietly goes back to zero every time you press Play, and you " +
            "spend an afternoon looking in the wrong place.\n\n" +
            "That is why \"I set the value and it reset itself\" is nearly always this question in disguise.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "l",
            "<color=#4ADE80><b>Saved</b></color>\n" +
            "public, or [SerializeField] private\n" +
            "int, float, bool, string, enum\n" +
            "Vector3, Color, AnimationCurve\n" +
            "any UnityEngine.Object reference\n" +
            "List<T> and T[], if T is serializable\n" +
            "your own class marked [System.Serializable]",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 400, 200);

        LabUI.Label(card, "r",
            "<color=#FB7185><b>Silently skipped</b></color>\n" +
            "static\n" +
            "readonly and const\n" +
            "properties, even auto-properties\n" +
            "Dictionary, HashSet\n" +
            "nested lists such as List<List<int>>\n" +
            "a plain class with no attribute\n" +
            "interface-typed fields",
            LabTheme.Small, LabTheme.InkMid).At(1390, LabUI.CardTop, 374, 200);
    }

    // =========================================================================
    void Toggle(int i)
    {
        var f = _f[i];
        f.Serialized = !f.Serialized;
        f.Decl = f.Serialized ? "[SerializeField] private int shots;" : "private int shots;";
        f.Why  = f.Serialized ? "the attribute brought it back" : "private with no attribute - skipped";

        // the declaration label is the second child of the row
        var d = f.Bg.transform.Find("d");
        if (d != null) d.GetComponent<Text>().text = f.Decl;

        Refresh();
    }

    public override void OnShow()
    {
        if (_f[1].Serialized) Toggle(1);
        Refresh();
    }

    void Refresh()
    {
        int shown = 0;
        for (int i = 0; i < _f.Length; i++)
        {
            var f = _f[i];
            f.Mark.text = f.Serialized ? "+" : "-";
            f.Mark.color = f.Serialized ? LabTheme.Green : LabTheme.Red;
            f.Note.text = f.Why;
            f.Bg.color = f.Serialized ? LabTheme.Green.A(0.10f) : LabTheme.Red.A(0.07f);
            if (f.Serialized) shown++;
        }

        _count.text = shown + " of " + _f.Length + " fields show up";

        BeginPool();
        int row = 0;
        for (int i = 0; i < _f.Length; i++)
        {
            var f = _f[i];
            if (!f.Serialized) continue;

            float y = row * 34f;
            var n = PoolText(_inspector);
            n.text = f.Name;
            n.fontSize = 16;
            n.fontStyle = FontStyle.Normal;
            n.color = LabTheme.InkMid;
            n.alignment = TextAnchor.MiddleLeft;
            n.At(0, y, 300, 30);

            var v = PoolText(_inspector);
            v.text = "0";
            v.fontSize = 16;
            v.fontStyle = FontStyle.Bold;
            v.color = LabTheme.Ink;
            v.alignment = TextAnchor.MiddleRight;
            v.At(320, y, 240, 30);

            row++;
        }
        EndPool();
    }
}
