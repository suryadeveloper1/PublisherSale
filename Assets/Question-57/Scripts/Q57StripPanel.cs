using UnityEngine;

/// <summary>Section 3 - the stripping case in code, and the habit that prevents all of it.</summary>
public class Q57StripPanel : LabPanel
{
    public override string TabName { get { return "Stripping, and a habit"; } }

    protected override void Build()
    {
        BuildStrip();
        BuildHabit();
    }

    void BuildStrip()
    {
        var card = LabUI.Card(Root, "S", "The class that vanishes, and the two ways to keep it", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Red.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 190);
        LabUI.Box(a.transform, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "THIS CLASS DISAPPEARS FROM THE BUILD", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "// created by name, so nothing appears to use it\n" +
            "Type t = Type.GetType(\"Game.Enemies.FireDragon\");\n" +
            "var enemy = Activator.CreateInstance(t);\n" +
            "// in the build, t is null",
            16, LabTheme.InkMid).At(24, 48, cw - 48, 130);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 190);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "TWO WAYS TO KEEP IT", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "[UnityEngine.Scripting.Preserve]\n" +
            "public class FireDragon : Enemy { }\n" +
            "\n" +
            "// or Assets/link.xml, for a whole assembly\n" +
            "<linker><assembly fullname=\"Game.Runtime\"\n" +
            "                  preserve=\"all\" /></linker>",
            16, LabTheme.InkMid).At(24, 48, cw - 48, 130);

        LabUI.Label(card, "b",
            "<b>The bag you packed for school.</b>  You put in everything you could see. The thing in the cupboard, " +
            "that you were going to fetch later, stayed behind - because nothing in the room pointed at it.\n\n" +
            "Code stripping is exactly that, and reflection and JSON deserialisation are the cupboard. Neither one " +
            "leaves any trace the compiler can follow, so from the stripper's point of view that class is unused.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 210f, W - 56, 160);
    }

    void BuildHabit()
    {
        var card = LabUI.Card(Root, "H", "And two habits that stop most of this happening at all", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 172);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Build every week", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Not because the build is needed, but because three months of not building produces forty errors at " +
            "once - and forty errors at once is a day, while one error a week is ten minutes.\n\n" +
            "It is the cheapest process rule on this whole deck.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 112);

        var b = LabUI.Round(card, "B", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 172);
        LabUI.Box(b.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Keep #if UNITY_EDITOR to two places", 21, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Editor menus and tooling, and debug drawing. Nothing else.\n\n" +
            "If one of those blocks is appearing in the middle of gameplay code, the design has gone wrong " +
            "somewhere - and it will only show up in a build, which is the worst place to find out.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, cw - 48, 112);

        LabUI.Label(card, "f",
            "<b>And one more that is worth mentioning out loud:</b> the editor runs on a PC and the build runs on a " +
            "phone. A loop that takes 2 ms here can take 20 ms there - so \"it does not work\" sometimes means " +
            "\"it is now too slow to work\", and that is a different hunt entirely.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, W - 56, 44);
    }
}
