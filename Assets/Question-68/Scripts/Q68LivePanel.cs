using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Section 1 - what this project is actually set to, read from the live URP
/// asset and the live Volume stack, plus the render scale arithmetic with a
/// real buffer measured at each size.
/// </summary>
public class Q68LivePanel : LabPanel
{
    public override string TabName { get { return "What this project is set to"; } }

    float _scale = 1f;
    int _rtW, _rtH;
    RenderTexture _probe;

    Text _scaleLabel, _pixels, _percent, _mem, _res;

    protected override void Build()
    {
        BuildSettings();
        BuildScale();
        Refresh();
    }

    // ---- The live settings -------------------------------------------------
    void BuildSettings()
    {
        var card = LabUI.Card(Root, "S", "Read out of this project, right now", 0, 0, W, 428);
        LabUI.CardNote(card, "the live URP asset and the live Volume stack");

        var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        float cw = 560f;
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, 84, cw, 300);
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "k", "URP ASSET IN USE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 18);

        if (asset == null)
        {
            LabUI.Label(box.transform, "n", "No URP asset is active - this is the built-in pipeline.",
                        LabTheme.Body, LabTheme.InkMid).At(24, 56, cw - 48, 60);
        }
        else
        {
            LabUI.Label(box.transform, "n", asset.name, 26, LabTheme.Blue, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(24, 50, cw - 48, 34);

            Fact(box.transform, 100, cw, "Render Scale",   asset.renderScale.ToString("0.00"),
                 asset.renderScale < 0.999f ? LabTheme.Green : LabTheme.InkMid);
            Fact(box.transform, 140, cw, "MSAA",           asset.msaaSampleCount + "x",
                 asset.msaaSampleCount > 1 ? LabTheme.Amber : LabTheme.InkMid);
            Fact(box.transform, 180, cw, "HDR",            asset.supportsHDR ? "on" : "off",
                 asset.supportsHDR ? LabTheme.Amber : LabTheme.InkMid);
            Fact(box.transform, 220, cw, "Shadow distance", asset.shadowDistance.ToString("0") + " m",
                 LabTheme.InkMid);
            Fact(box.transform, 260, cw, "Depth texture",  asset.supportsCameraDepthTexture ? "on" : "off",
                 asset.supportsCameraDepthTexture ? LabTheme.Amber : LabTheme.InkMid);
        }

        // ---- the volume stack ----
        var stack = VolumeManager.instance.stack;
        float x = 28f + cw + 24f;
        float bw = W - 28f - x;
        var vb = LabUI.Round(card, "V", LabTheme.Surface2, LabUI.CardRadius).At(x, 84, bw, 300);
        LabUI.Box(vb.transform, "acc", LabTheme.Violet).At(0, 0, bw, 3);
        LabUI.Label(vb.transform, "k", "POST-PROCESSING ACTIVE IN THE VOLUME STACK", LabTheme.Caption,
                    LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);

        float ew = (bw - 48f - 24f) / 3f;
        Effect(vb.transform, 24f,                56f, ew, "Tonemapping",    Active<Tonemapping>(stack),    LabTheme.Green,  "nearly free");
        Effect(vb.transform, 24f + ew + 12f,     56f, ew, "Color Adjust",   Active<ColorAdjustments>(stack), LabTheme.Green, "nearly free");
        Effect(vb.transform, 24f + (ew + 12f) * 2f, 56f, ew, "Vignette",    Active<Vignette>(stack),       LabTheme.Green,  "nearly free");
        Effect(vb.transform, 24f,                144f, ew, "Bloom",         Active<Bloom>(stack),          LabTheme.Amber,  "dear");
        Effect(vb.transform, 24f + ew + 12f,     144f, ew, "Depth of Field", Active<DepthOfField>(stack),  LabTheme.Red,    "very dear");
        Effect(vb.transform, 24f + (ew + 12f) * 2f, 144f, ew, "Motion Blur", Active<MotionBlur>(stack),    LabTheme.Red,    "very dear");

        LabUI.Label(vb.transform, "n",
            "Green boxes are the ones worth keeping on a phone. If a red one is lit here and the frame rate is a " +
            "problem, that is where to start.",
            LabTheme.Small, LabTheme.InkDim).At(24, 236, bw - 48, 52);
    }

    static bool Active<T>(VolumeStack stack) where T : VolumeComponent, IPostProcessComponent
    {
        if (stack == null) return false;
        var c = stack.GetComponent<T>();
        return c != null && c.active && c.IsActive();
    }

