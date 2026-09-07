using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what this project actually does about light, read off its own
/// scene files and its own runtime settings.
/// </summary>
public class Q71StatePanel : LabPanel
{
    public override string TabName { get { return "What this project does"; } }

    protected override void Build()
    {
        BuildScan();
        BuildRecipe();
    }

    void BuildScan()
    {
        var card = LabUI.Card(Root, "S", "Every light in this project, as the scene files have it", 0, 0, W, 428);
        LabUI.CardNote(card, "read off disk, not described");

        var r = Q71Scan.Run();

        float bw = 262f;
        Stat(card, 28 + (bw + 12f) * 0f, 76, bw, "SCENES READ",
             r.ScenesRead + (r.Capped ? "+" : ""), LabTheme.Blue);
        Stat(card, 28 + (bw + 12f) * 1f, 76, bw, "LIGHTS FOUND", r.Lights.Count.ToString(), LabTheme.Ink);
        Stat(card, 28 + (bw + 12f) * 2f, 76, bw, "SCENES WITH BAKED GI", r.Baked.ToString(),
             r.Baked > 0 ? LabTheme.Green : LabTheme.Red);
        Stat(card, 28 + (bw + 12f) * 3f, 76, bw, "LIGHTMAPS LOADED NOW",
             LightmapSettings.lightmaps.Length.ToString(),
             LightmapSettings.lightmaps.Length > 0 ? LabTheme.Green : LabTheme.InkDim);
        Stat(card, 28 + (bw + 12f) * 4f, 76, bw, "LIGHT PROBES NOW",
             LightmapSettings.lightProbes == null ? "0" : LightmapSettings.lightProbes.count.ToString(),
             LightmapSettings.lightProbes == null ? LabTheme.InkDim : LabTheme.Green);

        // ---- the rows ----
        LabUI.Label(card, "h1", "SCENE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 206, 420, 18);
        LabUI.Label(card, "h2", "LIGHT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(468, 206, 220, 18);
        LabUI.Label(card, "h3", "MODE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(708, 206, 220, 18);
        LabUI.Label(card, "h4", "SHADOWS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(948, 206, 220, 18);
        LabUI.Hairline(card, 28, 230, 1140);

        int shown = Mathf.Min(4, r.Lights.Count);
        for (int i = 0; i < shown; i++)
        {
            var l = r.Lights[i];
            float y = 244 + i * 34f;
            LabUI.Label(card, "s", l.Scene, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(28, y, 420, 26);
            LabUI.Label(card, "t", l.Type, 16, LabTheme.Ink, TextAnchor.UpperLeft).At(468, y, 220, 26);
            LabUI.Label(card, "m", l.Bake, 16, l.Tint, TextAnchor.UpperLeft, FontStyle.Bold).At(708, y, 220, 26);
            LabUI.Label(card, "h", l.Shadows, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(948, y, 220, 26);
        }

        if (r.Lights.Count == 0)
            LabUI.Label(card, "none",
                r.Note.Length > 0 ? r.Note : "No lights found in this project's scenes.",
                LabTheme.Body, LabTheme.InkDim).At(28, 244, 1140, 40);
        else if (r.Lights.Count > shown)
            LabUI.Label(card, "more", "and " + (r.Lights.Count - shown) + " more",
                        LabTheme.Small, LabTheme.InkDim).At(28, 244 + shown * 34f, 1140, 24);

        LabUI.Label(card, "lab",
            "The " + r.LabScenes + " Question-* scenes are skipped: they are UI only and carry no lights at all.",
            LabTheme.Small, LabTheme.InkDim).At(28, 388, 1140, 30);

        // ---- the runtime side ----
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(1200, 206, W - 1228, 208);
        float rw = W - 1228;
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, rw, 3);
        LabUI.Label(box.transform, "k", "AND WHAT IS SET RIGHT NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, rw - 48, 18);

        Fact(box.transform, 52,  rw, "Ambient mode",     RenderSettings.ambientMode.ToString());
        Fact(box.transform, 86,  rw, "Shadow quality",   QualitySettings.shadows.ToString());
        Fact(box.transform, 120, rw, "Shadow distance",  QualitySettings.shadowDistance.ToString("0") + " m");
        Fact(box.transform, 154, rw, "Cascades",         QualitySettings.shadowCascades.ToString());
    }

    void Fact(Transform parent, float y, float rw, string name, string value)
    {
        LabUI.Label(parent, "n", name, 16, LabTheme.InkDim, TextAnchor.UpperLeft).At(24, y, 200, 24);
        LabUI.Label(parent, "v", value, 17, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(230, y, rw - 254, 24);
    }

    void Stat(Transform card, float x, float y, float w, string kicker, string value, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 32, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    // ---- The recipe --------------------------------------------------------
    void BuildRecipe()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "M", "The standard mobile recipe", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>One Mixed directional light for the sun.</b>  The whole environment baked. <b>Light Probes</b> for " +
            "everything that moves, and three to five <b>Reflection Probes</b>.\n\n" +
            "Realtime lights only where the light is part of the gameplay - a torch, an explosion, a door opening.\n\n" +
            "<b>A single realtime point light on mobile can cost as much as fifty extra draw calls.</b>  That is the " +
            "number worth carrying around, because it makes the whole plan obvious rather than dogmatic.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);

        var b = LabUI.Card(Root, "X", "Four mistakes, and every new project has at least two", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "<b>Everything left Realtime.</b>  It looks lovely in the editor and the phone gets hot.\n\n" +
            "<b>Static not ticked.</b>  The bake runs, and that object gets no lightmap - it is the Contribute GI " +
            "flag in the Static dropdown.\n\n" +
            "<b>No light probes.</b>  Characters look stuck on and flat in an otherwise baked scene.\n\n" +
            "<b>Auto Generate left on.</b>  Every small change starts a bake, and the editor is slow all day.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 232);
    }
}
