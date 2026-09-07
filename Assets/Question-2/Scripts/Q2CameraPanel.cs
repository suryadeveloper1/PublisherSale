using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tab 3 - camera follow in Update versus LateUpdate.
///
/// Both viewports show the same target moving the same way. The camera's only
/// job is to hold the square on the white centre line. One of them cannot,
/// because it reads the target's position before the target has moved.
/// </summary>
public class Q2CameraPanel : Q2Panel
{
    public override string TabName { get { return "Camera in LateUpdate"; } }

    const float WorldMid = 1400f;
    const float BodySize = 44f;
    const float BodyY    = 76f;
    const float ViewH    = 196f;

    RectTransform _badWorld, _goodWorld, _badBody, _goodBody;
    Q2FollowMeter _meter;
    float _viewW;
    Text  _badStat, _goodStat;
    Image _badBar, _goodBar;
    float _badPeak, _goodPeak;

    protected override void Build()
    {
        var demo = LabUI.Card(Root, "Demo", "Two cameras, one target", 0, 0, W, 392);
        LabUI.CardNote(demo, "the camera's only job is to hold the square on the white line");

        _viewW = (W - LabUI.CardPad * 2f - 24f) / 2f;

        _badWorld  = Viewport(demo, LabUI.CardPad,                 LabTheme.Red,
                              "Follows in Update", out _badBody);
        _goodWorld = Viewport(demo, LabUI.CardPad + _viewW + 24f,  LabTheme.Green,
                              "Follows in LateUpdate", out _goodBody);

        _badStat  = LabUI.Label(demo, "s1", "", LabTheme.Small, LabTheme.InkMid)
            .At(LabUI.CardPad, 316, _viewW, 24);
        _goodStat = LabUI.Label(demo, "s2", "", LabTheme.Small, LabTheme.InkMid)
            .At(LabUI.CardPad + _viewW + 24f, 316, _viewW, 24);

        LabUI.Box(demo, "bg1", LabTheme.Surface2).At(LabUI.CardPad, 348, _viewW, 8);
        LabUI.Box(demo, "bg2", LabTheme.Surface2).At(LabUI.CardPad + _viewW + 24f, 348, _viewW, 8);
        _badBar  = LabUI.Box(demo, "bar1", LabTheme.Red).At(LabUI.CardPad, 348, 0, 8);
        _goodBar = LabUI.Box(demo, "bar2", LabTheme.Green).At(LabUI.CardPad + _viewW + 24f, 348, 0, 8);

        // ---- Live components ---------------------------------------------------
        var host = new GameObject("Camera Demo");
        host.transform.SetParent(Root, false);

        var target = host.AddComponent<Q2FollowTarget>();
        target.Bodies   = new[] { _badBody, _goodBody };
        target.WorldMid = WorldMid;
        target.BodyY    = BodyY;
        target.BodySize = BodySize;

        var bad = host.AddComponent<Q2FollowInUpdate>();
        bad.Target = target; bad.World = _badWorld; bad.ViewW = _viewW; bad.WorldMid = WorldMid;

        var good = host.AddComponent<Q2FollowInLateUpdate>();
        good.Target = target; good.World = _goodWorld; good.ViewW = _viewW; good.WorldMid = WorldMid;

        _meter = host.AddComponent<Q2FollowMeter>();
        _meter.BadWorld  = _badWorld;  _meter.BadBody  = _badBody;
        _meter.GoodWorld = _goodWorld; _meter.GoodBody = _goodBody;
        _meter.ViewW = _viewW; _meter.BodySize = BodySize;

        // ---- Explanation ---------------------------------------------------------
        var why = LabUI.Card(Root, "Why", "Why camera follow belongs in LateUpdate", 0, 416, W, 240);

        LabUI.Label(why, "Body",
            "Unity gives no ordering guarantee between two Update calls. If the camera's Update happens to run " +
            "first, it moves to where the player <b>was last frame</b>, and then the player moves. The error is " +
            "different every frame, and a changing error is what your eye reads as <b>jitter</b>. Drop the frame " +
            "rate and it gets worse, because each frame moves the player further.\n\n" +
            "<b>LateUpdate</b> is the one promise you get: it runs after every Update in the frame. So the camera " +
            "always reads a position that is already final.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900f, 150f);

        LabUI.Label(why, "Code",
            "public class CameraFollow : MonoBehaviour\n" +
            "{\n" +
            "    public Transform target;\n" +
            "    public Vector3 offset = new Vector3(0, 4, -8);\n\n" +
            "    void LateUpdate()          // not Update\n" +
            "    {\n" +
            "        transform.position = target.position + offset;\n" +
            "    }\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(970f, LabUI.CardTop, 794f, 150f);
    }

    RectTransform Viewport(Transform card, float x, Color c, string title, out RectTransform body)
    {
        LabUI.Label(card, "T", title, 19, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop, _viewW, 26);

        // A RectMask2D clips to a rectangle, so this stays square on purpose -
        // rounded corners here would be covered by the world inside it anyway.
        var view = LabUI.Box(card, "Viewport", LabTheme.Bg).At(x, 104, _viewW, ViewH);
        view.gameObject.AddComponent<RectMask2D>();

        // The world the camera moves around.
        var world = LabUI.NewRect(view.transform, "World");
        world.sizeDelta = new Vector2(WorldMid * 2f, ViewH);
        world.anchoredPosition = Vector2.zero;

        for (int i = 0; i < 32; i++)
            LabUI.Box(world, "stripe", LabTheme.Surface2.A(i % 2 == 0 ? 0.9f : 0.45f))
                .At(i * 90f, 0f, 90f, ViewH);
        for (int i = 0; i < 16; i++)
            LabUI.Box(world, "post", c.A(0.3f)).At(i * 180f, 150f, 6f, 46f);

        body = (RectTransform)LabUI.Round(world, "Body", c, 8)
                                  .At(WorldMid, BodyY, BodySize, BodySize).transform;

        // The centre line stays put - it belongs to the screen, not the world.
        LabUI.Box(view.transform, "Center", LabTheme.Ink.A(0.85f)).At(_viewW * 0.5f - 1f, 0f, 2f, ViewH);

        return world;
    }

    public override void OnShow() { _badPeak = _goodPeak = 0f; }

    public override void Tick()
    {
        if (_meter == null) return;

        // Measured at the very end of the previous frame, once both cameras were done.
        float bad  = _meter.BadOffset;
        float good = _meter.GoodOffset;

        _badPeak  = Mathf.Max(_badPeak  * 0.995f, Mathf.Abs(bad));
        _goodPeak = Mathf.Max(_goodPeak * 0.995f, Mathf.Abs(good));

        _badStat.text  = string.Format("off the line by {0}{1:0.0} px</color>      peak {2:0.0} px",
                                       LabTheme.Tag(LabTheme.Red), Mathf.Abs(bad), _badPeak);
        _goodStat.text = string.Format("off the line by {0}{1:0.0} px</color>      peak {2:0.0} px",
                                       LabTheme.Tag(LabTheme.Green), Mathf.Abs(good), _goodPeak);

        Bar(_badBar,  Mathf.Abs(bad));
        Bar(_goodBar, Mathf.Abs(good));
    }

    void Bar(Image bar, float px)
    {
        var rt = (RectTransform)bar.transform;
        rt.sizeDelta = new Vector2(Mathf.Clamp(px * 4f, 0f, _viewW), 8f);
    }
}
