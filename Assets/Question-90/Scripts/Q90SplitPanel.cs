using UnityEngine;

/// <summary>Section 2 - the two versions of the same behaviour, side by side.</summary>
public class Q90SplitPanel : LabPanel
{
    public override string TabName { get { return "Glue, not brain"; } }

    protected override void Build()
    {
        BuildCode();
        BuildWhat();
    }

    void BuildCode()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "B", "Everything in one place", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "code",
            "class PlayerController : MonoBehaviour\n" +
            "{\n" +
            "    void Update()\n" +
            "    {\n" +
            "        if (Input.GetKey(KeyCode.Space)\n" +
            "            && grounded && stamina > 10)\n" +
            "        {\n" +
            "            stamina -= 10;\n" +
            "            rb.AddForce(Vector3.up * 8f, ...);\n" +
            "            audio.Play();\n" +
            "            ui.stamina.fillAmount = stamina / 100f;\n" +
            "        }\n" +
            "    }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 230);
        LabUI.Label(a, "n",
            "<b>To check one rule</b> - \"no jump below ten stamina\" - <b>you need the whole scene.</b>  Input, " +
            "decision, physics, audio and UI are all the same five lines.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 244f, cw - 56, 100);

        var b = LabUI.Card(Root, "G", "Decision apart, effects apart", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b, "code",
            "<color=#4ADE80>// no Unity at all - plain C#</color>\n" +
            "public class JumpRule\n" +
            "{\n" +
            "    public bool CanJump(bool grounded,\n" +
            "                        float stamina, float cost)\n" +
            "        => grounded && stamina >= cost;\n" +
            "}\n" +
            "\n" +
            "<color=#97A6BE>// and the MonoBehaviour only connects things</color>\n" +
            "void Update()\n" +
            "{\n" +
            "    if (input.JumpPressed\n" +
            "        && rule.CanJump(grounded, stamina, 10))\n" +
            "        DoJump();\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 250);
        LabUI.Label(b, "n",
            "<b>The same rule is now one line of test</b>, and the MonoBehaviour got thinner in the process - which " +
            "is a second benefit that arrives without being asked for.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 262f, cw - 56, 90);
    }

    void BuildWhat()
    {
        var card = LabUI.Card(Root, "W", "Four things to take out, and how", 0, 452, W, 328);

        LabUI.Label(card, "h1", "WHAT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 56, 300, 18);
        LabUI.Label(card, "h2", "HOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(348, 56, W - 404, 18);
        LabUI.Hairline(card, 28, 78, W - 56);

        Row(card, 92, LabTheme.Blue, "Input",
            "Do not read the device directly - take an IInputSource. In a test you hand it fake input, and replays and AI-controlled players fall out of the same interface for free.");
        Row(card, 152, LabTheme.Amber, "Time",
            "Do not reach for Time.deltaTime inside the function - take it as a parameter. \"Five seconds went by\" becomes one line instead of a coroutine and a real wait.");
        Row(card, 212, LabTheme.Violet, "Randomness",
            "Inject a seeded generator instead of calling Random.value. Otherwise the test passes on Tuesday and fails on Wednesday, and nobody trusts it again.");
        Row(card, 272, LabTheme.Cyan, "The outside world",
            "Audio, UI, VFX, analytics - all behind interfaces. Fake in a test, real in the game. The same pattern as the platform code question.");
    }

    void Row(Transform card, float y, Color c, string what, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 42);
        LabUI.Label(card, "w", what, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 300, 44);
        LabUI.Label(card, "h", how, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(348, y, W - 404, 50);
    }
}
