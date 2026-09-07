using UnityEngine;

/// <summary>Section 3 - areas, throttling, and the answer.</summary>
public class Q79AreaPanel : LabPanel
{
    public override string TabName { get { return "Areas, cost, and the answer"; } }

    protected override void Build()
    {
        BuildAreas();
        BuildAnswer();
    }

    void BuildAreas()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "A", "NavMesh Areas - a slider that makes AI look clever", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "Every area has a <b>cost</b>. Give water a cost of 5 and road a cost of 1, and the AI will prefer the " +
            "road on its own - crossing the water only when there is no other way round.\n\n" +
            "<b>That is a behaviour, from a number, with no code at all.</b>  It is one of the highest returns " +
            "available in Unity's navigation and most projects never touch it.\n\n" +
            "And <b>agent.areaMask</b> goes further: some agents can be forbidden an area entirely. \"Zombies do not " +
            "go in the water\" is a mask, not a script.\n\n" +
            "Worth raising unprompted - it shows you have looked past SetDestination.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);

        var b = LabUI.Card(Root, "P", "And do not call SetDestination every frame", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "Each call asks for a <b>complete path calculation</b>. With a hundred enemies chasing a player, that is " +
            "a hundred path searches every frame, and it is a straightforward CPU spike.\n\n" +
            "<b>Instead: once every 0.2 to 0.5 seconds, and only when the target has actually moved</b> more than a " +
            "metre. The behaviour is indistinguishable and the CPU cost roughly halves.\n\n" +
            "The first tab has both versions on a switch, with the real number of calls per second next to it - " +
            "flick between them and watch it go from sixty to about three.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "Q", "The answer - lead with the mechanism, not the symptom", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>A NavMeshAgent moves the transform itself - it does not go through physics</b>, so it fights a " +
            "Rigidbody and a knockback appears to do nothing. My default is: the agent drives, and the Rigidbody is " +
            "kinematic so trigger and collision events still arrive.\n\n" +
            "When I do want a knockback, I disable the agent, make the body dynamic, apply the force, and when the " +
            "velocity settles I use <b>NavMesh.SamplePosition</b> to find the nearest valid point and " +
            "<b>agent.Warp</b> back - setting transform.position leaves the agent's internal path wrong.\n\n" +
            "If an enemy is not moving at all I log <b>isOnNavMesh</b> and <b>pathStatus</b> first, because it is " +
            "nearly always either an unbaked mesh or a target off it. And I call SetDestination every 0.3 seconds, " +
            "not every frame.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 240);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 240);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE CLASSROOM VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "The navmesh is a map with only the walkable routes coloured in.\n\n" +
            "The agent is a child following that map - looking at the map, not at the crowd in front of them.\n\n" +
            "The Rigidbody is the actual pushing and shoving. Leave both switched on and the child follows the map " +
            "some of the time and the shoving the rest, and shudders in between.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 176);
    }
}
