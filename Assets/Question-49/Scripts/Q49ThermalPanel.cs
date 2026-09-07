using UnityEngine;

/// <summary>Section 3 - the mobile-only concerns, and the settings that are nearly free.</summary>
public class Q49ThermalPanel : LabPanel
{
    public override string TabName { get { return "Heat, and the settings"; } }

    protected override void Build()
    {
        BuildThermal();
        BuildSettings();
    }

    void BuildThermal()
    {
        var card = LabUI.Card(Root, "T", "The one mobile fact that separates a good answer", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A phone gives you 60 FPS for about two minutes. Then it gets warm, drops its own clocks, and " +
            "settles somewhere lower.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 800, 74);

        LabUI.Label(card, "b",
            "That is not a fault and it is not something you can optimise away. It is how the hardware protects " +
            "itself, and every phone does it.\n\n" +
            "Two consequences follow, and both are things to say out loud.\n\n" +
            "<b>Test for ten minutes, not thirty seconds.</b>  A short test measures the phone at its best and " +
            "tells you almost nothing about what a player will see.\n\n" +
            "<b>Do not fill the budget.</b>  Aiming at 16.6 ms means dropping below 60 the moment the clocks fall. " +
            "Aim at 13 or 14 and keep the rest as thermal headroom - which is a design decision, not a shortfall.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 800, 200);

        // a small before/after picture
        float x = 880f, w = W - 908f;
        var box = LabUI.Round(card, "P", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 214);
        LabUI.Label(box.transform, "k", "TEN MINUTES OF SUSTAINED PLAY", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, w - 48, 18);

        float[] fps = { 60f, 60f, 60f, 58f, 52f, 46f, 43f, 41f, 40f, 40f };
        float bw = (w - 48f - 9f * 4f) / 10f;
        for (int i = 0; i < fps.Length; i++)
        {
            float h = Mathf.Clamp(fps[i] / 60f * 120f, 6f, 120f);
            Color c = fps[i] >= 58f ? LabTheme.Green : fps[i] >= 45f ? LabTheme.Amber : LabTheme.Red;
            LabUI.Box(box.transform, "b", c.A(0.85f)).At(24 + i * (bw + 4f), 52 + (120f - h), bw, h);
        }
        LabUI.Label(box.transform, "x", "minute 1                                                    minute 10",
                    LabTheme.Caption, LabTheme.InkDim).At(24, 180, w - 48, 20);
    }

    void BuildSettings()
    {
        var card = LabUI.Card(Root, "S", "And five settings that cost nothing to get right", 0, 360, W, 420);

        LabUI.Label(card, "h1", "SETTING",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "SET IT TO", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, 300, 18);
        LabUI.Label(card, "h3", "WHY",      LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(708, LabUI.CardTop, W - 764, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Scripting backend", "IL2CPP",
            "Required for 64-bit Android anyway, and usually 20 to 40 percent faster at runtime.");
        Row(card, 176, LabTheme.Blue, "Target architecture", "ARM64",
            "Required by the stores, and the only one worth shipping. ARMv7 is a legacy tick-box now.");
        Row(card, 244, LabTheme.Cyan, "Graphics API", "Vulkan, with GLES3 as fallback",
            "Vulkan has lower driver overhead. Keep GLES3 in the list for older devices that do not do Vulkan well.");
        Row(card, 312, LabTheme.Amber, "Shadow distance", "As short as the game allows",
            "Shadow cost scales with the distance covered. Cutting it is one of the cheapest GPU wins available.");
        Row(card, 380, LabTheme.Violet, "Application.targetFrameRate", "Set it explicitly",
            "A phone will settle at 30 on its own. Set it, or you may spend a day chasing a number the platform chose.");
    }

    void Row(Transform card, float y, Color c, string name, string set, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 46);
        LabUI.Label(card, "n", name, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 46);
        LabUI.Label(card, "s", set,  17, c,            TextAnchor.UpperLeft, FontStyle.Bold).At(388, y, 310, 46);
        LabUI.Label(card, "w", why,  16, LabTheme.InkMid).At(708, y, W - 764, 46);
    }
}
