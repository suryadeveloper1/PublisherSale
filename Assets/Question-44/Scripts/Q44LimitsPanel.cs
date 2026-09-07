using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - what JsonUtility silently drops, shown by actually running it,
/// plus the version field that makes updates survivable.
/// </summary>
public class Q44LimitsPanel : LabPanel
{
    public override string TabName { get { return "What JsonUtility drops"; } }

    Text _json, _verdict;

    protected override void Build()
    {
        BuildLimits();
        BuildVersion();
    }

    void BuildLimits()
    {
        var card = LabUI.Card(Root, "L", "Run it and see what comes out", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[Serializable]\n" +
            "public class Awkward\n" +
            "{\n" +
            "    public int thisSurvives = 7;\n" +
            "\n" +
            "    public int ThisDoesNot { get { return 42; } }        <color=#FB7185>// a property</color>\n" +
            "    public Dictionary<string,int> AlsoDropped = new();   <color=#FB7185>// a Dictionary</color>\n" +
            "    int _private = 99;                                   <color=#FB7185>// no attribute</color>\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 190);

        LabUI.Chip(card, "JsonUtility.ToJson(new Awkward())", 28, LabUI.CardTop + 200f, 380, 46, LabTheme.Blue, Run).AsAction();

        LabUI.Label(card, "ok", "WHAT COMES OUT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 258f, 820, 18);
        var box = LabUI.Round(card, "J", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 280f, 820, 96);
        _json = LabUI.Label(box.transform, "j", "(press the button)", 18, LabTheme.Ink).At(20, 16, 780, 70);

        _verdict = LabUI.Label(card, "v",
            "JsonUtility runs on Unity's own serializer, so it obeys exactly the same rules as the Inspector - the " +
            "ones from question twelve.",
            LabTheme.Body, LabTheme.InkMid).At(908, LabUI.CardTop, W - 964, 380);
    }

    void Run()
    {
        var a = new Q44Awkward();
        a.AlsoDropped["gold"] = 100;
        a.AlsoDropped["gems"] = 12;

        _json.text = JsonUtility.ToJson(a, true);

        _verdict.text =
            LabTheme.Tag(LabTheme.Red) + "<b>One field out of four.</b></color>\n\n" +
            "No error, no warning. The Dictionary with two entries in it, the property and the private field are " +
            "simply not in the output - and when you read it back they come out as their defaults.\n\n" +
            "<b>The three limits, named</b>\n\n" +
            "<b>No Dictionary.</b>  The usual workaround is two parallel lists, keys and values, rebuilt into a " +
            "dictionary after loading.\n\n" +
            "<b>No properties.</b>  Only fields. A property with a backing field works if you serialize the field.\n\n" +
            "<b>No top-level array.</b>  JsonUtility.ToJson(myArray) does not work - wrap it in a class with one " +
            "list field.\n\n" +
            "<b>And no polymorphism.</b>  A List<Item> holding a Sword and a Potion comes back as two plain Items.\n\n" +
            "When you need any of those, the answer is <b>Newtonsoft Json</b> - available as a first-party package, " +
            "com.unity.nuget.newtonsoft-json. Naming it is worth doing, because it shows you have hit the wall " +
            "rather than read the docs.";
    }

    void BuildVersion()
    {
        var card = LabUI.Card(Root, "V", "And the field that costs nothing now and saves you later", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "[Serializable]\n" +
            "public class SaveData\n" +
            "{\n" +
            "    public int version = 1;      <color=#4ADE80>// put this in on day one</color>\n" +
            "    public int level, coins;\n" +
            "}\n" +
            "\n" +
            "<color=#97A6BE>// and on load, before you use any of it:</color>\n" +
            "if (d.version < 2) { d.coins *= 10; d.version = 2; }   <color=#97A6BE>// currency rescale</color>\n" +
            "if (d.version < 3) { d.unlockedItems ??= new List<string>(); d.version = 3; }",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "b",
            "<b>Why this is not optional</b>\n\n" +
            "The first update that changes the shape of the save will meet a file written by the old build. Without " +
            "a version number you cannot tell an old save from a new one, so you are left with two options: guess, " +
            "or wipe everybody's progress.\n\n" +
            "With one, migration is a short if-chain that runs on load and brings any old save forward.\n\n" +
            "It costs four characters today. Adding it after launch is not possible, because the saves that need it " +
            "are already out there.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 210);
    }
}
