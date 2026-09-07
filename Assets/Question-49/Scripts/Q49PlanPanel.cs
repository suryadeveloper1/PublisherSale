using UnityEngine;

/// <summary>Section 1 - the plan, in the order that matters.</summary>
public class Q49PlanPanel : LabPanel
{
    public override string TabName { get { return "The plan, in order"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "P", "Five steps, and the first one is not optional", 0, 0, W, 560);

        Step(card, LabUI.CardTop, LabTheme.Green, "1", "Measure on the device",
             "Development build, Profiler attached, on the actual phone.",
             "The PC numbers are worthless - a desktop GPU has no fill-rate problem and a desktop CPU has no " +
             "thermal ceiling. And before anything else, decide whether you are CPU bound or GPU bound, because " +
             "half the work below applies to only one of them.");

        Step(card, LabUI.CardTop + 90f, LabTheme.Amber, "2", "GPU side, if that is the bound",
             "Overdraw, shaders, lights, resolution.",
             "Cut transparency and large particles. Move from URP/Lit to Simple Lit or Unlit where the art allows. " +
             "One real-time light at most, everything else baked. And Render Scale 0.8 is a legitimate lever - it " +
             "buys about a third of the pixel work for a change most players never notice.");

        Step(card, LabUI.CardTop + 180f, LabTheme.Blue, "3", "CPU side, if that is the bound",
             "Draw calls, lookups, allocation, spawning.",
             "Atlas the textures and mark static geometry as static so batching works. Get GetComponent and Find " +
             "out of Update. Drive GC allocation to zero in a gameplay frame. Pool anything that spawns repeatedly.");

        Step(card, LabUI.CardTop + 270f, LabTheme.Violet, "4", "Memory, which is a separate ceiling",
             "Textures, audio, atlases.",
             "Max Size and ASTC on textures. Audio forced to mono and music streamed. On a mid-range phone, going " +
             "much past a gigabyte gets the app killed by the operating system - and that is a crash report, not a " +
             "performance complaint.");

        Step(card, LabUI.CardTop + 360f, LabTheme.Cyan, "5", "Settings, which are nearly free",
             "IL2CPP, ARM64, Vulkan, shadow distance, target frame rate.",
             "And set Application.targetFrameRate explicitly - a phone will happily settle at 30 on its own, and " +
             "then you spend a day optimising towards a number the platform already decided.");

        LabUI.Label(card, "f",
            "<b>The order is the answer.</b>  Anybody can list mobile optimisations. Doing them in this sequence - " +
            "measure, find the bound, work only that side, then memory, then settings - is what separates a plan " +
            "from a list.",
            LabTheme.Body, LabTheme.InkMid).At(28, 490, W - 56, 50);
    }

    void Step(Transform card, float y, Color c, string num, string name, string what, string body)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 68);
        LabUI.Label(card, "n", num, 26, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 34, 34);
        LabUI.Label(card, "h", name, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(84, y + 2, 460, 28);
        LabUI.Label(card, "w", what, LabTheme.Small, LabTheme.Ink).At(84, y + 34, 460, 40);
        LabUI.Label(card, "b", body, 16, LabTheme.InkMid).At(576, y, W - 632, 76);
    }
}
