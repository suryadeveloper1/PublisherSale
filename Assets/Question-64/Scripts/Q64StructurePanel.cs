using UnityEngine;

/// <summary>Section 3 - what is actually inside a URP shader file.</summary>
public class Q64StructurePanel : LabPanel
{
    public override string TabName { get { return "Inside a URP shader"; } }

    protected override void Build()
    {
        BuildStructure();
        BuildCode();
    }

    void BuildStructure()
    {
        var card = LabUI.Card(Root, "S", "Properties, one SubShader, and several passes", 0, 0, W, 396);

        var props = LabUI.Round(card, "P", LabTheme.Blue.A(0.12f), LabUI.CardRadius).At(28, LabUI.CardTop, 420, 76);
        LabUI.Box(props.transform, "acc", LabTheme.Blue).At(0, 0, 420, 3);
        LabUI.Label(props.transform, "n", "Properties", 20, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 18, 372, 26);
        LabUI.Label(props.transform, "s", "what shows up in the material Inspector", LabTheme.Caption, LabTheme.InkMid).At(24, 46, 372, 22);

        var sub = LabUI.Round(card, "SS", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 88f, 420, 200);
        LabUI.Box(sub.transform, "acc", LabTheme.Cyan).At(0, 0, 420, 3);
        LabUI.Label(sub.transform, "n", "SubShader", 20, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 18, 372, 26);
        LabUI.Label(sub.transform, "s", "one quality level", LabTheme.Caption, LabTheme.InkDim).At(24, 46, 372, 20);

        Pass(sub.transform, 74,  LabTheme.Green,  "Pass: UniversalForward", "the colour you see");
        Pass(sub.transform, 118, LabTheme.Amber,  "Pass: ShadowCaster", "remove it and it casts no shadow");
        Pass(sub.transform, 162, LabTheme.Violet, "Pass: DepthOnly", "remove it and soft particles and SSAO break");

        LabUI.Label(card, "b",
            "<b>Every pass is a SetPass call.</b>  So a shader with three passes is three times through the state " +
            "machine for one object - which is why removing a pass you genuinely do not need is a real optimisation, " +
            "and why removing one you do need produces a bug that looks nothing like a shader problem.\n\n" +
            "<b>And the Fallback line matters.</b>  If no SubShader can run on this GPU, Unity uses the fallback " +
            "shader - which is why an object is sometimes plain grey rather than magenta. Grey means \"something " +
            "ran, but not yours\".",
            LabTheme.Body, LabTheme.InkMid).At(496, LabUI.CardTop, W - 552, 200);

        LabUI.Label(card, "f",
            "Six minutes: select any shader, press <b>Compile and show code</b>, and read the variant count next to " +
            "it. On some URP shaders it runs into the hundreds of thousands - which is what the first tab is about.",
            LabTheme.Body, LabTheme.InkMid).At(496, LabUI.CardTop + 214f, W - 552, 76);
    }

    void Pass(Transform parent, float y, Color c, string name, string note)
    {
        var box = LabUI.Round(parent, "P", c.A(0.14f), LabUI.ChipRadius).At(24, y, 372, 38);
        LabUI.Label(box.transform, "n", name, 15, c, TextAnchor.MiddleLeft, FontStyle.Bold).At(16, 0, 220, 38);
        LabUI.Label(box.transform, "s", note, LabTheme.Caption, LabTheme.InkDim, TextAnchor.MiddleRight).At(16, 0, 340, 38);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And a dissolve, which is about six lines", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "half4 frag(Varyings i) : SV_Target\n" +
            "{\n" +
            "    half noise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, i.uv).r;\n" +
            "    clip(noise - _Cutoff);          <color=#4ADE80>// below the cutoff? do not write this pixel at all</color>\n" +
            "\n" +
            "    half4 col  = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);\n" +
            "    half edge  = smoothstep(_Cutoff, _Cutoff + 0.06h, noise);\n" +
            "    return lerp(_EdgeColor, col, edge);   <color=#4ADE80>// a burning rim at the boundary</color>\n" +
            "}",
            17, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "b",
            "<b>Two ideas, and that is the whole effect.</b>\n\n" +
            "<b>clip()</b> discards a pixel entirely when the noise texture is below the threshold. Animate the " +
            "threshold and the object dissolves.\n\n" +
            "<b>smoothstep</b> gives a narrow band just above the threshold, and lerping towards a bright colour " +
            "across that band is the glowing edge.\n\n" +
            "Worth knowing that <b>clip</b> is the same instruction that makes cutout expensive on mobile - which " +
            "is the next question. A dissolve is a cutout that moves.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 250);
    }
}
