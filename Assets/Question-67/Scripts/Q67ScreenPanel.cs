using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the small question that always follows: is that object on screen?
/// A real transform orbits the real main camera and the real WorldToScreenPoint
/// result is printed as it goes round.
/// </summary>
public class Q67ScreenPanel : LabPanel
{
    public override string TabName { get { return "Is it on screen?"; } }

    const float ViewW = 440f, ViewH = 248f;

    Transform _target;
    RectTransform _dot;
    Text _x, _y, _z, _verdict;
    Image _dotImg;
    float _angle;

    protected override void Build()
    {
        BuildLive();
        BuildAnswer();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "An object orbiting the camera, and what the maths says about it", 0, 0, W, 428);
        LabUI.CardNote(card, "a real transform, read through Camera.main");

        var view = LabUI.Round(card, "V", LabTheme.Bg, LabUI.CardRadius).At(28, 84, ViewW, ViewH);
        LabUI.Label(view.transform, "k", "WHERE THE SCREEN COORDINATES PUT IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(16, 12, ViewW - 32, 18);
        _dotImg = LabUI.Round(view.transform, "D", LabTheme.Green, 7);
        _dot = _dotImg.rectTransform;
        _dot.sizeDelta = new Vector2(18f, 18f);

        LabUI.Label(card, "cap",
            "The dot is placed by <b>WorldToScreenPoint</b> alone, with no check on z - which is exactly the bug.",
            LabTheme.Small, LabTheme.InkDim).At(28, 344, ViewW, 44);

        float bw = 170f;
        _x = Stat(card, 500 + (bw + 12f) * 0f, 84, bw, "SCREEN X", LabTheme.Blue);
        _y = Stat(card, 500 + (bw + 12f) * 1f, 84, bw, "SCREEN Y", LabTheme.Blue);
        _z = Stat(card, 500 + (bw + 12f) * 2f, 84, bw, "Z", LabTheme.Amber);

        _verdict = LabUI.Label(card, "v", "", 22, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(500, 212, W - 556, 40);

        LabUI.Label(card, "b",
            "<b>z is the distance in front of the camera, and it is the only one that tells you the truth.</b>  " +
            "When the object goes behind you, x and y keep returning numbers that look perfectly reasonable - " +
            "often right in the middle of the screen. Watch the dot swing back across while z is negative.\n\n" +
            "So the test is <b>z &gt; 0 first</b>, then the rectangle. Every off-screen indicator arrow and every " +
            "floating health bar that has ever appeared behind the player is this one missing check.",
            LabTheme.Body, LabTheme.InkMid).At(500, 258, W - 556, 150);
    }

    Text Stat(Transform card, float x, float y, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.ChipRadius).At(x, y, w, 112);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, w - 40, 18);
        return LabUI.Label(box.transform, "v", "-", 30, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(20, 46, w - 40, 48);
    }

    public override void OnShow()
    {
        if (_target != null) return;
        var go = new GameObject("Q67 Orbiting Target");
        _target = go.transform;
    }

    public override void Tick()
    {
        var cam = Camera.main;
        if (_target == null || cam == null) return;

        _angle += Time.deltaTime * 0.8f;
        Vector3 offset = Quaternion.Euler(0f, _angle * Mathf.Rad2Deg, 0f) * new Vector3(0f, 0f, 9f);
        _target.position = cam.transform.position + offset + new Vector3(0f, Mathf.Sin(_angle * 2f) * 1.5f, 0f);

        Vector3 s = cam.WorldToScreenPoint(_target.position);
        bool behind = s.z < 0f;

        _x.text = Mathf.RoundToInt(s.x).ToString();
        _y.text = Mathf.RoundToInt(s.y).ToString();
        _z.text = s.z.ToString("0.0");
        _z.color = behind ? LabTheme.Red : LabTheme.Green;

        float nx = Mathf.Clamp01(s.x / Mathf.Max(1f, Screen.width));
        float ny = Mathf.Clamp01(s.y / Mathf.Max(1f, Screen.height));
        _dot.anchoredPosition = new Vector2(16f + nx * (ViewW - 50f), -(40f + (1f - ny) * (ViewH - 74f)));
        _dotImg.color = behind ? LabTheme.Red : LabTheme.Green;

        _verdict.text = behind
            ? LabTheme.Tag(LabTheme.Red) + "Behind the camera - and x and y still look fine</color>"
            : LabTheme.Tag(LabTheme.Green) + "In front of the camera</color>";
    }

    public void Teardown()
    {
        if (_target == null) return;
        Object.Destroy(_target.gameObject);
        _target = null;
    }

    // ---- The answer --------------------------------------------------------
    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "Say the shared idea first, then the three variations", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"All three are the same idea - a second camera. For the minimap and the mirror I render that camera " +
            "into a <b>RenderTexture</b> and show it on a RawImage or a quad, and I set its <b>Culling Mask</b> to " +
            "just the layers it needs so the whole scene is not drawn twice. For weapon clipping I use URP's " +
            "<b>camera stacking</b> - a Base camera for the world and an Overlay camera for the weapon, which has " +
            "its own near plane so the gun can never end up inside a wall. And I keep in mind that every extra " +
            "camera does its own culling and its own render, so I keep the RenderTexture small and update the " +
            "minimap every third frame rather than every frame.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1020, 190);

        var box = LabUI.Round(card, "T", LabTheme.Surface2, LabUI.CardRadius).At(1076, LabUI.CardTop, W - 1132, 190);
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, W - 1132, 3);
        LabUI.Label(box.transform, "k", "SIX MINUTES, FROM NOTHING", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 1180, 18);
        LabUI.Label(box.transform, "b",
            "Create a Render Texture at 256 square. Add a camera above the scene looking down, set it to " +
            "Orthographic, and drop the texture into its <b>Target Texture</b>.\n\n" +
            "Put a RawImage on a Canvas and give it the same texture. That is the minimap.\n\n" +
            "Now cut the Culling Mask down and watch the triangle count in Stats fall.",
            LabTheme.Small, LabTheme.InkMid).At(24, 52, W - 1180, 130);

        LabUI.Label(card, "f",
            "The first tab is that setup, built in code and running - so the RenderTexture memory and the cost of " +
            "narrowing the mask are numbers you can move rather than claims.",
            LabTheme.Body, LabTheme.InkDim).At(28, 278, W - 56, 40);
    }
}
