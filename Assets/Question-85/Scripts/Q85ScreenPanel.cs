using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the two problems, with the real screen values on one side and a
/// clearly-simulated notch on the other, because a desktop has no cutout.
/// </summary>
public class Q85ScreenPanel : LabPanel
{
    public override string TabName { get { return "Two problems, two fixes"; } }

    struct Device { public string Name; public int W, H; }

    static readonly Device[] Devices =
    {
        new Device { Name = "Phone 16:9",    W = 1080, H = 1920 },
        new Device { Name = "Phone 19.5:9",  W = 1170, H = 2532 },
        new Device { Name = "Phone 20:9",    W = 1080, H = 2400 },
        new Device { Name = "Tablet 4:3",    W = 1536, H = 2048 },
    };

    const float PhoneW = 300f, PhoneH = 520f;

    int _device = 1;
    float _match = 0.5f;
    bool _fitSafeArea;

    readonly LabChip[] _deviceChips = new LabChip[4];
    LabChip _fitChip;
    RectTransform _phone;
    Text _matchLabel, _scaleOut, _safeOut, _scalerOut;

    protected override void Build()
    {
        BuildLive();
        BuildScaler();
        Refresh();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "A notch takes screen away, and a canvas scaler decides how big things look",
                              0, 0, W, 780);
        LabUI.CardNote(card, "real screen values, plus a clearly simulated cutout");

        // ---- the mock device ----
        var frame = LabUI.Round(card, "F", LabTheme.Bg, LabUI.CardRadius).At(28, 76, PhoneW + 16f, PhoneH + 16f);
        _phone = LabUI.NewRect(frame.transform, "P").At(8, 8, PhoneW, PhoneH);

        _fitChip = LabUI.Chip(card, "Fit to the safe area", 28, 624, 300, 46, LabTheme.Green,
                              () => { _fitSafeArea = !_fitSafeArea; Refresh(); }, 17);

