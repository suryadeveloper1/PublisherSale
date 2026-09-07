using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the three other camera settings this question always turns into,
/// with the culling mask shown live off the scene's own camera.
/// </summary>
public class Q26CameraPanel : LabPanel
{
    public override string TabName { get { return "Three more camera settings"; } }

    protected override void Build()
    {
        BuildSettings();
        BuildCulling();
    }

    void BuildSettings()
    {
        var card = LabUI.Card(Root, "S", "Where this question usually goes next", 0, 0, W, 452);

        float cw = (W - 56f - 24f) / 3f;

        Setting(card, 28, cw, LabTheme.Blue, "Culling Mask",
            "Which layers this camera is allowed to see.",
            "Every multi-camera setup in every game is built out of this one field. A minimap camera sees only the " +
            "Terrain and Marker layers. A weapon camera sees only Weapon, and renders on top with its own near plane " +
            "- which, incidentally, is the standard cure for a gun clipping through walls.",
            "Camera  >  Culling Mask");

        Setting(card, 28 + cw + 12f, cw, LabTheme.Violet, "Projection",
            "Perspective, or orthographic.",
            "Perspective makes distant things smaller, which is what almost every 3D game wants. Orthographic keeps " +
            "size constant at any distance - so it is the right answer for 2D, isometric and strategy, and it also " +
            "removes the depth precision problem entirely, because orthographic depth is linear.",
            "Camera  >  Projection");

        Setting(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "Occlusion Culling",
            "Do not render what a wall is hiding.",
            "Different from frustum culling, which only drops what is off screen. Occlusion culling drops what is on " +
            "screen but behind something solid - and it has to be baked, because it is precomputed visibility rather " +
            "than a runtime test. Worth it indoors, close to pointless on an open plain.",
            "Window  >  Rendering  >  Occlusion Culling");
    }

    void Setting(Transform card, float x, float cw, Color c, string name, string what, string body, string where)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 314);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 28);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink).At(22, 56, cw - 44, 44);
        LabUI.Hairline(box.transform, 22, 108, cw - 44);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(22, 122, cw - 44, 156);
        LabUI.Label(box.transform, "p", where, LabTheme.Caption, LabTheme.InkDim).At(22, 282, cw - 44, 22);
    }

    void BuildCulling()
    {
        var card = LabUI.Card(Root, "C", "This scene's own camera, read live", 0, 476, W, 304);

        var cam = Camera.main;
        if (cam == null) cam = Object.FindAnyObjectByType<Camera>();

        float bw = (W - 56f - 36f) / 4f;
        if (cam == null)
        {
            LabUI.Label(card, "none", "No camera found in this scene.", LabTheme.Body, LabTheme.InkDim)
                .At(28, LabUI.CardTop, W - 56, 40);
            return;
        }

        Value(card, 28 + (bw + 12f) * 0f, bw, LabTheme.Green,  "NEAR CLIP PLANE", cam.nearClipPlane.ToString("0.###") + " m");
        Value(card, 28 + (bw + 12f) * 1f, bw, LabTheme.Amber,  "FAR CLIP PLANE",  cam.farClipPlane.ToString("0") + " m");
        Value(card, 28 + (bw + 12f) * 2f, bw, LabTheme.Blue,   "FAR / NEAR",      (cam.farClipPlane / Mathf.Max(0.0001f, cam.nearClipPlane)).ToString("0"));
        Value(card, 28 + (bw + 12f) * 3f, bw, LabTheme.Violet, "PROJECTION",      cam.orthographic ? "Orthographic" : "Perspective");

        LabUI.Label(card, "b",
            cam.orthographic
                ? "This lab runs on an orthographic camera, so the near and far planes above are along a linear depth " +
                  "range - no squeeze, and no Z-fighting to speak of. Switch a scene to perspective and the arithmetic " +
                  "on the first tab starts to apply."
                : "Those two numbers are the whole of the first tab. Read them off any scene that flickers, work out " +
                  "far divided by near, and you will usually have found the problem before opening anything else.",
            LabTheme.Body, LabTheme.InkMid).At(28, 214, W - 56, 70);
    }

    void Value(Transform card, float x, float w, Color c, string kicker, string value)
    {
        var box = LabUI.Round(card, "V", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, w, 122);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(20, 24, w - 40, 18);
        LabUI.Label(box.transform, "v", value, 30, c, TextAnchor.UpperLeft, FontStyle.Bold).At(20, 50, w - 40, 44);
    }
}
