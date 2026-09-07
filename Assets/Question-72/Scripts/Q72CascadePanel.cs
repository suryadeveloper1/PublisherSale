using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Section 2 - cascades, and what this project is actually set to.</summary>
public class Q72CascadePanel : LabPanel
{
    public override string TabName { get { return "Cascades, and their bill"; } }

    static readonly string[] Bands = { "0 - 10 m", "10 - 25 m", "25 - 60 m", "60 - 150 m" };
    static readonly string[] Notes =
    {
        "the whole 2048 map on ten metres - sharp",
        "the same map over more ground",
        "more ground again, softening",
        "the same 2048 over ninety metres - blurry",
    };

    protected override void Build()
    {
        BuildCascades();
        BuildLive();
    }

    void BuildCascades()
    {
        var card = LabUI.Card(Root, "C", "One shadow map, or four - split by distance", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "A shadow is a depth picture taken from the light's point of view. Every problem on the last tab comes " +
            "from that picture having to cover the whole level at a fixed size.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 1100, 66);

        float bw = (1100f - 36f) / 4f;
        Color[] cols = { LabTheme.Green, LabTheme.Cyan, LabTheme.Blue, LabTheme.Violet };
        for (int i = 0; i < 4; i++)
        {
            var box = LabUI.Round(card, "B" + i, LabTheme.Surface2, LabUI.CardRadius)
                .At(28 + i * (bw + 12f), LabUI.CardTop + 80f, bw, 150);
            LabUI.Box(box.transform, "acc", cols[i]).At(0, 0, bw, 3);
            LabUI.Label(box.transform, "k", "CASCADE " + i, LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.UpperLeft, FontStyle.Bold).At(20, 20, bw - 40, 18);
            LabUI.Label(box.transform, "d", Bands[i], 22, cols[i], TextAnchor.UpperLeft, FontStyle.Bold)
                .At(20, 46, bw - 40, 30);
            LabUI.Label(box.transform, "n", Notes[i], LabTheme.Small, LabTheme.InkMid).At(20, 84, bw - 40, 54);
        }

        LabUI.Label(card, "b",
            "<b>Near shadows sharp, far shadows blurry - and each cascade is its own render pass.</b>  So four " +
            "cascades is considerably more expensive than one, and on a phone the far bands are being spent on " +
            "detail nobody can see on a five-inch screen.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 244f, 1100, 90);

        var box2 = LabUI.Round(card, "M", LabTheme.Green.A(0.10f), LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 300);
        float mw = W - 1188;
        LabUI.Box(box2.transform, "acc", LabTheme.Green).At(0, 0, mw, 3);
        LabUI.Label(box2.transform, "k", "THE MOBILE SETTING, AS A RECIPE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, mw - 48, 18);
        LabUI.Label(box2.transform, "b",
            "<b>Cascade Count 1.</b>  Never more than two on a phone.\n\n" +
            "<b>Shadow Distance 30 to 40 metres.</b>  This is the largest single win available.\n\n" +
            "<b>Shadow Resolution 1024.</b>\n\n" +
            "<b>Soft Shadows off.</b>\n\n" +
            "That alone often saves two to four milliseconds of GPU, and on a small screen the difference is " +
            "close to invisible.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, mw - 48, 236);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "S", "And what this project is set to right now", 0, 452, W, 328);
        LabUI.CardNote(card, "read off the live URP asset");

        var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        float bw = 300f;
        if (asset == null)
        {
            LabUI.Label(card, "none", "No URP asset is active - this is the built-in pipeline, where these settings " +
                        "live in Quality Settings instead.",
                        LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 60);
        }
        else
        {
            Stat(card, 28 + (bw + 12f) * 0f, LabUI.CardTop, bw, "SHADOW DISTANCE",
                 asset.shadowDistance.ToString("0") + " m",
                 asset.shadowDistance > 60f ? LabTheme.Amber : LabTheme.Green);
            Stat(card, 28 + (bw + 12f) * 1f, LabUI.CardTop, bw, "CASCADES",
                 asset.shadowCascadeCount.ToString(),
                 asset.shadowCascadeCount > 2 ? LabTheme.Amber : LabTheme.Green);
            Stat(card, 28 + (bw + 12f) * 2f, LabUI.CardTop, bw, "SHADOWMAP RESOLUTION",
                 asset.mainLightShadowmapResolution.ToString(), LabTheme.Blue);
            Stat(card, 28 + (bw + 12f) * 3f, LabUI.CardTop, bw, "SOFT SHADOWS",
                 asset.supportsSoftShadows ? "on" : "off",
                 asset.supportsSoftShadows ? LabTheme.Amber : LabTheme.Green);
        }

        LabUI.Label(card, "n",
            "<b>These four are read, not written.</b>  Changing them from a running scene would edit a project asset " +
            "on disk and the change would survive pressing Stop - the same trap as writing to sharedMaterial. So " +
            "this panel shows you where they stand and leaves the editing to the Inspector.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 130f, 1100, 90);

        LabUI.Label(card, "f",
            "<b>Five minutes:</b>  select the URP Asset, open Shadows, and take Shadow Distance from 150 to 30 - " +
            "near shadows sharpen immediately. Then Cascade Count from 4 to 1 and compare the frame time. Then the " +
            "Bias slider on the light, one way and then the other. Both faults are two ends of the same control, " +
            "which is the whole answer to this question.",
            LabTheme.Body, LabTheme.InkDim).At(1160, LabUI.CardTop, W - 1188, 200);
    }

    void Stat(Transform card, float x, float y, float w, string kicker, string value, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 32, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }
}
