using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - what to reach for instead, with the property block running on the
/// same three renderers so the sharing count can be checked afterwards.
/// </summary>
public class Q21RightWayPanel : LabPanel
{
    public override string TabName { get { return "What to use instead"; } }

    Q21Rig _rig;
    Text _sharing, _verdict;

    protected override void Build()
    {
        BuildChoice();
        BuildProof();
    }

    void BuildChoice()
    {
        var card = LabUI.Card(Root, "C", "What are you actually trying to do?", 0, 0, W, 320);

        float cw = (W - 56f - 24f) / 3f;
        Option(card, 28,                  LabTheme.Green, "Change a colour or a number",
               "MaterialPropertyBlock",
               "A per-renderer override the GPU applies at draw time. No material is created, so nothing leaks and " +
               "instancing still groups them - the values ride along per instance.");
        Option(card, 28 + cw + 12f,       LabTheme.Blue,  "Genuinely a different material",
               "Two assets, swap sharedMaterial",
               "A wet version and a dry version are two materials. Author both, keep them in the project, and point " +
               "the renderer at whichever you want.");
        Option(card, 28 + (cw + 12f) * 2, LabTheme.Amber, "Really do need one copy",
               ".material, and you own it",
               "Fine - but the object now owns an asset. Destroy it in OnDestroy, and accept that this renderer has " +
               "left the batch for good.");
    }

    void Option(Transform card, float x, Color c, string when, string what, string body)
    {
        float cw = (W - 56f - 24f) / 3f;
        var box = LabUI.Round(card, "O", c.A(0.10f), LabUI.CardRadius).At(x, LabUI.CardTop, cw, 214);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);

        LabUI.Label(box.transform, "w", when.ToUpperInvariant(), LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, cw - 44, 18);
        LabUI.Label(box.transform, "n", what, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 48, cw - 44, 30);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 88, cw - 44, 112);
    }

    void BuildProof()
    {
        var card = LabUI.Card(Root, "P", "The property block, on the same three renderers", 0, 344, W, 436);
        _sharing = LabUI.CardNote(card, "");

        LabUI.Label(card, "code",
            "<b>var mpb = new MaterialPropertyBlock();</b>\n" +
            "renderer.GetPropertyBlock(mpb);\n" +
            "mpb.SetColor(<b>\"_BaseColor\"</b>, colour);      <color=#97A6BE>// _Color on the built-in pipeline</color>\n" +
            "renderer.SetPropertyBlock(mpb);",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 800, 104);

        LabUI.Chip(card, "Tint via property block", 28,  188, 250, 40, LabTheme.Green, TintBlock).AsAction();
        LabUI.Chip(card, "Tint via .material",      294, 188, 220, 40, LabTheme.Red,   TintInstanced).AsAction();
        LabUI.Chip(card, "Put them back",           530, 188, 170, 40, LabTheme.InkDim, PutBack).AsAction();

        _verdict = LabUI.Label(card, "v", "Tint them both ways and watch the sharing count.",
                               LabTheme.Body, LabTheme.InkMid).At(28, 248, 800, 82);

        LabUI.Label(card, "why",
            "<b>Why this is the answer rather than a trick</b>\n\n" +
            "A property block does not change the material - it changes what this one draw call is told. The renderer " +
            "still points at the same asset, so the SRP Batcher and GPU instancing keep treating the objects as one " +
            "group, and there is nothing to destroy afterwards.\n\n" +
            "That is why health bars, damage flashes and team colours are property blocks in every codebase that has " +
            "profiled itself once.",
            LabTheme.Body, LabTheme.InkMid).At(860, LabUI.CardTop, W - 916, 300);

        LabUI.Hairline(card, 28, 348, 800);
        LabUI.Label(card, "task",
            "Try it yourself: write <b>renderer.material.color = Color.red;</b> anywhere, press Play, and look at the " +
            "material slot in the Inspector. The word <b>(Instance)</b> that appears is Unity telling you it allocated.",
            LabTheme.Small, LabTheme.InkDim).At(28, 366, 800, 52);
    }

    public override void OnShow()
    {
        if (_rig == null) { _rig = Q21Rig.Build("Q21 Rig B"); }
        Refresh();
    }

    void TintBlock()
    {
        if (_rig == null) return;
        _rig.TintBlock(new Color(0.29f, 0.92f, 0.5f));
        Refresh();
    }

    void TintInstanced()
    {
        if (_rig == null) return;
        _rig.TintInstanced(new Color(0.98f, 0.44f, 0.52f));
        Refresh();
    }

    void PutBack()
    {
        if (_rig == null) return;
        _rig.BackToAsset();
        Refresh();
    }

    void Refresh()
    {
        if (_rig == null) return;
        int sharing = _rig.SharingAsset();
        _sharing.text = sharing + " of 3 still on the asset";
        _verdict.text = sharing == Q21Rig.Count
            ? LabTheme.Tag(LabTheme.Green) + "<b>Still 3 of 3.</b></color>  All three renderers changed colour and " +
              "all three still point at the same material asset. Nothing was allocated, so there is nothing to " +
              "clean up and nothing left the batch."
            : LabTheme.Tag(LabTheme.Red) + "<b>Down to " + sharing + " of 3.</b></color>  That is what the other " +
              "button costs. Press <b>Put them back</b> to hand them to the asset again.";
    }
}
