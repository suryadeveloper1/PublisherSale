using UnityEngine;

/// <summary>Section 2 - when pooling pays, when it does not, and prewarming.</summary>
public class Q35WhenPanel : LabPanel
{
    public override string TabName { get { return "When it is worth it"; } }

    protected override void Build()
    {
        BuildWhen();
        BuildPrewarm();
    }

    void BuildWhen()
    {
        var card = LabUI.Card(Root, "W", "Pooling is not free, so it has to be earning something", 0, 0, W, 372);

        float cw = (W - 56f - 24f) / 2f;

        var yes = LabUI.Round(card, "Y", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 244);
        LabUI.Box(yes.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(yes.transform, "n", "Pool it", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Items(yes.transform, cw, LabTheme.Green, new[] {
            "Bullets and projectiles",
            "Enemies in a wave-based game",
            "Damage numbers and hit effects",
            "Particle systems that fire repeatedly",
            "UI rows in a long scrolling list" });
        LabUI.Label(yes.transform, "f", "Anything that appears and disappears repeatedly during play.",
                    LabTheme.Small, LabTheme.InkDim).At(24, 206, cw - 48, 30);

        var no = LabUI.Round(card, "N", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 244);
        LabUI.Box(no.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(no.transform, "n", "Do not", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Items(no.transform, cw, LabTheme.Red, new[] {
            "The boss - there is one of it",
            "Level geometry, loaded once",
            "The player",
            "Anything created twice per level",
            "Anything you have not measured" });
        LabUI.Label(no.transform, "f", "A pool for a single object is complexity with nothing to show for it.",
                    LabTheme.Small, LabTheme.InkDim).At(24, 206, cw - 48, 30);

        LabUI.Label(card, "cost",
            "<b>What it costs you.</b>  Memory held from the start rather than taken when needed, and a lifetime " +
            "that is now your responsibility instead of the engine's. Both are worth paying for a thousand bullets " +
            "and neither is worth paying for one boss.",
            LabTheme.Body, LabTheme.InkMid).At(28, 320, W - 56, 46);
    }

    void Items(Transform parent, float cw, Color c, string[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 60f + i * 28f;
            LabUI.Box(parent, "d", c).At(24, y + 5, 3, 14);
            LabUI.Label(parent, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 24);
        }
    }

    void BuildPrewarm()
    {
        var card = LabUI.Card(Root, "P", "Fill it before anyone is looking", 0, 396, W, 384);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A pool that starts empty gives you the hitch you built it to avoid - just once, at the worst possible " +
            "moment.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 780, 60);

        LabUI.Label(card, "b",
            "The first burst of fifty bullets is fifty Instantiate calls in one frame, because the pool has nothing " +
            "to hand out yet. Which is precisely the stall you were trying to remove, moved to the first fight " +
            "instead of spread across the level.\n\n" +
            "So fill it during loading: create the objects and immediately release them. The cost lands on a loading " +
            "screen, where nobody is measuring frame time.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 70f, 780, 150);

        LabUI.Label(card, "code",
            "void Prewarm(int n)\n" +
            "{\n" +
            "    var temp = new Q35Bullet[n];\n" +
            "    for (int i = 0; i < n; i++) temp[i] = pool.Get();     <color=#97A6BE>// makes them</color>\n" +
            "    for (int i = 0; i < n; i++) pool.Release(temp[i]);    <color=#97A6BE>// parks them</color>\n" +
            "}",
            17, LabTheme.InkMid).At(848, LabUI.CardTop, W - 904, 160);

        LabUI.Label(card, "note",
            "<b>And decide what happens when it runs dry.</b>\n\n" +
            "Grow the pool, and memory climbs under pressure. Or recycle the oldest, and a bullet vanishes " +
            "mid-flight. Both are defensible; having chosen deliberately is the part worth saying out loud.",
            LabTheme.Body, LabTheme.InkMid).At(848, LabUI.CardTop + 172f, W - 904, 140);

        LabUI.Label(card, "task",
            "<b>Eight minutes.</b>  Build a gun that fires one bullet per frame and destroys it after two seconds. " +
            "Watch the Profiler's memory graph draw a sawtooth with spikes in it. Then do the same thing through an " +
            "ObjectPool and watch it become a flat line.",
            LabTheme.Small, LabTheme.InkDim).At(28, 300, 780, 66);
    }
}
