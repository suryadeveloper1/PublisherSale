using UnityEngine;

/// <summary>Section 2 - Shuriken against VFX Graph, on the axes that decide it.</summary>
public class Q69ChoosePanel : LabPanel
{
    public override string TabName { get { return "Shuriken or VFX Graph"; } }

    protected override void Build()
    {
        BuildTable();
        BuildRule();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Two systems, and the choice is about where the data lives", 0, 0, W, 428);

        float col = (W - 56f - 340f - 24f) / 2f;
        LabUI.Label(card, "h1", "", LabTheme.Caption, LabTheme.InkDim).At(28, LabUI.CardTop, 320, 18);
        LabUI.Label(card, "h2", "PARTICLE SYSTEM  (SHURIKEN)", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368, LabUI.CardTop, col, 18);
        LabUI.Label(card, "h3", "VFX GRAPH", LabTheme.Caption, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(368 + col + 24f, LabUI.CardTop, col, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 110, col, "Where it runs",
            "On the CPU. Every particle is simulated on the main thread.",
            "On the GPU, in a compute shader.");

        Row(card, 178, col, "How many",
            "Thousands is comfortable.",
            "Hundreds of thousands, easily.");

        Row(card, 246, col, "Talking to gameplay",
            "Easy. OnParticleCollision, triggers, and reading or writing particles from C#.",
            "Hard. The data is on the GPU and the CPU cannot casually read it back.");

        Row(card, 330, col, "Where it runs at all",
            "Everywhere, including old phones.",
            "Needs compute shader support. On older mobile it simply does not run.");
    }

    void Row(Transform card, float y, float col, string label, string a, string b)
    {
        LabUI.Label(card, "l", label, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(28, y, 320, 44);
        LabUI.Label(card, "a", a, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(368, y, col, 62);
        LabUI.Label(card, "b", b, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(368 + col + 24f, y, col, 62);
    }

    void BuildRule()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "A", "So the rule is about the effect's job", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Shuriken for anything the game reacts to.</b>  A bullet hit, a heal, footstep dust - things that need " +
            "a collision event or a value read out of them mid-flight.\n\n" +
            "<b>VFX Graph for spectacle.</b>  A storm, a sea of fire, a magic set piece - a lot of particles that " +
            "nothing needs to ask a question about.\n\n" +
            "Put like that, they stop competing. Most projects use both, for different things.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "H", "Two mistakes that hide well", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Play On Awake left on.</b>  Forty effects sitting in a scene keep simulating on the CPU even when " +
            "nothing is looking at them, unless the Culling Mode is right. Set it to <b>Pause</b> rather than Pause " +
            "and Catch-up, or they all recompute at once the moment they come back into view.\n\n" +
            "<b>A separate material per effect.</b>  That breaks particle batching completely. Put every VFX texture " +
            "in one atlas, share one material, and the whole lot goes out in a single draw.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
