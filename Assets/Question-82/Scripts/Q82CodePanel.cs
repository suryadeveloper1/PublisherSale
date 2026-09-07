using UnityEngine;

/// <summary>Section 2 - the director, and the delta-time trap hiding inside it.</summary>
public class Q82CodePanel : LabPanel
{
    public override string TabName { get { return "The director, and the trap"; } }

    protected override void Build()
    {
        BuildCode();
        BuildTrap();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "One manager, one cursor, one line of budget", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public class AiDirector : MonoBehaviour\n" +
            "{\n" +
            "    readonly List<Enemy> all = new();\n" +
            "    int cursor;\n" +
            "\n" +
            "    void Update()\n" +
            "    {\n" +
            "        if (all.Count == 0) return;\n" +
            "        int budget = Mathf.Max(1, all.Count / 10);   <color=#4ADE80>// a tenth of the list</color>\n" +
            "\n" +
            "        for (int i = 0; i < budget; i++)\n" +
            "        {\n" +
            "            var e = all[cursor];\n" +
            "            e.ThinkStep(Time.deltaTime * 10f);        <color=#FFB454>// ten frames' worth of time</color>\n" +
            "            cursor = (cursor + 1) % all.Count;        <color=#4ADE80>// and keep going round</color>\n" +
            "        }\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 300);

        LabUI.Label(card, "b",
            "<b>The enemies have no Update of their own.</b>  That removes the per-MonoBehaviour call overhead as " +
            "well as the work - the same point as Q37 - and it puts the ordering in your hands.\n\n" +
            "<b>And movement is not in here.</b>  Thinking can be late; moving cannot. An enemy that decides three " +
            "tenths of a second later is invisible to the player. An enemy that <b>moves</b> three tenths of a " +
            "second later is obvious to everybody.\n\n" +
            "That separation is the part of this answer that shows judgement rather than technique.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 300);
    }

    void BuildTrap()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "S", "What may be sliced, and what may not", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Slice freely:</b>  choosing a target, asking for a path, the can-I-see check, looking for cover, " +
            "changing state.\n\n" +
            "<b>Never slice:</b>  movement, animation, taking damage, physics.\n\n" +
            "<b>The rule underneath is one sentence:</b>  thinking may be late, appearing may not. Everything on the " +
            "first list happens between frames as far as the player is concerned; everything on the second is what " +
            "they are actually watching.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "T", "And the trap that hides in every version of this", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "If an enemy thinks every tenth frame, then <b>Time.deltaTime is wrong inside that function</b> - ten " +
            "frames have passed for it, not one.\n\n" +
            "Leave it and every cooldown runs ten times too slowly, every timer drifts, and the bug looks like a " +
            "design problem rather than a scheduling one.\n\n" +
            "<b>Two fixes:</b>  keep your own elapsed time with Time.time minus lastThink, or pass the scaled delta " +
            "in as the code above does. Either is fine; forgetting both is not.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
