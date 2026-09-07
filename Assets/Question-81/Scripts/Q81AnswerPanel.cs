using UnityEngine;

/// <summary>Section 3 - the four cases in the diagram, and how to say it.</summary>
public class Q81AnswerPanel : LabPanel
{
    public override string TabName { get { return "Four cases, one answer"; } }

    protected override void Build()
    {
        BuildCases();
        BuildAnswer();
    }

    void BuildCases()
    {
        var card = LabUI.Card(Root, "C", "Four positions, and which check catches each one", 0, 0, W, 428);

        LabUI.Label(card, "h1", "WHERE THE PLAYER IS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 460, 18);
        LabUI.Label(card, "h2", "WHICH CHECK STOPS IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(508, LabUI.CardTop, 360, 18);
        LabUI.Label(card, "h3", "AND WHY THAT MATTERS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(888, LabUI.CardTop, W - 944, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Green, "In range, in the cone, clear line",
            "None - visible",
            "All three ran. This is the only case where the raycast was worth paying for.");
        Row(card, 184, LabTheme.Blue, "In the cone, but far away",
            "1  distance",
            "Rejected for the price of a subtraction and a comparison. No square root, no physics query.");
        Row(card, 256, LabTheme.Cyan, "Close, but behind the guard",
            "2  angle",
            "One dot product. Still nowhere near the cost of a raycast, and it covers most of a sweeping guard's time.");
        Row(card, 328, LabTheme.Violet, "In range and in the cone, behind a wall",
            "3  raycast",
            "The only case the expensive check exists for - and the reason it cannot simply be dropped.");
    }

    void Row(Transform card, float y, Color c, string where, string check, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 52);
        LabUI.Label(card, "w", where, 18, LabTheme.Ink, TextAnchor.UpperLeft).At(46, y, 460, 52);
        LabUI.Label(card, "c", check, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(508, y, 360, 52);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(888, y, W - 944, 60);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and the order is the whole of it", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"Three checks, and the order matters. <b>First distance</b>, because it is the cheapest - and I use " +
            "sqrMagnitude so there is no square root. <b>Then the angle</b>, to see whether the target is inside the " +
            "field of view cone. <b>And last the raycast</b>, which is the expensive one, to find out whether " +
            "something is in the way.\n\n" +
            "I cast from an eye transform at head height rather than from the feet, because a ray from the ground is " +
            "blocked by the slightest slope, and I compare the hit transform against the target rather than just " +
            "checking that nothing was hit.\n\n" +
            "For performance I run it every 0.2 seconds rather than every frame, spread the enemies across frames, " +
            "and switch it off entirely for distant ones. And in a real game I make it an <b>awareness meter</b> " +
            "rather than a boolean, so the player gets a chance to react and one bad raycast cannot raise the alarm.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS QUESTION IS ASKED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "It is the most common write-some-code question there is, and everybody knows the three checks.\n\n" +
            "<b>What separates answers is the ordering and the three small details</b> - squared distance, casting " +
            "from the eye, and comparing what the ray hit.\n\n" +
            "All three only turn up if you have actually written it and watched it fail.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
