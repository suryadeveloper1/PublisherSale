using UnityEngine;

/// <summary>Section 2 - the rewind itself, and the trade nobody can escape.</summary>
public class Q76RewindPanel : LabPanel
{
    public override string TabName { get { return "The rewind, and its price"; } }

    protected override void Build()
    {
        BuildCode();
        BuildTrade();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "What the server does when a shot arrives", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "void OnShotFired(Player shooter, Ray ray, int clientTick)\n" +
            "{\n" +
            "    float rewind = RttOf(shooter) * 0.5f + InterpDelayOf(shooter);   <color=#97A6BE>// half a trip + 100 ms</color>\n" +
            "    rewind = Mathf.Clamp(rewind, 0f, 0.25f);       <color=#FB7185>// never further than 250 ms</color>\n" +
            "\n" +
            "    RewindAllHitboxes(rewind);                     <color=#A78BFA>// put everyone where they were</color>\n" +
            "    bool hit = Physics.Raycast(ray, out var h, 100f, hitboxMask);\n" +
            "    RestoreAllHitboxes();                          <color=#A78BFA>// and immediately back again</color>\n" +
            "\n" +
            "    if (hit) ApplyDamage(h);\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 200);

        LabUI.Label(card, "b",
            "<b>The clamp is not a detail.</b>  Without it, a client claiming an enormous ping could ask the server " +
            "to rewind arbitrarily far - and that is a cheat, not a feature. 250 ms is the usual ceiling.\n\n" +
            "<b>And the restore happens in the same call.</b>  Everything is put back before anything else runs, so " +
            "no other system ever sees the rewound world.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 214f, 1000, 130);

        var box = LabUI.Round(card, "R", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1060, LabUI.CardTop, W - 1116, 300);
        float bw = W - 1116;
        LabUI.Box(box.transform, "acc", LabTheme.Green).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "TWO RULES FOR INTERPOLATION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>Buffer two network ticks.</b>  At 20 Hz that is about 100 ms - enough that a single lost packet " +
            "changes nothing visible, because the next one has already arrived.\n\n" +
            "<b>Send teleports as their own flag.</b>  Otherwise the client will smooth the teleport too, and the " +
            "player will appear to fly across the whole map at constant speed.\n\n" +
            "Both are small, and both are the difference between a game that looks stable and one that does not.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildTrade()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "T", "And the trade cannot be escaped", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Without lag compensation</b>, a player on a high ping misses everything. The game is simply broken " +
            "for them.\n\n" +
            "<b>With it</b>, a player on a low ping occasionally dies after reaching cover - because the shooter, in " +
            "their own past, could still see them.\n\n" +
            "<b>Both cannot be right at once</b>, because the two players are looking at two different moments of " +
            "the same truth. Every studio has made the same call: <b>believe the shooter</b>, because aiming " +
            "correctly and being told you missed is the most infuriating thing a shooter can do to a player.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "B", "Tick rate is a bill, not a quality setting", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "The server does not need to send at 60 Hz. Most games run at <b>20 to 30</b>, and interpolation covers " +
            "the gaps.\n\n" +
            "<b>Bandwidth scales directly with tick rate</b>, so going from 30 to 60 doubles the server bill for " +
            "movement traffic - and if interpolation is set up properly, players will not be able to tell.\n\n" +
            "So the order is: get interpolation right first, and raise the tick rate afterwards if there is still a " +
            "reason to.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
