using UnityEngine;

/// <summary>Section 3 - the 2D trap, and what the Collision object actually carries.</summary>
public class Q14DataPanel : LabPanel
{
    public override string TabName { get { return "2D trap and data"; } }

    protected override void Build()
    {
        BuildTrap();
        BuildData();
        BuildStayExit();
    }

    void BuildTrap()
    {
        var card = LabUI.Card(Root, "Trap", "The most expensive confusion in 2D", 0, 0, W, 300);

        LabUI.Label(card, "b",
            "<b>OnTriggerEnter and OnTriggerEnter2D are two completely different methods.</b>\n\n" +
            "Put a BoxCollider2D on your object, write OnTriggerEnter(Collider other), and the code compiles " +
            "cleanly. No warning, no error, nothing in the console. It simply never runs.\n\n" +
            "Half of all \"my trigger is not working\" in a 2D project is this and nothing else. 2D collider, " +
            "2D method, every time.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 180);

        LabUI.Label(card, "c",
            "<color=#FB7185>// BoxCollider2D on the object, and this method:</color>\n" +
            "void OnTriggerEnter(Collider other) { }         <color=#FB7185>// compiles. never runs.</color>\n\n" +
            "<color=#4ADE80>// what it had to be:</color>\n" +
            "void OnTriggerEnter2D(Collider2D other) { }     <color=#4ADE80>// different method, different type</color>",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 160);
    }

    void BuildData()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Data", "What each callback hands you", 0, 324, cw, 456);

        LabUI.Label(card, "c1",
            "void OnCollisionEnter(Collision c)\n" +
            "{\n" +
            "    float force  = c.impulse.magnitude;        <color=#97A6BE>// how hard - scale damage from this</color>\n" +
            "    Vector3 p    = c.GetContact(0).point;      <color=#97A6BE>// where - put the spark here</color>\n" +
            "    Vector3 n    = c.GetContact(0).normal;     <color=#97A6BE>// which way - bounce along this</color>\n" +
            "\n" +
            "    if (c.gameObject.TryGetComponent(out Enemy e)) e.Hit(force);\n" +
            "}\n\n" +
            "void OnTriggerEnter(Collider other)\n" +
            "{\n" +
            "    <color=#FFB454>// no contact point here - a trigger only tells you WHO</color>\n" +
            "    if (other.CompareTag(\"Player\")) OpenDoor();\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(28, LabUI.CardTop, cw - 56, 240);

        LabUI.Hairline(card, 28, 330, cw - 56);
        LabUI.Label(card, "perf",
            "<b>Two small things worth doing</b>\n\n" +
            "<b>CompareTag(\"Player\")</b>, not other.tag == \"Player\". The second one allocates a string every " +
            "call, and a trigger is a hot path.\n\n" +
            "<b>TryGetComponent</b> rather than GetComponent plus a null check - it returns false on a miss with " +
            "no allocation at all.",
            LabTheme.Small, LabTheme.InkMid).At(28, 346, cw - 56, 100);
    }

    void BuildStayExit()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "SE", "Enter, Stay, Exit", cw + 24f, 324, cw, 456);

        Item(card, cw, 68,  LabTheme.Green,  "Enter and Exit fire once each",
             "One call as it goes in, one as it comes out. Cheap, and easy to reason about.");
        Item(card, cw, 156, LabTheme.Amber,  "Stay fires every physics step",
             "That is fifty times a second, per overlapping pair. Anything heavy in there is multiplied by fifty. " +
             "Cache what you can and keep it short.");
        Item(card, cw, 262, LabTheme.Red,    "Destroy inside a trigger and Exit never comes",
             "If you destroy the object while it is still inside, OnTriggerExit is never called. Any counter that " +
             "tracks \"how many are in the zone\" quietly drifts and never recovers.");

        LabUI.Hairline(card, 28, 372, cw - 56);
        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"I go in order - colliders, then a Rigidbody on at least one, then isTrigger, " +
            "then whether the script is on the object that actually has the collider, then the Layer Collision " +
            "Matrix, then the signature, then whether the object is active, then speed.\"",
            LabTheme.Small, LabTheme.InkMid).At(28, 386, cw - 56, 60);
    }

    void Item(Transform card, float cw, float y, Color c, string title, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "t", title, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, cw - 74, 26);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(46, y + 28, cw - 74, 70);
    }
}
