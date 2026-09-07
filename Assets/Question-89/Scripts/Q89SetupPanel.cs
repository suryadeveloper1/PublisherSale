using UnityEngine;

/// <summary>Section 3 - the setup, the two shapes of test, and the answer.</summary>
public class Q89SetupPanel : LabPanel
{
    public override string TabName { get { return "Setup, and the answer"; } }

    protected override void Build()
    {
        BuildCode();
        BuildAnswer();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "What the two shapes actually look like", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "using NUnit.Framework;\n" +
            "\n" +
            "public class DamageTests\n" +
            "{\n" +
            "    [Test]\n" +
            "    public void Armour_reduces_damage_but_never_below_one()\n" +
            "    {\n" +
            "        Assert.AreEqual(6, Combat.Damage(atk: 10, armour: 4));\n" +
            "        Assert.AreEqual(1, Combat.Damage(atk: 10, armour: 99));\n" +
            "    }\n" +
            "\n" +
            "    [TestCase(0, 0)] [TestCase(-5, 0)] [TestCase(150, 100)]\n" +
            "    public void Health_stays_in_range(int input, int expected)\n" +
            "    {\n" +
            "        var h = new Health(max: 100);\n" +
            "        h.Set(input);\n" +
            "        Assert.AreEqual(expected, h.Current);\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 720, 300);

        LabUI.Label(card, "code2",
            "using UnityEngine.TestTools;\n" +
            "\n" +
            "public class RespawnTests\n" +
            "{\n" +
            "    [UnityTest]                     <color=#FFB454>// a coroutine - frames can pass</color>\n" +
            "    public IEnumerator Player_respawns_after_falling()\n" +
            "    {\n" +
            "        yield return SceneManager.LoadSceneAsync(\"TestLevel\");\n" +
            "        var player = Object.FindAnyObjectByType<Player>();\n" +
            "\n" +
            "        player.transform.position = new Vector3(0, -50, 0);\n" +
            "        yield return new WaitForSeconds(2f);\n" +
            "\n" +
            "        Assert.Greater(player.transform.position.y, -5f);\n" +
            "    }\n" +
            "}",
            15, LabTheme.InkMid).At(780, LabUI.CardTop, 720, 300);

        LabUI.Label(card, "n",
            "<b>[Test] on the left, [UnityTest] on the right.</b>\n\n" +
            "The left one makes no GameObject and finishes in microseconds. The right one loads a scene and waits " +
            "two real seconds - useful, and expensive enough that you want only a handful.",
            LabTheme.Body, LabTheme.InkMid).At(1540, LabUI.CardTop, W - 1596, 300);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "Setting it up takes two minutes, and the answer takes four sentences",
                              0, 452, W, 328);

        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, 500, 240);
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, 500, 3);
        LabUI.Label(box.transform, "k", "TWO MINUTES OF SETUP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 452, 18);
        LabUI.Label(box.transform, "b",
            "Window, General, Test Runner.\n\n" +
            "Press <b>Create EditMode Test Assembly Folder</b> - Unity writes an asmdef with NUnit referenced, and " +
            "that assembly does not go into the build.\n\n" +
            "<b>Then add a reference to your own game assembly</b>, which is the step everybody forgets and the " +
            "reason the first test will not compile.",
            LabTheme.Body, LabTheme.InkMid).At(24, 56, 452, 172);

        LabUI.Label(card, "q",
            "\"<b>I do not test everything, because a lot of a game is feel and feel cannot be asserted.</b>  I write " +
            "Edit Mode tests for the parts that are plain arithmetic - damage and economy formulas, inventory logic, " +
            "save and load, and that procedural generation is deterministic. Those make no GameObjects, so they run " +
            "in milliseconds.\n\n" +
            "I keep Play Mode tests for five or ten essential flows, like the player respawning after falling, " +
            "because they are slow.\n\n" +
            "<b>My actual reason is that tests let me change things without being afraid</b> - with twenty tests a " +
            "formula change takes five minutes instead of two days of manual play. And I start by writing a failing " +
            "test for the next bug I get, then fixing it.\"",
            19, LabTheme.Green).At(560, LabUI.CardTop, W - 616, 250);
    }
}
