using UnityEngine;

/// <summary>Section 3 - how to say it, and how to see it.</summary>
public class Q69AnswerPanel : LabPanel
{
    public override string TabName { get { return "Say it, then show it"; } }

    protected override void Build()
    {
        BuildAnswer();
        BuildSee();
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The sentence that changes the room", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "\"Particle count is the smallest of the reasons. The real cost is overdraw - how many times a " +
            "transparent particle is drawn over the one behind it.\"",
            26, LabTheme.Green).At(28, LabUI.CardTop, 1020, 90);

        LabUI.Label(card, "q",
            "\"I use Shuriken for effects the game reacts to - hits, healing, footsteps - because reading and " +
            "writing particles from C# and taking collision events is straightforward there. For big cinematic " +
            "effects I use VFX Graph, because it runs on the GPU and handles hundreds of thousands of particles; " +
            "the trade is that its data lives on the GPU so gameplay cannot easily reach it, and it needs compute " +
            "support so it will not run on older phones at all. On cost I always say the same thing: the count is " +
            "the small reason. What costs is overdraw. So I cut size and lifetime, trim the transparent edges out " +
            "of the texture, keep every VFX on one atlas and one material, and check it in the Scene view's " +
            "Overdraw mode.\"",
            19, LabTheme.InkMid).At(28, LabUI.CardTop + 100f, 1020, 230);

        var box = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(1076, LabUI.CardTop, W - 1132, 300);
        float bw = W - 1132;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "FIVE MINUTES, AND IT IS UNFORGETTABLE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Make a Particle System. Max Particles 50, Start Size 5.\n\n" +
            "Put the Scene view into <b>Overdraw</b> mode. The screen goes white.\n\n" +
            "Now Start Size 0.5 and count 500. Ten times the particles, and the screen is barely lit.\n\n" +
            "That picture is the answer. Anyone who has seen it never says \"reduce the particle count\" again.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 234);
    }

    void BuildSee()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "P", "Where it shows up in the Profiler", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>CPU side:</b>  <b>ParticleSystem.Update</b> on the main thread. If that line is large, you have too " +
            "many systems simulating, not too much fill - and pooling and culling modes are the fix.\n\n" +
            "<b>GPU side:</b>  the frame gets slower as the effect fills more of the screen, and walking towards it " +
            "makes it worse. That is overdraw, and no amount of trimming the count will help.\n\n" +
            "Two different symptoms, two different fixes. Knowing which one you have is the whole skill.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "M", "And the mobile-specific sting", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Transparent geometry is exactly what a tile-based mobile GPU handles worst - it writes no depth, so " +
            "nothing behind it can be skipped.\n\n" +
            "Which means a full-screen smoke effect is not \"a bit expensive on mobile\". It is often the single most " +
            "expensive thing in the frame, and it is usually the thing nobody thought to check.\n\n" +
            "Halving a particle's size cuts its area to a quarter. That one field is worth more than any other change " +
            "you can make to an effect.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
