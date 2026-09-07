using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - a blend tree computed live, and what a second layer with an
/// avatar mask is actually for.
/// </summary>
public class Q27BlendPanel : LabPanel
{
    public override string TabName { get { return "Blend trees and layers"; } }

    static readonly string[] ClipName = { "Idle", "Walk", "Run" };
    static readonly float[]  ClipAt   = { 0f, 3f, 6f };

    float _speed = 1.6f;
    float _layerWeight = 1f;

    readonly Image[] _fill   = new Image[3];
    readonly Text[]  _weight = new Text[3];
    Text _speedLabel, _blendNote, _weightLabel, _layerNote;
    Image _upperFill;

    protected override void Build()
    {
        BuildBlend();
        BuildLayers();
        Refresh();
    }

    // ---- Blend tree ---------------------------------------------------------
    void BuildBlend()
    {
        var card = LabUI.Card(Root, "B", "One float, three clips, and Unity works out the mixture", 0, 0, W, 384);
        LabUI.CardNote(card, "blend tree, computed live");

        _speedLabel = LabUI.Label(card, "sk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop, 700, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 26f, 700, 24, 0f, 6f, _speed, LabTheme.Blue,
                     v => { _speed = v; Refresh(); });

        for (int i = 0; i < 3; i++)
        {
            float y = LabUI.CardTop + 76f + i * 62f;
            LabUI.Label(card, "n", ClipName[i], 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(28, y, 120, 24);
            LabUI.Label(card, "at", "at " + ClipAt[i], LabTheme.Caption, LabTheme.InkDim).At(28, y + 24, 120, 18);
            LabUI.Box(card, "track", LabTheme.Surface2).At(160, y + 4, 480, 22);
            _fill[i] = LabUI.Box(card, "fill", LabTheme.Blue).At(160, y + 4, 4, 22);
            _weight[i] = LabUI.Label(card, "w", "", 20, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
                .At(660, y + 2, 120, 26);
        }

        _blendNote = LabUI.Label(card, "bn", "", LabTheme.Body, LabTheme.InkMid).At(28, 290, 780, 74);

        LabUI.Label(card, "why",
            "<b>Why not three separate states?</b>\n\n" +
            "Because then you owe a transition for every pair - idle to walk, walk to run, run to idle, and back - and " +
            "each one is a fixed duration that will be wrong at some speeds. The character jerks between gaits.\n\n" +
            "A blend tree replaces all of that with one number.\n\n" +
            "<b>The rule for deciding</b>\n\n" +
            "Things on the same scale go in a blend tree. Idle, walk and run are one scale: speed.\n\n" +
            "Things that are different conditions go in separate states. Alive and dead are not two points on a " +
            "scale, so they are two states.",
            LabTheme.Body, LabTheme.InkMid).At(848, LabUI.CardTop, W - 904, 300);
    }

    // ---- Layers ---------------------------------------------------------------
    void BuildLayers()
    {
        var card = LabUI.Card(Root, "L", "A second layer is how a character does two things at once", 0, 408, W, 372);

        // The two layers, drawn
        float lw = 700f;
        var baseL = LabUI.Round(card, "Base", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, lw, 104);
        LabUI.Box(baseL.transform, "acc", LabTheme.Blue).At(0, 0, lw, 3);
        LabUI.Label(baseL.transform, "n", "Base layer  -  the whole body", 19, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, lw - 44, 26);
        LabUI.Label(baseL.transform, "b", "Locomotion, jump, fall, land. Drives the legs, and everything else by default.",
                    LabTheme.Small, LabTheme.InkMid).At(22, 52, lw - 44, 40);

        var upper = LabUI.Round(card, "Up", LabTheme.Violet.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop + 116f, lw, 128);
        LabUI.Box(upper.transform, "acc", LabTheme.Violet).At(0, 0, lw, 3);
        LabUI.Label(upper.transform, "n", "Layer 2  -  avatar mask: arms and chest only", 19, LabTheme.Violet,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, lw - 44, 26);
        LabUI.Label(upper.transform, "b", "Shoot, reload, wave. The mask is what stops it touching the legs.",
                    LabTheme.Small, LabTheme.InkMid).At(22, 52, lw - 44, 30);
        LabUI.Box(upper.transform, "track", LabTheme.Surface2).At(22, 92, lw - 44, 18);
        _upperFill = LabUI.Box(upper.transform, "fill", LabTheme.Violet).At(22, 92, lw - 44, 18);

        _weightLabel = LabUI.Label(card, "wk", "", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 258f, 700, 18);
        LabUI.Slider(card, 28, LabUI.CardTop + 282f, 700, 22, 0f, 1f, _layerWeight, LabTheme.Violet,
                     v => { _layerWeight = v; Refresh(); });

        _layerNote = LabUI.Label(card, "ln", "", LabTheme.Body, LabTheme.InkMid)
            .At(772, LabUI.CardTop, W - 828, 200);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// the line everybody forgets - the default weight is 0</color>\n" +
            "anim.SetLayerWeight(1, 1f);",
            17, LabTheme.InkMid).At(772, LabUI.CardTop + 216f, W - 828, 60);

        LabUI.Label(card, "task",
            "Eight minutes, on your own character: add a layer, set its Avatar Mask to the upper body, put a wave clip " +
            "in it, and call SetLayerWeight(1, 1f). The character now waves while walking.",
            LabTheme.Small, LabTheme.InkDim).At(772, LabUI.CardTop + 284f, W - 828, 56);
    }

    void Refresh()
    {
        _speedLabel.text = "Speed parameter   " + _speed.ToString("0.00");

        // Standard 1D blend: linear between the two neighbouring thresholds.
        float[] w = new float[3];
        if (_speed <= ClipAt[1])
        {
            float t = Mathf.InverseLerp(ClipAt[0], ClipAt[1], _speed);
            w[0] = 1f - t; w[1] = t; w[2] = 0f;
        }
        else
        {
            float t = Mathf.InverseLerp(ClipAt[1], ClipAt[2], _speed);
            w[0] = 0f; w[1] = 1f - t; w[2] = t;
        }

        Color[] cols = { LabTheme.InkDim, LabTheme.Blue, LabTheme.Cyan };
        for (int i = 0; i < 3; i++)
        {
            _fill[i].At(160, LabUI.CardTop + 80f + i * 62f, Mathf.Max(4f, 480f * w[i]), 22);
            _fill[i].color = cols[i];
            _weight[i].text = (w[i] * 100f).ToString("0") + "%";
            _weight[i].color = w[i] > 0.5f ? LabTheme.Ink : LabTheme.InkDim;
        }

        int lead = w[0] >= w[1] && w[0] >= w[2] ? 0 : (w[1] >= w[2] ? 1 : 2);
        _blendNote.text =
            "At speed " + _speed.ToString("0.0") + " the character is mostly <b>" + ClipName[lead] + "</b>, and Unity " +
            "is playing the neighbouring clips together at those weights - both at once, sampled and mixed every " +
            "frame.\n\n" +
            "Slide it slowly through 3.0. Nothing switches; the mixture just moves. That smoothness is the entire " +
            "reason blend trees exist.";

        _weightLabel.text = "Layer weight   " + _layerWeight.ToString("0.00");
        _upperFill.At(22, 92, Mathf.Max(4f, (700f - 44f) * _layerWeight), 18);
        _layerNote.text = _layerWeight < 0.02f
            ? LabTheme.Tag(LabTheme.Red) + "<b>Weight 0 - the layer is doing nothing at all.</b></color>\n\n" +
              "This is the third of the three classic bugs. The layer is set up correctly, the mask is right, the clip " +
              "is right, and nothing happens - because a new layer's weight defaults to 0 and only code can raise it."
            : _layerWeight < 0.99f
            ? "<b>Partly blended.</b>\n\nThe upper body is a mix of the base layer's pose and this layer's, in that " +
              "proportion. Useful for fading an aim pose in rather than snapping to it."
            : LabTheme.Tag(LabTheme.Green) + "<b>Fully on.</b></color>\n\nThe masked bones come entirely from this " +
              "layer, and everything else still comes from the base. The legs keep running while the arms reload - " +
              "which is exactly what a second layer is for.";
    }
}
