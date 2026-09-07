using UnityEngine;

/// <summary>Section 2 - the method itself, and what happens at 200 guards.</summary>
public class Q81CodePanel : LabPanel
{
    public override string TabName { get { return "The method, written out"; } }

    protected override void Build()
    {
        BuildCode();
        BuildScale();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Distance, then angle, then the raycast", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public bool CanSee(Transform target)\n" +
            "{\n" +
            "    Vector3 to = target.position - eye.position;\n" +
            "\n" +
            "    <color=#4ADE80>// 1  DISTANCE - the cheapest. Squared, so no square root.</color>\n" +
            "    if (to.sqrMagnitude > viewRange * viewRange) return false;\n" +
            "\n" +
            "    <color=#4ADE80>// 2  ANGLE - still cheap.</color>\n" +
            "    if (Vector3.Angle(eye.forward, to) > fovDegrees * 0.5f) return false;\n" +
            "\n" +
            "    <color=#FB7185>// 3  RAYCAST - the expensive one, so it goes last.</color>\n" +
            "    if (Physics.Raycast(eye.position, to.normalized, out var hit,\n" +
            "                        to.magnitude, obstacleMask | targetMask))\n" +
            "        return hit.transform == target;\n" +
            "\n" +
            "    return false;\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 300);

        LabUI.Label(card, "b",
            "<b>The whole question is the ordering.</b>  A raycast is expensive and a distance comparison is very " +
            "nearly free, so the raycast only runs when the other two have already agreed there is something worth " +
            "looking at.\n\n" +
            "In the first tab that ordering is counted: watch <b>raycasts avoided</b> stay high while the guard " +
            "sweeps, because most of the time the target is behind them or too far away and the expensive check " +
            "never runs at all.\n\n" +
            "Writing the checks in the other order gives exactly the same behaviour and a very different profile.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 300);
    }

    void BuildScale()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "S", "And when there are 200 guards", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "Every guard casting every frame is two hundred raycasts per frame, and the ordering above does not " +
            "save you from that on its own.\n\n" +
            "<b>Three fixes, and they compose:</b>\n\n" +
            "Check every 0.2 seconds instead of every frame. Spread the guards across different frames so they do " +
            "not all check on the same one - which is the next question. And switch the check off entirely for " +
            "guards sixty metres away: something that far should not even be trying to look.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "M", "The step past the question", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "In a real game \"can see\" is not a switch. It is an <b>awareness meter</b> filling from zero to one - " +
            "quickly when the player is close and in the open, slowly when they are far or in cover.\n\n" +
            "<b>Two things come free with that.</b>  The player gets a moment to react, which is the whole texture " +
            "of a stealth game. And one bad frame - a raycast that clipped a corner - cannot raise the alarm on its " +
            "own, because a single frame barely moves the meter.\n\n" +
            "The first tab has the meter running underneath the counters.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