    void Fact(Transform parent, float y, float cw, string name, string value, Color c)
    {
        LabUI.Label(parent, "n", name, 17, LabTheme.InkDim, TextAnchor.UpperLeft).At(24, y, 280, 26);
        LabUI.Label(parent, "v", value, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(320, y, cw - 344, 26);
    }

    void Effect(Transform parent, float x, float y, float w, string name, bool on, Color c, string cost)
    {
        var box = LabUI.Round(parent, "E", on ? c.A(0.16f) : LabTheme.Bg, LabUI.ChipRadius).At(x, y, w, 78);
        LabUI.Label(box.transform, "n", name, 17, on ? c : LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(16, 14, w - 32, 24);
        LabUI.Label(box.transform, "s", (on ? "on  -  " : "off  -  ") + cost, LabTheme.Caption,
                    LabTheme.InkDim, TextAnchor.UpperLeft).At(16, 44, w - 32, 20);
    }

    // ---- Render scale ------------------------------------------------------
    void BuildScale()
    {
        var card = LabUI.Card(Root, "R", "And the one knob that beats the whole list", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        _scaleLabel = LabUI.Label(card, "sl", "", LabTheme.Caption, LabTheme.InkDim,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 560, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 24f, 560, 22, 0.5f, 1f, _scale, LabTheme.Green,
                     v => { _scale = v; Refresh(); });

        _res = LabUI.Label(card, "res", "", LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 58f, 560, 24);

        float bw = 226f;
        _pixels  = Stat(card, 28 + (bw + 12f) * 0f, LabUI.CardTop + 92f, bw, "PIXELS PER FRAME", LabTheme.Blue);
        _percent = Stat(card, 28 + (bw + 12f) * 1f, LabUI.CardTop + 92f, bw, "OF FULL RES",      LabTheme.Green);
        _mem     = Stat(card, 28 + (bw + 12f) * 2f, LabUI.CardTop + 92f, bw, "COLOUR BUFFER",    LabTheme.Amber);

        LabUI.Label(card, "b",
            "<b>Render Scale 0.8 is about 36 per cent less work for the GPU</b>, because pixels go with the square: " +
            "0.8 x 0.8 is 0.64. On a phone screen the difference is genuinely hard to see, and if you are GPU-bound " +
            "this one slider gives you more than the entire post-processing list put together.\n\n" +
            "The UI is not affected, because it is composited at full resolution afterwards - which is why text " +
            "stays sharp while the world softens.",
            LabTheme.Body, LabTheme.InkMid).At(760, LabUI.CardTop, W - 816, 130);

        LabUI.Label(card, "n",
            "The pixel counts are this screen's, the percentage is arithmetic, and the buffer size is measured on a " +
            "real RenderTexture created at that resolution. Actual frame time depends on the GPU and on what the " +
            "scene is doing.",
            LabTheme.Small, LabTheme.InkDim).At(760, LabUI.CardTop + 142f, W - 816, 68);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    void Refresh()
    {
        int fw = Mathf.Max(1, Screen.width), fh = Mathf.Max(1, Screen.height);
        int sw = Mathf.Max(1, Mathf.RoundToInt(fw * _scale));
        int sh = Mathf.Max(1, Mathf.RoundToInt(fh * _scale));

        _scaleLabel.text = "RENDER SCALE  " + _scale.ToString("0.00");
        _res.text = fw + " x " + fh + "  ->  " + sw + " x " + sh;

        long px = (long)sw * sh;
        _pixels.text  = (px / 1000L) + "K";
        _percent.text = Mathf.RoundToInt(_scale * _scale * 100f) + "%";
        _percent.color = _scale < 0.999f ? LabTheme.Green : LabTheme.InkDim;

        if (_probe == null || _rtW != sw || _rtH != sh)
        {
            if (_probe != null) { _probe.Release(); Object.Destroy(_probe); }
            _probe = new RenderTexture(sw, sh, 24, RenderTextureFormat.Default);
            _probe.name = "Q68 Scale Probe";
            _probe.Create();
            _rtW = sw; _rtH = sh;
        }
        _mem.text = (UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(_probe) / 1024L) + " KB";
    }

    public void Teardown()
    {
        if (_probe == null) return;
        _probe.Release();
        Object.Destroy(_probe);
        _probe = null;
    }
}
