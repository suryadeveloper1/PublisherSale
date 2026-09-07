using UnityEngine;

/// <summary>Section 2 - the four ways to actually free native memory.</summary>
public class Q55FreePanel : LabPanel
{
    public override string TabName { get { return "How to free it"; } }

    protected override void Build()
    {
        BuildTable();
        BuildMyth();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "Four ways, and each one frees something different", 0, 0, W, 396);

        LabUI.Label(card, "h1", "WHAT YOU WANT",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "THE CALL",       LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, 480, 18);
        LabUI.Label(card, "h3", "WHAT ACTUALLY HAPPENS", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(888, LabUI.CardTop, W - 944, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Free one specific asset",
            "Resources.UnloadAsset(tex)",
            "That one asset's native memory goes, immediately. Precise, and cheap.");
        Row(card, 178, LabTheme.Amber, "Free whatever nothing is using",
            "Resources.UnloadUnusedAssets()",
            "Walks everything looking for unreferenced assets. Heavy and asynchronous - a loading screen only.");
        Row(card, 248, LabTheme.Cyan, "Free an Addressable",
            "Addressables.Release(handle)",
            "Decrements the reference count. The memory goes when it reaches zero, and not before.");
        Row(card, 318, LabTheme.Violet, "Free a scene",
            "SceneManager.UnloadSceneAsync(scene)",
            "The scene's GameObjects go. Its assets do not - they need one of the calls above.");
    }

    void Row(Transform card, float y, Color c, string want, string call, string what)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 48);
        LabUI.Label(card, "w", want, 18, LabTheme.Ink,    TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 340, 48);
        LabUI.Label(card, "c", call, 17, c,               TextAnchor.UpperLeft).At(388, y, 480, 48);
        LabUI.Label(card, "a", what, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(888, y, W - 944, 48);
    }

    void BuildMyth()
    {
        var card = LabUI.Card(Root, "M", "And the belief that causes most of the confusion", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "q", "\"I destroyed the object, so its texture is gone.\"",
                    26, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 900, 36);

        LabUI.Label(card, "b",
            "No. The GameObject is gone. Its material and its texture are <b>assets</b>, and they are still in " +
            "memory - referenced by nothing now, perhaps, but still loaded.\n\n" +
            "An asset leaves memory when two things are true at once: nothing references it any more, and something " +
            "asked for it to be unloaded. Destroying an object only ever satisfies the first.\n\n" +
            "This is why a game can climb steadily through a session with no leak in the C# sense at all - every " +
            "level's textures loaded, none of them unloaded.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 46f, 900, 190);

        var tool = LabUI.Round(card, "T", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(968, LabUI.CardTop, W - 996, 250);
        LabUI.Box(tool.transform, "acc", LabTheme.Cyan).At(0, 0, W - 996, 3);
        LabUI.Label(tool.transform, "k", "AND THE TOOL THAT TELLS THE TRUTH", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 1044, 18);
        LabUI.Label(tool.transform, "n", "The Memory Profiler package", 21, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 46, W - 1044, 28);
        LabUI.Label(tool.transform, "b",
            "The built-in Profiler's Memory module gives you broad totals. The Memory Profiler package takes a " +
            "snapshot and tells you what every texture, mesh and clip costs - and who is holding it.\n\n" +
            "<b>Take the snapshot on the device, not in the Editor.</b>  The Editor adds a few hundred megabytes of " +
            "its own, and it is not the machine that will run out.",
            LabTheme.Small, LabTheme.InkMid).At(24, 82, W - 1044, 150);

        LabUI.Label(card, "f",
            "On mobile, the crash is far more often native memory than the managed heap - and the two are diagnosed " +
            "with completely different tools.",
            LabTheme.Body, LabTheme.InkMid).At(28, 292, 900, 44);
    }
}
