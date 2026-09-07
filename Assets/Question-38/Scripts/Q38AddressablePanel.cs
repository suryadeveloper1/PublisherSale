using UnityEngine;

/// <summary>Section 3 - Addressables, and the one line people forget.</summary>
public class Q38AddressablePanel : LabPanel
{
    public override string TabName { get { return "Addressables, and Release"; } }

    protected override void Build()
    {
        BuildCode();
        BuildWhy();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Load, use, release", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "AsyncOperationHandle<GameObject> handle;\n" +
            "\n" +
            "async void SpawnBoss()\n" +
            "{\n" +
            "    handle = Addressables.LoadAssetAsync<GameObject>(\"Boss_Level3\");\n" +
            "    GameObject prefab = await handle.Task;\n" +
            "    Instantiate(prefab);\n" +
            "}\n" +
            "\n" +
            "<color=#FB7185>// The line people forget. Without it the asset stays in memory</color>\n" +
            "<color=#FB7185>// for the rest of the session, and nothing warns you.</color>\n" +
            "void OnDestroy() => Addressables.Release(handle);",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 860, 250);

        LabUI.Label(card, "note",
            "The address is a string, the same as Resources. The difference is that Unity knows the whole set of " +
            "addresses at build time, so it builds only what is addressed - and it knows the dependency graph, so " +
            "loading the boss also loads its material, its textures and its audio, and releasing it releases those " +
            "too if nothing else is holding them.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 262f, 860, 90);

        LabUI.Label(card, "b",
            "<b>Reference counting, which is the part to understand</b>\n\n" +
            "Every Load increments a count and every Release decrements it. The asset is unloaded when the count " +
            "reaches zero.\n\n" +
            "So a missing Release is not a crash - it is an asset that never leaves memory. The symptom is a game " +
            "that gets heavier the longer it is played and eventually gets killed by the operating system, which is " +
            "a very long way from the line that caused it.\n\n" +
            "It is also the single most common Addressables mistake, so it is worth naming before you are asked.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 340);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "W", "What it buys, and what it costs", 0, 452, W, 328);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 200);
        LabUI.Box(a.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "What you get", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Bullets(a.transform, cw, LabTheme.Green, new[] {
            "Only what is addressed gets built - no accidental payload",
            "Dependencies resolved for you, rather than by hand",
            "Async loading, so no stall on the main thread",
            "The same code whether content is local or downloaded later" });

        var b = LabUI.Round(card, "B", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 200);
        LabUI.Box(b.transform, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "What it costs", 21, LabTheme.Amber,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        Bullets(b.transform, cw, LabTheme.Amber, new[] {
            "Loading is now asynchronous, so the code has to cope with waiting",
            "Lifetime is yours: every Load owes a Release",
            "A build step and a catalog to keep in sync",
            "Genuinely overkill for a small game with one scene" });

        LabUI.Label(card, "f",
            "So the honest version of the answer is: direct references for the small things, Addressables for " +
            "anything large or optional or downloadable - and Resources for nothing.",
            LabTheme.Body, LabTheme.InkMid).At(28, 282, W - 56, 44);
    }

    void Bullets(Transform parent, float cw, Color c, string[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 60f + i * 34f;
            LabUI.Box(parent, "d", c).At(24, y + 6, 3, 16);
            LabUI.Label(parent, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 30);
        }
    }
}
