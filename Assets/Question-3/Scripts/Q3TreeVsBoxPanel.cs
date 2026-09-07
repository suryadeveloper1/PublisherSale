using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the tree you get stuck in, next to the box you do not.
/// </summary>
public class Q3TreeVsBoxPanel : LabPanel
{
    public override string TabName { get { return "A tree, or a box"; } }

    protected override void Build()
    {
        float cw = (W - 24f) / 2f;   // 884

        BuildTree(cw);
        BuildBox(cw);
        BuildTable();
    }

    // =========================================================================
    void BuildTree(float cw)
    {
        var card = LabUI.Card(Root, "Tree", "Inheritance - a tree", 0, 0, cw, 470);
        LabUI.CardNote(card, "one parent only");

        Node(card, 342, 90,  200, 56, LabTheme.Blue,  "Enemy",         false);
        Node(card, 100, 210, 220, 56, LabTheme.Blue,  "FlyingEnemy",   false);
        Node(card, 564, 210, 220, 56, LabTheme.Blue,  "ShootingEnemy", false);
        Node(card, 322, 330, 240, 56, LabTheme.Red,   "FlyingShootingEnemy?", true);

        // Enemy -> the two children
        Line(card, 441, 146, 2, 32);
        Line(card, 210, 178, 464, 2);
        Line(card, 210, 178, 2, 32);
        Line(card, 672, 178, 2, 32);

        // the two children -> the impossible fourth class
        Line(card, 210, 266, 2, 34);
        Line(card, 672, 266, 2, 34);
        Line(card, 210, 300, 464, 2);
        Line(card, 441, 300, 2, 30);

        LabUI.Label(card, "note",
            "C# gives a class exactly one parent. The moment an enemy has to fly <b>and</b> shoot, this shape " +
            "cannot express it - and the base class slowly collects everything.",
            LabTheme.Small, LabTheme.InkMid).At(LabUI.CardPad, 400, cw - LabUI.CardPad * 2f, 50);
    }

    void Node(Transform card, float x, float y, float w, float h, Color c, string text, bool dashed)
    {
        LabUI.Round(card, "node", c.A(dashed ? 0.12f : 0.16f), 10).At(x, y, w, h);
        LabUI.Label(card, "t", text, dashed ? 16 : 17, c, TextAnchor.MiddleCenter, FontStyle.Bold)
            .At(x, y, w, h);
    }

    void Line(Transform card, float x, float y, float w, float h)
    {
        LabUI.Box(card, "line", LabTheme.Line).At(x, y, w, h);
    }

    // =========================================================================
    void BuildBox(float cw)
    {
        var card = LabUI.Card(Root, "Box", "Composition - a box", cw + 24f, 0, cw, 470);
        LabUI.CardNote(card, "as many pieces as you like");

        var box = LabUI.Round(card, "go", LabTheme.Surface2, 12).At(28, 90, cw - 56f, 258);

        LabUI.Label(box.transform, "n", "GameObject   \"Enemy_04\"", 18, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 16, 500, 24);

        float pw = (cw - 56f - 60f) / 2f;
        Piece(box.transform, 20,           68,  pw, LabTheme.Violet, "Transform", "always there");
        Piece(box.transform, 40 + pw,      68,  pw, LabTheme.Red,    "Health",    "hit points");
        Piece(box.transform, 20,           132, pw, LabTheme.Cyan,   "FlyMovement", "bobs");
        Piece(box.transform, 40 + pw,      132, pw, LabTheme.Amber,  "Shooter",   "fires");
        Piece(box.transform, 20,           196, pw, LabTheme.Green,  "LootDropper", "drops a coin");
        Piece(box.transform, 40 + pw,      196, pw, LabTheme.InkDim, "+ anything else", "no limit");

        LabUI.Label(card, "note",
            "A new enemy is the same pieces in a different mix. No new class, no chain, and every piece is " +
            "reusable on any other object in the game.",
            LabTheme.Small, LabTheme.InkMid).At(LabUI.CardPad, 400, cw - LabUI.CardPad * 2f, 50);
    }

    void Piece(Transform box, float x, float y, float w, Color c, string name, string tag)
    {
        LabUI.Round(box, "p", c.A(0.15f), 8).At(x, y, w, 52);
        LabUI.Label(box, "n", name, 16, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x + 14, y + 8, w - 28, 22);
        LabUI.Label(box, "t", tag, 12, LabTheme.InkDim, TextAnchor.UpperLeft).At(x + 14, y + 30, w - 28, 18);
    }

    // =========================================================================
    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "The same four enemies, built both ways", 0, 494, W, 286);
        LabUI.CardNote(card, "four classes and a dead end,  or five small components");

        LabUI.Label(card, "h1", "ENEMY",            LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 200, 20);
        LabUI.Label(card, "h2", "WITH INHERITANCE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(260,  LabUI.CardTop, 700, 20);
        LabUI.Label(card, "h3", "WITH COMPOSITION", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(1000, LabUI.CardTop, 764, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, "Grunt",  "class Grunt : Enemy",                    LabTheme.InkMid, "Health + Walk");
        Row(card, 150, "Flyer",  "class FlyingEnemy : Enemy",              LabTheme.InkMid, "Health + Fly");
        Row(card, 194, "Turret", "class ShootingEnemy : Enemy",            LabTheme.InkMid, "Health + Shooter");
        Row(card, 238, "Boss",   "class FlyingShootingEnemy : ???  stuck", LabTheme.Red,    "Health + Fly + Shooter + Loot");
    }

    void Row(Transform card, float y, string name, string inherit, Color ic, string compose)
    {
        LabUI.Label(card, "n", name,    17, LabTheme.Ink,   TextAnchor.UpperLeft, FontStyle.Bold).At(28,   y, 200, 26);
        LabUI.Label(card, "i", inherit, 16, ic,             TextAnchor.UpperLeft).At(260,  y, 720, 26);
        LabUI.Label(card, "c", compose, 16, LabTheme.Green, TextAnchor.UpperLeft).At(1000, y, 764, 26);
    }
}
