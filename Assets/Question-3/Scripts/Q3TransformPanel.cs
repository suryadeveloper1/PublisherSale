using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - Transform, the one component every GameObject always has.
///
/// The parent square is driven every frame. The two children are real children
/// of its RectTransform, so they inherit its movement and rotation for free -
/// that parent-child relationship lives in Transform, not in the GameObject.
/// </summary>
public class Q3TransformPanel : LabPanel
{
    public override string TabName { get { return "Transform"; } }

    const float ArenaH = 280f;

    RectTransform _arena, _parent, _childA, _childB;
    Text _readLocal, _readWorld;
    LabChip _detachChip;
    bool _detached;
    float _t;

    protected override void Build()
    {
        BuildDemo();
        BuildWords();
    }

    void BuildDemo()
    {
        var card = LabUI.Card(Root, "Demo", "Transform is the one component you cannot remove", 0, 0, W, 430);
        LabUI.CardNote(card, "the parent moves and rotates - the children never asked to");

        var arena = LabUI.Box(card, "Arena", LabTheme.Bg).At(28, LabUI.CardTop, W - 56f, ArenaH);
        arena.gameObject.AddComponent<RectMask2D>();
        _arena = (RectTransform)arena.transform;

        _parent = (RectTransform)LabUI.Centered(_arena, "Parent", LabTheme.Violet, 12, 0, 0, 96, 96).transform;
        LabUI.Label(_parent, "pl", "parent", 13, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _childA = (RectTransform)LabUI.Centered(_parent, "Child A", LabTheme.Blue, 10, 170, 0, 58, 58).transform;
        LabUI.Label(_childA, "al", "A", 18, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _childB = (RectTransform)LabUI.Centered(_parent, "Child B", LabTheme.Green, 10, 0, -140, 58, 58).transform;
        LabUI.Label(_childB, "bl", "B", 18, LabTheme.Bg, TextAnchor.MiddleCenter, FontStyle.Bold).Fill();

        _detachChip = LabUI.Chip(card, "", 28, 360, 250, 38, LabTheme.Green, ToggleDetach, 15);
        SetChipText();

        _readLocal = LabUI.Label(card, "rl", "", LabTheme.Small, LabTheme.InkMid).At(306, 360, 700, 22);
        _readWorld = LabUI.Label(card, "rw", "", LabTheme.Small, LabTheme.InkMid).At(306, 382, 700, 22);
    }

    void BuildWords()
    {
        var card = LabUI.Card(Root, "Words", "Three words, three jobs", 0, 454, W, 326);

        float cw = (W - 56f - 48f) / 3f;
        Word(card, 28,             LabTheme.Ink, "GameObject", cw,
             "An empty container. It has a name, a layer and a tag, and no behaviour of its own. " +
             "On its own it does literally nothing.");
        Word(card, 28 + cw + 24f,  LabTheme.Amber, "Component", cw,
             "One job, attached to an object. Health, Rigidbody, AudioSource, your own scripts. " +
             "An object's identity is the list of these it carries.");
        Word(card, 28 + (cw + 24f) * 2f, LabTheme.Violet, "Transform", cw,
             "The one component every GameObject always has and you can never remove. It holds position, " +
             "rotation and scale - and it is what makes one object a child of another.");

        LabUI.Hairline(card, 28, 258, W - 56);
        LabUI.Label(card, "iv",
            "<b>In an interview:</b>  \"A GameObject is just a container for components, and Transform is the one " +
            "component that is always on it. So I split behaviour into small pieces - Health, Movement, Shooter - " +
            "and a new enemy is a different combination rather than a new class. Deep inheritance breaks down " +
            "because C# gives you one parent, and the base class ends up holding things half its children never use.\"",
            LabTheme.Small, LabTheme.InkMid).At(28, 274, W - 56, 44);
    }

    void Word(Transform card, float x, Color c, string title, float w, string body)
    {
        LabUI.Box(card, "bar", c).At(x, LabUI.CardTop, 46, 4);
        LabUI.Label(card, "t", title, LabTheme.H1, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop + 18, w, 30);
        LabUI.Label(card, "b", body, 17, LabTheme.InkMid).At(x, LabUI.CardTop + 56, w, 130);
    }

    // =========================================================================
    void ToggleDetach()
    {
        _detached = !_detached;
        // worldPositionStays: true keeps it exactly where it looks right now.
        _childB.SetParent(_detached ? _arena : _parent, true);
        SetChipText();
    }

    void SetChipText()
    {
        _detachChip.SetText(_detached ? "Re-attach child B" : "Detach child B");
        _detachChip.AsAction();
    }

    public override void OnShow()
    {
        if (_detached) ToggleDetach();
        _t = 0f;
    }

    public override void Tick()
    {
        _t += Time.deltaTime;

        // Only the parent is ever touched.
        _parent.anchoredPosition = new Vector2(Mathf.Sin(_t * 0.65f) * 330f, Mathf.Sin(_t * 0.9f) * 52f);
        _parent.localRotation = Quaternion.Euler(0f, 0f, -_t * 42f);

        _readLocal.text = string.Format(
            "Child A  localPosition  =  {0}({1:0}, {2:0})</color>      never changes - it is stored relative to the parent",
            LabTheme.Tag(LabTheme.Blue), _childA.anchoredPosition.x, _childA.anchoredPosition.y);

        Vector3 wp = _childA.position;
        _readWorld.text = string.Format(
            "Child A  world position  =  {0}({1:0}, {2:0})</color>      changes every frame, because the parent moved",
            LabTheme.Tag(LabTheme.Amber), wp.x, wp.y);
    }
}
