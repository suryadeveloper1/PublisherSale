using UnityEngine;

/// <summary>Section 2 - the answer: an event that lives inside the clip.</summary>
public class Q29EventPanel : LabPanel
{
    public override string TabName { get { return "The event lives in the clip"; } }

    protected override void Build()
    {
        BuildHow();
        BuildCode();
    }

    void BuildHow()
    {
        var card = LabUI.Card(Root, "H", "Three steps, and it never drifts again", 0, 0, W, 300);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;
        Step(card, 28,                 cw, LabTheme.Blue,  "1", "Scrub to the frame",
             "Open the Animation window with the clip selected and scrub until the blade is actually inside the " +
             "enemy. Not the frame it starts moving - the frame it connects.");
        Step(card, 28 + cw + 12f,      cw, LabTheme.Amber, "2", "Add Event",
             "The small marker button above the timeline. It drops an event at the playhead, and the event belongs " +
             "to the clip from then on.");
        Step(card, 28 + (cw + 12f) * 2, cw, LabTheme.Green, "3", "Name your function",
             "Type the method name - OnHitFrame. Unity will look for a public method with that name on a component " +
             "of the same GameObject as the Animator.");

        LabUI.Label(card, "f",
            "Now double the animator's speed, retime the clip, or swap it for a different swing entirely. The event " +
            "moves with it, because it is stored as a position in the clip rather than as a number of seconds.",
            LabTheme.Body, LabTheme.InkMid).At(28, 248, W - 56, 44);
    }

    void Step(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 162);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 30, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 34, 38);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(58, 22, cw - 80, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 90);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the method the event calls", 0, 324, W, 456);

        LabUI.Label(card, "code",
            "public class SwordAttack : MonoBehaviour\n" +
            "{\n" +
            "    [SerializeField] Transform hitPoint;\n" +
            "    [SerializeField] LayerMask enemyMask;\n" +
            "    [SerializeField] float radius = 0.8f;\n" +
            "    [SerializeField] int damage = 25;\n" +
            "\n" +
            "    readonly Collider[] hits = new Collider[8];   <color=#97A6BE>// reused, so no garbage</color>\n" +
            "\n" +
            "    <color=#4ADE80>// The Animation Event looks this method up by name.</color>\n" +
            "    <color=#4ADE80>// Rename it and the event stops firing - quietly.</color>\n" +
            "    public void OnHitFrame()\n" +
            "    {\n" +
            "        int n = Physics.OverlapSphereNonAlloc(hitPoint.position, radius, hits, enemyMask);\n" +
            "        for (int i = 0; i < n; i++)\n" +
            "        {\n" +
            "            var d = hits[i].GetComponent<IDamageable>();\n" +
            "            if (d != null) d.TakeDamage(damage);\n" +
            "        }\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 364);

        float x = 960f, w = W - 988f;
        LabUI.Label(card, "n1",
            "<b>Why the overlap check goes here too</b>\n\n" +
            "The hit test happens at the moment of contact, not continuously. So there is no trigger volume to enable " +
            "and disable, no OnTriggerEnter firing on the wind-up, and no chance of hitting twice.\n\n" +
            "One frame, one question, one answer.",
            LabTheme.Body, LabTheme.InkMid).At(x, LabUI.CardTop, w, 180);

        LabUI.Hairline(card, x, LabUI.CardTop + 196f, w);

        LabUI.Label(card, "n2",
            "<b>OverlapSphereNonAlloc, not OverlapSphere</b>\n\n" +
            "The plain version allocates a new array on every swing. In combat that is every few hundred " +
            "milliseconds, per enemy, forever - and it is the kind of allocation that only shows up as an " +
            "occasional stutter much later.\n\n" +
            "Pass a reusable buffer instead and the whole thing costs nothing.",
            LabTheme.Body, LabTheme.InkMid).At(x, LabUI.CardTop + 212f, w, 200);
    }
}
