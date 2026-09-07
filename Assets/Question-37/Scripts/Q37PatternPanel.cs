using UnityEngine;

/// <summary>Section 2 - why the crossing costs, and the pattern that pays for it once.</summary>
public class Q37PatternPanel : LabPanel
{
    public override string TabName { get { return "Why the call costs"; } }

    protected override void Build()
    {
        BuildBridge();
        BuildCode();
    }

    void BuildBridge()
    {
        var card = LabUI.Card(Root, "B", "The cost is not in your code. It is in getting to your code.", 0, 0, W, 336);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "2000 separate Update methods", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Unity keeps a list of every component that has an Update and calls each one from the engine side. " +
            "Every one of those calls crosses from native C++ into managed C#, and every crossing carries some " +
            "marshalling and a set of safety checks - is the object still alive, is it still enabled.\n\n" +
            "Two thousand objects is two thousand crossings, every frame, before a single line of yours runs.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "One Update, and a loop", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "One crossing, then two thousand ordinary method calls on the managed side - which are the cheapest " +
            "thing a CPU does.\n\n" +
            "It is also friendlier to the cache: the objects are walked in the order they sit in your list, rather " +
            "than in whatever order Unity happens to hold them.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 132);

        LabUI.Label(card, "f",
            "This is the question that separates people who have profiled a large scene from people who have not - " +
            "because the answer is somewhere nobody looks: not in the code being slow, but in there being so many " +
            "doors into it.",
            LabTheme.Body, LabTheme.InkMid).At(28, 286, W - 56, 44);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "The whole pattern, and it is smaller than people expect", 0, 360, W, 420);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// the object loses its Update and gains a plain method</color>\n" +
            "public class Enemy : MonoBehaviour, ITickable\n" +
            "{\n" +
            "    void OnEnable()  => TickManager.Add(this);\n" +
            "    void OnDisable() => TickManager.Remove(this);\n" +
            "\n" +
            "    public void Tick(float dt) { /* what used to be in Update */ }\n" +
            "}\n" +
            "\n" +
            "<color=#97A6BE>// and one object in the scene owns the only Update</color>\n" +
            "public class TickManager : MonoBehaviour\n" +
            "{\n" +
            "    static readonly List<ITickable> All = new List<ITickable>();\n" +
            "    public static void Add(ITickable t)    => All.Add(t);\n" +
            "    public static void Remove(ITickable t) => All.Remove(t);\n" +
            "\n" +
            "    void Update()\n" +
            "    {\n" +
            "        float dt = Time.deltaTime;\n" +
            "        for (int i = 0; i < All.Count; i++) All[i].Tick(dt);\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 860, 330);

        LabUI.Label(card, "b",
            "<b>Three things you get, not one</b>\n\n" +
            "<b>One crossing instead of thousands</b> - the reason people reach for it.\n\n" +
            "<b>Order you control.</b>  The list is yours, so you can decide what ticks before what without touching " +
            "Script Execution Order at all.\n\n" +
            "<b>A place to put time slicing.</b>  Once every object is ticked from one loop, running a quarter of " +
            "them per frame is a change to one line - and that is usually the bigger win of the two.\n\n" +
            "<b>And the cost</b>\n\n" +
            "The lifetime is now yours: an object that forgets to remove itself stays in the list after it is " +
            "destroyed. So the OnEnable/OnDisable pair is not optional here, and a List.Remove is O(n) - on a very " +
            "large list, swap-with-last instead.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 330);
    }
}
