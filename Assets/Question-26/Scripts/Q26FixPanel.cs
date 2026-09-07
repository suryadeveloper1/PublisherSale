using UnityEngine;

/// <summary>Section 2 - what Z-fighting is, and the fixes in the order that pays.</summary>
public class Q26FixPanel : LabPanel
{
    public override string TabName { get { return "Fixing the flicker"; } }

    protected override void Build()
    {
        BuildWhat();
        BuildFixes();
    }

    void BuildWhat()
    {
        var card = LabUI.Card(Root, "W", "What the flicker actually is", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "Two surfaces are close enough that the depth buffer stores <b>the same number</b> for both. " +
            "So which one wins is decided by rounding - and rounding changes as the camera moves.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 820, 74);

        LabUI.Label(card, "b",
            "That is why it shimmers rather than simply being wrong: every frame the arithmetic lands a hair " +
            "differently and the winner swaps. It is also why it only happens in the distance - close to the camera " +
            "the buffer has precision to spare.\n\n" +
            "Nothing is broken. The depth buffer is doing exactly what it can afford to do.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 820, 130);

        var tell = LabUI.Round(card, "T", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 158);
        LabUI.Box(tell.transform, "acc", LabTheme.Amber).At(0, 0, W - 908, 3);
        LabUI.Label(tell.transform, "k", "HOW TO RECOGNISE IT IN ONE LOOK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(tell.transform, "b",
            "It gets worse the further away you look, it moves when the camera moves, and it happens between two " +
            "surfaces that are nearly coplanar - a road and its decal, a floor and a rug, two walls built in the " +
            "same place.\n\n" +
            "If it does not change with camera distance, it is not this.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, W - 956, 100);
    }

    void BuildFixes()
    {
        var card = LabUI.Card(Root, "F", "Four fixes, best first", 0, 292, W, 488);

        Fix(card, LabUI.CardTop, LabTheme.Green, "1", "Raise the near plane",
            "0.01 to 0.3, or as high as the game allows.",
            "By far the largest single change, because precision follows far divided by near and near is the " +
            "denominator. The limit is practical: the near plane is how close the camera can get to a wall before " +
            "the wall disappears. First-person games live around 0.1 to 0.3; a third-person camera can often afford 1.");

        Fix(card, LabUI.CardTop + 100f, LabTheme.Blue, "2", "Do not put two surfaces in the same place",
            "A centimetre of gap ends the argument permanently.",
            "The road decal, the poster on the wall, the rug on the floor. If they are not coplanar there is nothing " +
            "to resolve, at any distance, on any hardware. This is the fix that never comes back.");

        Fix(card, LabUI.CardTop + 200f, LabTheme.Violet, "3", "Use the tools built for coplanar surfaces",
            "Decal projectors, or Offset in the shader.",
            "URP's Decal Renderer Feature exists precisely for markings on a surface. In a custom shader, " +
            "Offset -1, -1 nudges the depth written rather than the geometry - the object stays where it is and " +
            "still wins the comparison.");

        Fix(card, LabUI.CardTop + 300f, LabTheme.Amber, "4", "Only then, lower the far plane",
            "1000 to 200, if the scene really is that small.",
            "Worth doing for culling - fewer objects considered - but as a precision fix it is close to a placebo. " +
            "The arithmetic on the first tab shows why: halving far barely moves the number, while a small rise in " +
            "near moves it by an order of magnitude.");

        LabUI.Label(card, "f",
            "Rank them that way out loud in an interview. Most candidates name the far plane first, and the ones who " +
            "explain why near matters more are visibly the ones who have chased this down in a real scene.",
            LabTheme.Body, LabTheme.InkMid).At(28, 428, W - 56, 46);
    }

    void Fix(Transform card, float y, Color c, string num, string name, string action, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 76);
        LabUI.Label(card, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 460, 28);
        LabUI.Label(card, "a", action, LabTheme.Small, LabTheme.Ink).At(84, y + 32, 460, 44);
        LabUI.Label(card, "w", why, LabTheme.Body, LabTheme.InkMid).At(576, y, W - 632, 80);
    }
}
