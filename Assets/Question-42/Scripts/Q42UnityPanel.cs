using UnityEngine;

/// <summary>Section 3 - the Unity-specific catch that shows you have used this rather than read about it.</summary>
public class Q42UnityPanel : LabPanel
{
    public override string TabName { get { return "The Unity catch"; } }

    protected override void Build()
    {
        BuildCatch();
        BuildWorkarounds();
    }

    void BuildCatch()
    {
        var card = LabUI.Card(Root, "C", "Unity cannot serialize an interface field", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#FB7185>[SerializeField] private IDamageable target;   // never appears in the Inspector</color>",
            19, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 34);

        LabUI.Label(card, "b",
            "The serializer works on concrete types it can create - it has no way to know which class to instantiate " +
            "for an interface, so the field is silently skipped. No error, no warning, and no slot in the " +
            "Inspector.\n\n" +
            "This is the moment everybody meets the limit, usually about ten minutes after deciding interfaces are " +
            "the answer to everything. Mentioning it unprompted says you have written this rather than read about " +
            "it - which is exactly what the question is probing.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 44f, 900, 150);

        LabUI.Label(card, "n",
            "<b>Note it is only the Inspector.</b>\n\n" +
            "Interfaces work perfectly at runtime - GetComponent, TryGetComponent, lists, parameters, all of it. It " +
            "is only assigning one by dragging that does not work.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 180);
    }

    void BuildWorkarounds()
    {
        var card = LabUI.Card(Root, "W", "Three ways round it, in the order most people meet them", 0, 292, W, 488);

        Way(card, LabUI.CardTop, LabTheme.Blue, "1", "Find it at runtime",
            "TryGetComponent<IDamageable>(out var d)",
            "The one used on the first tab, and usually the right answer. Nothing needs to be assigned in the " +
            "Inspector at all, because the question is asked at the moment of contact.");

        Way(card, LabUI.CardTop + 116f, LabTheme.Amber, "2", "Serialize the concrete type, cast in Awake",
            "[SerializeField] MonoBehaviour targetObject;\nIDamageable target;\nvoid Awake() => target = targetObject as IDamageable;",
            "Works, and gives you the drag-and-drop. The cost is that nothing stops somebody dragging in the wrong " +
            "component, and you only find out at runtime - so validate it in OnValidate and log a clear message.");

        Way(card, LabUI.CardTop + 232f, LabTheme.Green, "3", "[SerializeReference]",
            "[SerializeReference] IDamageable target;",
            "Unity can serialize by reference rather than by value, which handles interfaces and polymorphism " +
            "properly. It stores type information alongside the data, so it is heavier - and it is for plain C# " +
            "objects, not for pointing at a MonoBehaviour in the scene.");

        LabUI.Label(card, "f",
            "<b>In practice, one is almost always enough.</b>  The times you genuinely want to drag a specific " +
            "interface implementation into a slot are rarer than they first appear - most of the time you are " +
            "asking \"can this thing do X\" about something you just collided with, and that needs no serialization " +
            "at all.",
            LabTheme.Body, LabTheme.InkMid).At(28, 400, W - 56, 66);
    }

    void Way(Transform card, float y, Color c, string num, string name, string code, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 96);
        LabUI.Label(card, "n", num, 26, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 480, 28);
        LabUI.Label(card, "c", code, 16, LabTheme.Ink).At(84, y + 34, 620, 70);
        LabUI.Label(card, "b", body, LabTheme.Body, LabTheme.InkMid).At(740, y, W - 796, 100);
    }
}
