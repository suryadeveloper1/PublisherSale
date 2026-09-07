using UnityEngine;

/// <summary>Section 2 - "the enemy does not move at all", and the code for the handover.</summary>
public class Q79StuckPanel : LabPanel
{
    public override string TabName { get { return "It will not move"; } }

    protected override void Build()
    {
        BuildChecklist();
        BuildCode();
    }

    void BuildChecklist()
    {
        var card = LabUI.Card(Root, "C", "Five reasons, and how to tell them apart in a minute", 0, 0, W, 428);

        LabUI.Label(card, "h1", "REASON", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 380, 18);
        LabUI.Label(card, "h2", "HOW TO CHECK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(428, LabUI.CardTop, W - 484, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 110, LabTheme.Red, "The navmesh was never baked",
            "Window, AI, Navigation. The floor should be blue in the Scene view. If it is not, mark the floor Navigation Static and press Bake.");
        Row(card, 172, LabTheme.Amber, "The agent is not on the navmesh",
            "Log agent.isOnNavMesh. An enemy spawned two centimetres above the floor is enough to make it false.");
        Row(card, 234, LabTheme.Blue, "The target is off the mesh",
            "Log agent.pathStatus. PathPartial or PathInvalid means no complete route was found to where you asked.");
        Row(card, 296, LabTheme.Violet, "The agent radius is too large",
            "If the radius is wider than the corridor, no navmesh is generated there at all. Reduce it in the bake settings.");
        Row(card, 358, LabTheme.Cyan, "Two separate navmesh islands",
            "There is simply no route between the two platforms. That needs an Off-Mesh Link, or a NavMesh Link, for the jump.");
    }

    void Row(Transform card, float y, Color c, string reason, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 44);
        LabUI.Label(card, "r", reason, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 380, 44);
        LabUI.Label(card, "h", how, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(428, y, W - 484, 50);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "K", "And the handover, which is what the first tab is doing", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "IEnumerator Knockback(Vector3 force)\n" +
            "{\n" +
            "    agent.enabled = false;                    <color=#A78BFA>// 1  let the agent let go</color>\n" +
            "    rb.isKinematic = false;\n" +
            "    rb.AddForce(force, ForceMode.Impulse);\n" +
            "\n" +
            "    yield return new WaitForSeconds(0.5f);\n" +
            "    yield return new WaitUntil(() => rb.linearVelocity.sqrMagnitude < 0.05f);\n" +
            "\n" +
            "    rb.isKinematic = true;\n" +
            "    if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))\n" +
            "    {\n" +
            "        agent.Warp(hit.position);             <color=#4ADE80>// 2  Warp, not transform.position</color>\n" +
            "        agent.enabled = true;\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1060, 240);

        LabUI.Label(card, "b",
            "<b>Warp and SamplePosition are the two names worth remembering.</b>\n\n" +
            "Setting <b>transform.position</b> moves the object and leaves the agent's internal path believing it is " +
            "still where it was - so it walks back, or refuses to move at all.\n\n" +
            "And after a knockback the body may well have landed somewhere the navmesh does not cover, which is " +
            "what <b>SamplePosition</b> is for: it finds the nearest valid point within a radius.",
            LabTheme.Body, LabTheme.InkMid).At(1120, LabUI.CardTop, W - 1176, 240);
    }
}
