using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Section 3 - the tool that answers "what is eating my click" in about five
/// seconds. This runs the same raycast the EventSystem runs, live.
/// </summary>
public class Q32PointerPanel : LabPanel
{
    public override string TabName { get { return "What is under the pointer"; } }

    readonly List<RaycastResult> _hits = new List<RaycastResult>();
    Transform _rows;
    Text _top, _pos, _none;

    protected override void Build()
    {
        BuildLive();
        BuildTool();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Everything the raycaster found under your pointer, right now", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "k", "TOPMOST - THIS IS WHAT GETS THE EVENT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 700, 18);
        _top = LabUI.Label(card, "t", "-", 34, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 22f, 700, 50);
        _pos = LabUI.Label(card, "p", "", LabTheme.Small, LabTheme.InkDim).At(28, LabUI.CardTop + 78f, 700, 24);

        LabUI.Hairline(card, 28, LabUI.CardTop + 112f, 700);
        LabUI.Label(card, "sk", "EVERYTHING ELSE UNDERNEATH IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 124f, 700, 18);
        _rows = LabUI.NewRect(card, "Rows").At(28, LabUI.CardTop + 150f, 700, 180);
        _none = LabUI.Label(card, "n", "", LabTheme.Body, LabTheme.InkDim).At(28, LabUI.CardTop + 150f, 700, 40);

        LabUI.Label(card, "b",
            "<b>The same thing, without any script</b>\n\n" +
            "Press Play, select the <b>EventSystem</b> object in the Hierarchy, and look at its Inspector. Unity shows " +
            "a live readout there, and the line that matters is <b>Pointer Enter</b>.\n\n" +
            "Move the mouse over the button that will not work and read that line. If it names your button, the " +
            "problem is downstream - interactable, or the onClick listener. If it names anything else, you have " +
            "just found the thing sitting on top.\n\n" +
            "That is the whole technique, and it turns a half-hour hunt into about five seconds. It is also worth " +
            "saying out loud in an interview, because it is the difference between knowing the chain and knowing how " +
            "to work it.",
            LabTheme.Body, LabTheme.InkMid).At(772, LabUI.CardTop, W - 828, 340);
    }

    void BuildTool()
    {
        var card = LabUI.Card(Root, "T", "Four minutes, and you will never lose an hour to this again", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 180);
        LabUI.Label(a.transform, "n", "Break it on purpose", 21, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(a.transform, "b",
            "Make a button that works. Now drop an Image on top of it, set its alpha to 0, and leave Raycast Target " +
            "ticked.\n\n" +
            "The button dies instantly, and absolutely nothing on screen looks different. This is the single most " +
            "common cause, and having produced it deliberately once is what makes you check for it first.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 112);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 180);
        LabUI.Label(b.transform, "n", "Then find it in five seconds", 21, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(b.transform, "b",
            "Still in Play mode, select the EventSystem and hover over the dead button.\n\n" +
            "Pointer Enter names the invisible image rather than the button. You have gone from \"the button is " +
            "broken\" to \"this specific object is in the way\" without opening a single script.",
            LabTheme.Body, LabTheme.InkMid).At(24, 58, cw - 48, 112);

        LabUI.Label(card, "f",
            "Above, the same raycast is running every frame against this scene's own canvas - move the pointer over " +
            "the tabs, the cards and the empty background and watch the list change.",
            LabTheme.Body, LabTheme.InkMid).At(28, 262, W - 56, 40);
    }

    public override void Tick()
    {
        var es = EventSystem.current;
        if (es == null) { _top.text = "no EventSystem"; return; }

        Vector2 p = PointerPosition();
        _pos.text = "pointer at " + Mathf.RoundToInt(p.x) + ", " + Mathf.RoundToInt(p.y);

        var data = new PointerEventData(es) { position = p };
        _hits.Clear();
        es.RaycastAll(data, _hits);

        if (_hits.Count == 0)
        {
            _top.text = "nothing";
            _top.color = LabTheme.InkDim;
            _none.text = "The raycaster found nothing here. A click at this point reaches no UI at all.";
            BeginPool(); EndPool();
            return;
        }

        _top.text = Describe(_hits[0]);
        _top.color = LabTheme.Cyan;
        _none.text = _hits.Count == 1 ? "Nothing underneath it." : "";

        BeginPool();
        int shown = Mathf.Min(_hits.Count - 1, 7);
        for (int i = 0; i < shown; i++)
        {
            var t = PoolText(_rows);
            t.text = (i + 2) + ".   " + Describe(_hits[i + 1]);
            t.fontSize = 16;
            t.color = LabTheme.InkDim;
            t.alignment = TextAnchor.MiddleLeft;
            t.At(0, i * 24f, 700, 22);
        }
        EndPool();
    }

    static string Describe(RaycastResult r)
    {
        if (r.gameObject == null) return "(gone)";
        var t = r.gameObject.transform;
        string parent = t.parent != null ? t.parent.name + " / " : "";
        return parent + r.gameObject.name;
    }

    static Vector2 PointerPosition()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch != null)
            return Touchscreen.current.primaryTouch.position.ReadValue();
        return Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }
}