        // ---- the real readings ----
        float x = 372f;
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, 76, 520, 250);
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, 520, 3);
        LabUI.Label(box.transform, "k", "WHAT THIS SCREEN ACTUALLY REPORTS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 472, 18);
        _safeOut = LabUI.Label(box.transform, "v", "", 17, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 472, 170);

        var box2 = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(x, 350, 520, 190);
        LabUI.Box(box2.transform, "acc", LabTheme.Violet).At(0, 0, 520, 3);
        LabUI.Label(box2.transform, "k", "AND THE CANVAS SCALER IN THIS SCENE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 472, 18);
        _scalerOut = LabUI.Label(box2.transform, "v", "", 17, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 472, 118);

        LabUI.Label(card, "n",
            "<b>On a desktop the safe area is the whole screen</b>, which is exactly why this bug is never seen in " +
            "the editor. The cutout drawn on the mock device to the left is simulated, and labelled as such - " +
            "everything to the right of it is read from Unity.\n\n" +
            "<b>Press \"Fit to the safe area\"</b> and watch the button move out from under it. That is the whole " +
            "behaviour of the fitter script, which sets anchors rather than offsets so it survives rotation and any " +
            "screen size.",
            LabTheme.Body, LabTheme.InkMid).At(x, 560, 520, 176);
    }

    void BuildScaler()
    {
        float x = 928f;
        float cw = W - x - 28f;

        var host = LabUI.Round(Root, "SC", LabTheme.Surface2, LabUI.CardRadius).At(x, 76, cw, 660);
        LabUI.Box(host.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);

        LabUI.Label(host.transform, "t", "The Match slider, worked out", 22, LabTheme.Ink,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 28, cw - 56, 30);
        LabUI.Label(host.transform, "s", "Scale With Screen Size, reference 1080 x 1920", LabTheme.Small,
                    LabTheme.InkDim).At(28, 60, cw - 56, 22);

        for (int i = 0; i < Devices.Length; i++)
        {
            int k = i;
            _deviceChips[i] = LabUI.Chip(host.transform, Devices[i].Name, 28 + (i % 2) * 260f,
                                         96 + (i / 2) * 56f, 248, 46, LabTheme.Blue,
                                         () => { _device = k; Refresh(); }, 16);
        }

        _matchLabel = LabUI.Label(host.transform, "ml", "", LabTheme.Caption, LabTheme.InkDim,
                                  TextAnchor.UpperLeft, FontStyle.Bold).At(28, 216, cw - 56, 18);
        LabUI.Slider(host.transform, 28, 240, cw - 56, 22, 0f, 1f, _match, LabTheme.Cyan,
                     v => { _match = v; Refresh(); });

        _scaleOut = LabUI.Label(host.transform, "so", "", 17, LabTheme.Ink, TextAnchor.UpperLeft)
            .At(28, 282, cw - 56, 130);

        LabUI.Label(host.transform, "n",
            "<b>0 looks only at width, 1 only at height, and 0.5 takes both.</b>  0.5 is nearly always the safe " +
            "starting point, because it means no aspect ratio is ever badly wrong. A portrait game can justify 0 " +
            "and a landscape one 1 - but start at 0.5 and move only if something looks wrong.\n\n" +
            "<b>The formula is not a lerp between the two ratios.</b>  Unity interpolates in log space, which is " +
            "why a match of 0.5 on a very tall screen does not simply average the two numbers - and why moving the " +
            "slider a little can change more than you expect at extreme aspect ratios.",
            LabTheme.Body, LabTheme.InkMid).At(28, 430, cw - 56, 210);
    }

    void Refresh()
    {
        for (int i = 0; i < _deviceChips.Length; i++) _deviceChips[i].SetSelected(i == _device);
        _fitChip.SetSelected(_fitSafeArea);
        _matchLabel.text = "MATCH  " + _match.ToString("0.00");

        // ---- the real reads ----
        Rect safe = Screen.safeArea;
        bool full = Mathf.Approximately(safe.width, Screen.width) &&
                    Mathf.Approximately(safe.height, Screen.height);
        _safeOut.text =
            "Screen.width x height\n" +
            "   " + Screen.width + " x " + Screen.height + "\n\n" +
            "Screen.safeArea\n" +
            "   x " + safe.x.ToString("0") + ",  y " + safe.y.ToString("0") +
            ",  " + safe.width.ToString("0") + " x " + safe.height.ToString("0") + "\n\n" +
            (full ? LabTheme.Tag(LabTheme.InkDim) + "the whole screen - no cutout on this device</color>"
                  : LabTheme.Tag(LabTheme.Amber) + "part of the screen is unusable</color>");

        var scaler = Object.FindAnyObjectByType<CanvasScaler>();
        _scalerOut.text = scaler == null
            ? "No CanvasScaler found."
            : "Mode      " + scaler.uiScaleMode + "\n" +
              "Reference " + scaler.referenceResolution.x.ToString("0") + " x " +
                             scaler.referenceResolution.y.ToString("0") + "\n" +
              "Match     " + scaler.matchWidthOrHeight.ToString("0.00") + "\n" +
              "Factor    " + scaler.scaleFactor.ToString("0.00");

        // ---- the arithmetic ----
        var d = Devices[_device];
        float f = ScaleFactor(d.W, d.H, 1080f, 1920f, _match);
        float atZero = ScaleFactor(d.W, d.H, 1080f, 1920f, 0f);
        float atOne  = ScaleFactor(d.W, d.H, 1080f, 1920f, 1f);

        _scaleOut.text =
            d.Name + "   " + d.W + " x " + d.H + "\n\n" +
            LabTheme.Tag(LabTheme.Cyan) + "scale factor at this match:  " + f.ToString("0.000") + "</color>\n\n" +
            "at match 0 (width only):   " + atZero.ToString("0.000") + "\n" +
            "at match 1 (height only):  " + atOne.ToString("0.000") + "\n\n" +
            "A factor of 1 means a 100-pixel button is 100 physical pixels.";

        DrawPhone();
    }

    /// <summary>Unity's own MatchWidthOrHeight formula, in log space.</summary>
    static float ScaleFactor(float w, float h, float refW, float refH, float match)
    {
        float logWidth = Mathf.Log(w / refW, 2f);
        float logHeight = Mathf.Log(h / refH, 2f);
        return Mathf.Pow(2f, Mathf.Lerp(logWidth, logHeight, match));
    }

    void DrawPhone()
    {
        BeginPool();

        // the screen
        var screen = PoolBox(_phone);
        screen.color = LabTheme.Surface2;
        screen.raycastTarget = false;
        Place(screen.rectTransform, 0f, 0f, PhoneW, PhoneH);

        // the simulated cutout
        const float notchH = 54f, notchW = 150f;
        var notch = PoolBox(_phone);
        notch.color = LabTheme.Bg;
        notch.raycastTarget = false;
        Place(notch.rectTransform, (PhoneW - notchW) * 0.5f, 0f, notchW, notchH);

        var label = PoolText(_phone);
        label.text = "simulated cutout";
        label.color = LabTheme.InkDim;
        label.fontSize = LabTheme.Caption;
        label.fontStyle = FontStyle.Normal;
        label.alignment = TextAnchor.MiddleCenter;
        Place(label.rectTransform, (PhoneW - notchW) * 0.5f, 14f, notchW, 20f);

        // the pause button, with or without the fitter
        float top = _fitSafeArea ? notchH + 12f : 10f;
        var button = PoolBox(_phone);
        button.color = _fitSafeArea ? LabTheme.Green : LabTheme.Red;
        button.raycastTarget = false;
        Place(button.rectTransform, PhoneW - 76f, top, 60f, 46f);

        var btext = PoolText(_phone);
        btext.text = "II";
        btext.color = LabTheme.Bg;
        btext.fontSize = 20;
        btext.fontStyle = FontStyle.Bold;
        btext.alignment = TextAnchor.MiddleCenter;
        Place(btext.rectTransform, PhoneW - 76f, top, 60f, 46f);

        // the safe area outline
        if (_fitSafeArea)
        {
            Edge(0f, notchH, PhoneW, 1f);
            Edge(0f, PhoneH - 24f, PhoneW, 1f);
        }

        var note = PoolText(_phone);
        note.text = _fitSafeArea ? "inside the safe area" : "under the cutout";
        note.color = _fitSafeArea ? LabTheme.Green : LabTheme.Red;
        note.fontSize = LabTheme.Small;
        note.fontStyle = FontStyle.Bold;
        note.alignment = TextAnchor.MiddleCenter;
        Place(note.rectTransform, 0f, PhoneH - 40f, PhoneW, 24f);

        EndPool();
    }

    void Edge(float x, float y, float w, float h)
    {
        var b = PoolBox(_phone);
        b.color = LabTheme.Green.A(0.5f);
        b.raycastTarget = false;
        Place(b.rectTransform, x, y, w, h);
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localRotation = Quaternion.identity;
    }
}
