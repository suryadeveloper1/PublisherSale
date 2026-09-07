using UnityEngine;

/// <summary>Section 2 - the two shapes, drawn, and the code for each.</summary>
public class Q43ShapePanel : LabPanel
{
    public override string TabName { get { return "The two shapes"; } }

    protected override void Build()
    {
        BuildDiagram();
        BuildCode();
    }

    void BuildDiagram()
    {
        var card = LabUI.Card(Root, "D", "Same behaviour, two very different shapes", 0, 0, W, 396);

        float half = (W - 56f - 24f) / 2f;

        // Left - the coin knows everybody
        LabUI.Label(card, "l1", "THE COIN KNOWS EVERYBODY", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, half, 18);
        Node(card, 28 + half * 0.5f - 90f, LabUI.CardTop + 30f, 180, LabTheme.Red, "Coin");
        string[] names = { "Score", "UI", "Audio", "Achieve" };
        float bw = (half - 36f) / 4f;
        for (int i = 0; i < 4; i++)
        {
            float x = 28 + i * (bw + 12f);
            LabUI.Box(card, "w", LabTheme.Red.A(0.5f)).At(x + bw * 0.5f, LabUI.CardTop + 92f, 2, 56);
            Node(card, x, LabUI.CardTop + 152f, bw, LabTheme.Red, names[i]);
        }
        LabUI.Label(card, "l1b", "4 dependencies, and a fifth reaction means editing the coin again.",
                    LabTheme.Small, LabTheme.InkMid).At(28, LabUI.CardTop + 216f, half, 40);

        // Right - the coin knows one thing
        float rx = 28 + half + 24f;
        LabUI.Label(card, "r1", "THE COIN KNOWS ONE THING", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(rx, LabUI.CardTop, half, 18);
        Node(card, rx + half * 0.5f - 90f, LabUI.CardTop + 30f, 180, LabTheme.Green, "Coin");
        LabUI.Box(card, "w", LabTheme.Green.A(0.5f)).At(rx + half * 0.5f, LabUI.CardTop + 92f, 2, 20);
        Node(card, rx + half * 0.5f - 130f, LabUI.CardTop + 112f, 260, LabTheme.Cyan, "CoinCollected");
        for (int i = 0; i < 4; i++)
        {
            float x = rx + i * (bw + 12f);
            LabUI.Box(card, "w", LabTheme.Cyan.A(0.5f)).At(x + bw * 0.5f, LabUI.CardTop + 174f, 2, 20);
            Node(card, x, LabUI.CardTop + 194f, bw, LabTheme.Cyan, names[i]);
        }
        LabUI.Label(card, "r1b", "1 dependency on each side, and a fifth reaction touches nothing that already works.",
                    LabTheme.Small, LabTheme.InkMid).At(rx, LabUI.CardTop + 258f, half, 40);

        LabUI.Label(card, "f",
            "Notice the arrows on the right point <b>inward</b>, at the channel, from both directions. Nobody points " +
            "at anybody. That is the property worth naming - not \"we use events\", but \"nothing in this picture " +
            "knows the name of anything else in it\".",
            LabTheme.Body, LabTheme.InkMid).At(28, 336, W - 56, 46);
    }

    void Node(Transform card, float x, float y, float w, Color c, string label)
    {
        var box = LabUI.Round(card, "N", c.A(0.16f), LabUI.ChipRadius).At(x, y, w, 52);
        LabUI.Label(box.transform, "t", label, 17, c, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the code on both sides", 0, 420, W, 360);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "THE COIN  -  IN FULL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "[SerializeField] CoinCollectedChannel coinCollected;\n" +
            "[SerializeField] int value = 10;\n\n" +
            "void OnTriggerEnter(Collider other)\n" +
            "{\n" +
            "    coinCollected.Raise(value);\n" +
            "    Destroy(gameObject);\n" +
            "}",
            16, LabTheme.InkMid).At(24, 48, cw - 48, 140);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "ANY LISTENER  -  ALSO IN FULL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "[SerializeField] CoinCollectedChannel coinCollected;\n\n" +
            "void OnEnable()  => coinCollected.OnRaised += Handle;\n" +
            "void OnDisable() => coinCollected.OnRaised -= Handle;\n\n" +
            "void Handle(int value) { score += value; }",
            16, LabTheme.InkMid).At(24, 48, cw - 48, 140);

        LabUI.Label(card, "f",
            "Neither file contains the other's name. The only shared thing is an asset both of them were dragged " +
            "onto - which also means a designer can rewire it, and it works when the two objects live in scenes " +
            "that never exist at the same time.",
            LabTheme.Body, LabTheme.InkMid).At(28, 288, W - 56, 60);
    }
}
