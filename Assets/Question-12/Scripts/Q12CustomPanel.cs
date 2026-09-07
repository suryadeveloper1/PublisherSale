using UnityEngine;

/// <summary>Section 3 - your own classes, interface fields, and the summary.</summary>
public class Q12CustomPanel : LabPanel
{
    public override string TabName { get { return "Your own types"; } }

    protected override void Build()
    {
        BuildSerializable();
        BuildInterface();
        BuildInterview();
    }

    void BuildSerializable()
    {
        var card = LabUI.Card(Root, "Ser", "One attribute decides whether your own class shows up", 0, 0, W, 330);

        float cw = (W - 56f - 32f) / 2f;

        LabUI.Label(card, "t1", "WITHOUT THE ATTRIBUTE", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, cw, 20);
        var a = LabUI.Round(card, "a", LabTheme.Red.A(0.10f), 12).At(28, 94, cw, 200);
        LabUI.Label(a.transform, "c",
            "public class LootEntry\n" +
            "{\n" +
            "    public string id;\n" +
            "    public float chance;\n" +
            "}\n\n" +
            "[SerializeField] private List<LootEntry> loot;\n\n" +
            "<color=#FB7185>// the list appears, but every entry is blank\n" +
            "// and no warning is printed anywhere</color>",
            LabTheme.Small, LabTheme.Ink).At(22, 18, cw - 44, 170);

        LabUI.Label(card, "t2", "WITH IT", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28 + cw + 32f, LabUI.CardTop, cw, 20);
        var b = LabUI.Round(card, "b", LabTheme.Green.A(0.10f), 12).At(28 + cw + 32f, 94, cw, 200);
        LabUI.Label(b.transform, "c",
            "[System.Serializable]\n" +
            "public class LootEntry\n" +
            "{\n" +
            "    public string id;\n" +
            "    public float chance;\n" +
            "}\n\n" +
            "[SerializeField] private List<LootEntry> loot;\n\n" +
            "<color=#4ADE80>// now every entry is editable in the Inspector</color>",
            LabTheme.Small, LabTheme.Ink).At(22, 18, cw - 44, 170);
    }

    void BuildInterface()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iface", "Getting an interface into the Inspector", 0, 354, cw, 426);

        LabUI.Label(card, "b",
            "An interface-typed field does not show up. Unity has to know a concrete type to write into the file, " +
            "and an interface is not one.\n\n" +
            "There are two normal ways round it.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 90);

        LabUI.Label(card, "c1",
            "<color=#4ADE80><b>1.  Store the concrete type, cast on wake</b></color>\n\n" +
            "[SerializeField] private MonoBehaviour targetObject;\n" +
            "private IDamageable target;\n\n" +
            "void Awake() => target = targetObject as IDamageable;\n\n" +
            "<color=#97A6BE>// plain, works everywhere, and you can validate it in OnValidate</color>",
            LabTheme.Small, LabTheme.Ink).At(28, 168, cw - 56, 130);

        LabUI.Label(card, "c2",
            "<color=#4ADE80><b>2.  [SerializeReference]</b></color>\n\n" +
            "[SerializeReference] private IDamageable target;\n\n" +
            "<color=#97A6BE>// really does serialize interfaces and abstract classes,\n" +
            "// but it is heavier than normal serialization - use it where\n" +
            "// you need it, not everywhere</color>",
            LabTheme.Small, LabTheme.Ink).At(28, 306, cw - 56, 110);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"Unity serializes a field when it is public or marked [SerializeField], and the type is one it can " +
            "write flat: the primitives, its own types like Vector3 and Color, references to UnityEngine.Objects, " +
            "arrays and Lists of those, and your own classes marked [System.Serializable].\n\n" +
            "It skips static, readonly, const, properties, Dictionary, HashSet, nested lists and interface fields - " +
            "and it does that <b>silently</b>, which is why the symptom is usually a value that resets on Play " +
            "rather than an error.\n\n" +
            "Dictionary is the one people ask about. It is a hash table, so there is nothing flat to write. The " +
            "standard fix is two parallel Lists plus ISerializationCallbackReceiver - copy the dictionary into the " +
            "lists in OnBeforeSerialize and rebuild it in OnAfterDeserialize.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 290);

        LabUI.Hairline(card, 28, 372, cw - 56);
        LabUI.Label(card, "try",
            "<b>Try it in four minutes:</b>  put four fields on a script - public int a, private int b, " +
            "public int C { get; set; }, public static int d. Open the Inspector: one shows. Add [SerializeField] " +
            "to b: two show. That is the whole rule, proved.",
            LabTheme.Small, LabTheme.InkMid).At(28, 386, cw - 56, 70);
    }
}
