using UnityEngine;

/// <summary>Section 2 - all nine, in the order they should be said.</summary>
public class Q95TablePanel : LabPanel
{
    public override string TabName { get { return "All nine, in order"; } }

    protected override void Build()
    {
        BuildTable();
        BuildAbove();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Crashes first, then performance, then design", 0, 0, W, 540);

        LabUI.Label(card, "h1", "#", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 76, 30, 18);
        LabUI.Label(card, "h2", "THE FAULT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(68, 76, 340, 18);
        LabUI.Label(card, "h3", "KIND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(428, 76, 110, 18);
        LabUI.Label(card, "h4", "WHY IT MATTERS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(558, 76, 620, 18);
        LabUI.Label(card, "h5", "THE FIX", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(1198, 76, W - 1254, 18);
        LabUI.Hairline(card, 28, 98, W - 56);

        for (int i = 0; i < Q95Faults.All.Length; i++)
        {
            var f = Q95Faults.All[i];
            Color c = Q95Faults.Tint(f.Kind);
            float y = 112 + i * 46f;

            LabUI.Box(card, "d", c).At(28, y + 2, 3, 36);
            LabUI.Label(card, "n", (i + 1).ToString(), 15, c, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(44, y, 30, 20);
            LabUI.Label(card, "t", f.Name, 15, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(68, y, 340, 40);
            LabUI.Label(card, "k", f.Kind.ToString(), 14, c, TextAnchor.UpperLeft).At(428, y, 110, 20);
            LabUI.Label(card, "w", f.Why, 14, LabTheme.InkMid, TextAnchor.UpperLeft).At(558, y, 620, 42);
            LabUI.Label(card, "f", f.Fix, 14, LabTheme.InkDim, TextAnchor.UpperLeft).At(1198, y, W - 1254, 42);
        }
    }

    void BuildAbove()
    {
        var card = LabUI.Card(Root, "A", "And two things that sit above the list", 0, 564, W, 216);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A1", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 120);
        LabUI.Label(a.transform, "n", "This class is doing two jobs", 19, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(a.transform, "b",
            "It spawns enemies and it decides when they attack. The attack decision belongs to the enemy - and " +
            "saying so is worth more than any single item on the list.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 60);

        var b = LabUI.Round(card, "A2", LabTheme.Surface2, LabUI.CardRadius)
            .At(28 + cw + 24f, LabUI.CardTop, cw, 120);
        LabUI.Label(b.transform, "n", "And the distance check should not exist", 19, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 16, cw - 48, 26);
        LabUI.Label(b.transform, "b",
            "Put a trigger collider on the enemy and let physics answer it. The best optimisation is the work that " +
            "does not happen - and this one is a loop over every enemy, every frame, replaced by nothing.",
            LabTheme.Small, LabTheme.InkMid).At(24, 48, cw - 48, 60);
    }
}
