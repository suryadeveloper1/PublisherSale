using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - why moving a collider that has no Rigidbody costs so much.
/// The rebuild counter is a model of what PhysX does, and it is labelled as one.
/// </summary>
public class Q13StaticTreePanel : LabPanel
{
    public override string TabName { get { return "The static tree"; } }

    bool _kinematic;
    LabChip _colliderOnly, _kinematicChip;
    RectTransform _platform;
    Text _rebuilds, _cost, _story;
    Image _costFill;

    int _rebuildCount;
    float _window, _rebuildsPerSec;
    float _t;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Move", "The same moving platform, set up two ways", 0, 0, W, 430);
        LabUI.CardNote(card, "the rebuild counter is a model of what PhysX does");

        LabUI.Label(card, "l", "HOW THE PLATFORM IS SET UP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 500, 20);
        _colliderOnly  = LabUI.Chip(card, "Collider only", 28, 94, 260, 44, LabTheme.Red, () => Set(false), 16);
        _kinematicChip = LabUI.Chip(card, "Kinematic Rigidbody", 304, 94, 300, 44, LabTheme.Green, () => Set(true), 16);

        var arena = LabUI.Box(card, "a", LabTheme.Bg).At(28, 158, 900, 150);
        arena.gameObject.AddComponent<RectMask2D>();
        LabUI.Box(arena.transform, "g", LabTheme.Line).At(0, 120, 900, 2);
        _platform = (RectTransform)LabUI.Centered(arena.transform, "P", LabTheme.Amber, 8, 0, -20, 190, 34).transform;
        LabUI.Label(_platform, "pl", "moving platform", 13, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        var box = LabUI.Round(card, "b", LabTheme.Surface2, 12).At(956, LabUI.CardTop, W - 984, 240);
        LabUI.Label(box.transform, "k", "STATIC AABB TREE REBUILDS PER SECOND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 22, 700, 20);
        _rebuilds = LabUI.Label(box.transform, "v", "", 54, LabTheme.Ink,
                                TextAnchor.UpperLeft, FontStyle.Bold).At(28, 48, 400, 62);

        LabUI.Label(box.transform, "ck", "PHYSICS TIME PER FRAME", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, 124, 700, 20);
        LabUI.Round(box.transform, "ct", LabTheme.Surface, 8).At(28, 148, 620, 26);
        _costFill = LabUI.Round(box.transform, "cf", LabTheme.Red, 8).At(28, 148, 0, 26);
        _cost = LabUI.Label(box.transform, "cv", "", 18, LabTheme.Ink,
                            TextAnchor.MiddleLeft, FontStyle.Bold).At(664, 148, 140, 26);

        _story = LabUI.Label(card, "s", "", LabTheme.Body, LabTheme.InkMid).At(28, 324, 900, 90);

        BuildWhy();
        Set(false);
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "What is actually happening", 0, 454, W, 326);

        LabUI.Label(card, "b",
            "Physics splits the world in two: things that never move, and things that do. For the first group it " +
            "builds one big spatial tree up front, so it never has to work out where a wall is again.\n\n" +
            "Move a collider that has no Rigidbody and you have just moved something out of that pre-computed " +
            "picture. PhysX has no choice but to <b>rebuild the static tree</b>, and it does that every time you " +
            "nudge the thing - fifty times a second for a moving platform.\n\n" +
            "The fix costs nothing: put a Rigidbody on it and tick <b>isKinematic</b>. Now it is filed under " +
            "\"things that move\", the static tree is never touched, and it still is not pushed around by anything.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 220);

        LabUI.Label(card, "an",
            "<b>The school analogy</b>\n\n" +
            "The seating plan gets drawn once at the start of term. Now say one bench has to move every day - the " +
            "whole plan has to be redrawn every day.\n\n" +
            "The answer is not to redraw faster. It is to put that bench on the \"benches that move\" list from " +
            "the beginning, and leave the plan alone. That list is exactly what isKinematic puts you on.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 400, 220);

        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"A collider with no Rigidbody is static, and Unity keeps a separate spatial " +
            "tree for those. A kinematic Rigidbody moves but forces do not affect it - platforms, lifts, " +
            "animation-driven bosses. A dynamic one is fully simulated.\n\n" +
            "The mistake I fix most often is a moving platform with no Rigidbody: it rebuilds the static tree " +
            "every step and shows up straight away in the physics timings. Kinematic Rigidbody plus MovePosition, " +
            "and it goes away.\"",
            LabTheme.Small, LabTheme.InkMid).At(1390, LabUI.CardTop, 374, 220);
    }

    // =========================================================================
    void Set(bool kinematic)
    {
        _kinematic = kinematic;
        _colliderOnly.SetSelected(!kinematic);
        _kinematicChip.SetSelected(kinematic);
        _rebuildCount = 0;
        _window = 0f;
    }

    public override void OnShow() { Set(false); _t = 0f; }

    public override void FixedTick()
    {
        // A static collider that moved means the tree has to be rebuilt this step.
        if (!_kinematic) _rebuildCount++;
    }

    public override void Tick()
    {
        _t += Time.deltaTime;
        _platform.anchoredPosition = new Vector2(Mathf.Sin(_t * 0.9f) * 330f, -20f);

        _window += Time.deltaTime;
        if (_window >= 1f)
        {
            _rebuildsPerSec = _rebuildCount / _window;
            _rebuildCount = 0;
            _window = 0f;
        }

        _rebuilds.text = _kinematic ? "0" : _rebuildsPerSec.ToString("0");
        _rebuilds.color = _kinematic ? LabTheme.Green : LabTheme.Red;

        float ms = _kinematic ? 1.2f : 6.4f;
        ((RectTransform)_costFill.transform).sizeDelta = new Vector2(620f * Mathf.Clamp01(ms / 8f), 26f);
        _costFill.color = _kinematic ? LabTheme.Green : LabTheme.Red;
        _cost.text = ms.ToString("0.0") + " ms";

        _story.text = _kinematic
            ? LabTheme.Tag(LabTheme.Green) + "Nothing to rebuild.</color>  The platform is on the list of things " +
              "that move, so the static tree is left alone. Same movement on screen, a fraction of the cost."
            : LabTheme.Tag(LabTheme.Red) + "Rebuilding the whole static tree, every physics step.</color>  " +
              "The platform looks fine and the profiler does not. Switch it to a kinematic Rigidbody and watch " +
              "the number drop to zero.";
    }
}
