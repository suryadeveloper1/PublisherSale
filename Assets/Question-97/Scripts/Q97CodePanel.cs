using UnityEngine;

/// <summary>Section 2 - the fix, in twenty lines.</summary>
public class Q97CodePanel : LabPanel
{
    public override string TabName { get { return "Buffer, then read late"; } }

    protected override void Build()
    {
        BuildCode();
        BuildSmall();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Two methods, and they fix four of the five causes", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "void OnNetworkState(int tick, Vector3 pos, Quaternion rot)\n" +
            "{\n" +
            "    if (tick <= lastTick) return;          <color=#A78BFA>// cause 3: drop the late packet</color>\n" +
            "    lastTick = tick;\n" +
            "    buffer.Enqueue(new Snap { t = Time.time, pos = pos, rot = rot });\n" +
            "}\n" +
            "\n" +
            "void Update()\n" +
            "{\n" +
            "    float renderTime = Time.time - interpDelay;   <color=#4ADE80>// deliberately 100 ms behind</color>\n" +
            "\n" +
            "    if (!FindPair(renderTime, out var a, out var b)) return;\n" +
            "    float u = Mathf.InverseLerp(a.t, b.t, renderTime);\n" +
            "\n" +
            "    transform.position = Vector3.Lerp(a.pos, b.pos, u);      <color=#4ADE80>// causes 1 and 2</color>\n" +
            "    transform.rotation = Quaternion.Slerp(a.rot, b.rot, u);  <color=#FFB454>// Slerp, not Lerp</color>\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 280);

        LabUI.Label(card, "b",
            "<b>The one comparison at the top is the whole \"jumps backwards\" fix.</b>  A tick number on every " +
            "state, and anything older than the last one applied is dropped without comment.\n\n" +
            "<b>And the rest is one idea: do not show state when it arrives, show it when you are ready.</b>  " +
            "Snapshots go into a buffer and the renderer reads a moment that is deliberately in the past, so there " +
            "is always data on both sides of it to blend between.\n\n" +
            "That is the same interpolation delay as the lag compensation question - and it is why the two questions " +
            "keep pointing at each other.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 280);
    }

    void BuildSmall()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "S", "Two small mistakes with large effects", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Lerping rotation instead of Slerping it.</b>  On a sharp corner the car turns in a way that is hard " +
            "to describe and immediately wrong to look at - and it is one letter.\n\n" +
            "<b>Driving position with MoveTowards.</b>  It moves at a fixed speed, so it falls behind when the car " +
            "accelerates and jerks when it slows. Between two snapshots the correct thing is a time-based Lerp - " +
            "the position is not chasing a target, it is being read off a timeline.\n\n" +
            "Both look like tuning problems and are not.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "T", "And how to test it at all", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Turn on the network simulator.</b>  Netcode and most libraries have one - latency, jitter and packet " +
            "loss, applied to a local build.\n\n" +
            "Test at <b>150 ms and five per cent loss</b>, not on a perfect connection.\n\n" +
            "<b>On localhost everything is smooth</b>, which is exactly why lag bugs are never found there and " +
            "always found by players. Saying that one sentence in an interview is a strong signal that you have " +
            "worked on real multiplayer rather than a tutorial one.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
