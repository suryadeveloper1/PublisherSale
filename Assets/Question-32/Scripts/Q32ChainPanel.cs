using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the five links a click has to cross, with a real button and a
/// real invisible blocker you can put in its way.
/// </summary>
public class Q32ChainPanel : LabPanel
{
    public override string TabName { get { return "The five links"; } }

    Image      _blocker;
    CanvasGroup _group;
    Button     _button;
    LabChip    _blockChip, _groupChip, _interactChip, _targetChip;
    Text       _count, _verdict;
    int        _clicks;

    protected override void Build()
    {
        BuildChain();
        BuildLive();
        Refresh();
    }

    void BuildChain()
    {
        var card = LabUI.Card(Root, "C", "A click crosses five things, and any one of them can eat it", 0, 0, W, 268);

        string[] names = { "EventSystem", "Graphic Raycaster", "Raycast Target", "Topmost wins", "Button.onClick" };
        string[] where = { "one, in the scene", "on the Canvas", "ticked on the Image", "sort order decides", "your method" };
        Color[]  cols  = { LabTheme.Blue, LabTheme.Cyan, LabTheme.Green, LabTheme.Amber, LabTheme.Violet };

        float bw = 300f, gap = 58f;
        for (int i = 0; i < 5; i++)
        {
            float x = 28 + i * (bw + gap);
            var box = LabUI.Round(card, "L", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, bw, 108);
            LabUI.Box(box.transform, "acc", cols[i]).At(0, 0, bw, 3);
            LabUI.Label(box.transform, "n", names[i], 19, cols[i], TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, bw - 44, 26);
            LabUI.Label(box.transform, "w", where[i], LabTheme.Small, LabTheme.InkDim).At(22, 54, bw - 44, 40);

            if (i < 4)
                LabUI.Box(card, "wire", LabTheme.Line).At(x + bw + 12f, LabUI.CardTop + 54f, gap - 24f, 2);
        }

        LabUI.Label(card, "f",
            "Break any link and the click simply disappears. <b>Unity does not log anything</b> - there is no error, " +
            "no warning, and the button looks completely normal. Which is why the answer to this question is a " +
            "checklist rather than a fact.",
            LabTheme.Body, LabTheme.InkMid).At(28, 216, W - 56, 46);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "A real button, and four ways to break it", 0, 292, W, 488);

        // The button, wrapped in a CanvasGroup, with a blocker sitting on top.
        var stage = LabUI.Round(card, "Stage", LabTheme.Bg, LabUI.CardRadius).At(28, LabUI.CardTop, 620, 300);

        var groupGo = LabUI.NewRect(stage.transform, "Group");
        groupGo.anchorMin = Vector2.zero;
        groupGo.anchorMax = Vector2.one;
        groupGo.offsetMin = Vector2.zero;
        groupGo.offsetMax = Vector2.zero;
        _group = groupGo.gameObject.AddComponent<CanvasGroup>();

        var chip = LabUI.Chip(groupGo, "Click me", 170, 110, 280, 80, LabTheme.Green, OnClicked, 22);
        chip.AsAction();
        _button = chip.Root.GetComponent<Button>();

        // An entirely invisible image, on top, with raycastTarget left on.
        _blocker = LabUI.Round(stage.transform, "Blocker", new Color(1f, 1f, 1f, 0f), LabUI.CardRadius)
            .At(60, 60, 500, 180);
        _blocker.raycastTarget = true;
        _blocker.gameObject.SetActive(false);

        LabUI.Label(card, "ck", "CLICKS THAT REACHED onClick", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(680, LabUI.CardTop, 400, 18);
        _count = LabUI.Label(card, "c", "0", 62, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(680, LabUI.CardTop + 22f, 400, 76);

        _blockChip    = LabUI.Chip(card, "Invisible image on top", 680, LabUI.CardTop + 110f, 300, 46, LabTheme.Red,
                                   () => { _blocker.gameObject.SetActive(!_blocker.gameObject.activeSelf); Refresh(); }, 16);
        _groupChip    = LabUI.Chip(card, "CanvasGroup blocksRaycasts", 680, LabUI.CardTop + 166f, 300, 46, LabTheme.Amber,
                                   () => { _group.blocksRaycasts = !_group.blocksRaycasts; Refresh(); }, 16);
        _interactChip = LabUI.Chip(card, "Button.interactable", 680, LabUI.CardTop + 222f, 300, 46, LabTheme.Violet,
                                   () => { _button.interactable = !_button.interactable; Refresh(); }, 16);
        _targetChip   = LabUI.Chip(card, "Image.raycastTarget", 680, LabUI.CardTop + 278f, 300, 46, LabTheme.Blue,
                                   () => { var g = _button.targetGraphic; g.raycastTarget = !g.raycastTarget; Refresh(); }, 16);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1020, LabUI.CardTop + 110f, W - 1076, 260);

        LabUI.Label(card, "note",
            "<b>The first one is the one that catches everybody.</b>\n\n" +
            "That blocker is an Image with alpha 0. It is completely invisible, it changes nothing on screen, and " +
            "with Raycast Target left ticked it swallows every click over its rectangle.\n\n" +
            "In a real project it is usually a full-screen panel that was faded out instead of disabled, or a " +
            "background image somebody stretched a little too far.",
            LabTheme.Body, LabTheme.InkMid).At(1020, LabUI.CardTop, W - 1076, 100);
    }

    void OnClicked()
    {
        _clicks++;
        Refresh();
    }

    void Refresh()
    {
        bool blocked = _blocker.gameObject.activeSelf;
        bool group   = _group.blocksRaycasts;
        bool inter   = _button.interactable;
        bool target  = _button.targetGraphic.raycastTarget;

        _blockChip.SetSelected(blocked);
        _groupChip.SetSelected(!group);
        _interactChip.SetSelected(!inter);
        _targetChip.SetSelected(!target);

        _groupChip.SetText(group ? "blocksRaycasts  =  true" : "blocksRaycasts  =  false");
        _interactChip.SetText(inter ? "interactable  =  true" : "interactable  =  false");
        _targetChip.SetText(target ? "raycastTarget  =  true" : "raycastTarget  =  false");

        _count.text = _clicks.ToString();
        bool alive = !blocked && group && inter && target;
        _count.color = alive ? LabTheme.Green : LabTheme.Red;

        _verdict.text =
            blocked ? LabTheme.Tag(LabTheme.Red) + "<b>An invisible image is on top.</b></color>\n\n" +
                      "The raycaster gathers everything under the pointer and gives the event to the topmost one. " +
                      "That is the blocker, so the button never hears about it. Nothing on screen changed."
          : !group  ? LabTheme.Tag(LabTheme.Amber) + "<b>A parent CanvasGroup has blocksRaycasts off.</b></color>\n\n" +
                      "This one is nastier because the culprit is not on the button at all - it is on an ancestor, " +
                      "often several levels up, added by whoever wrote the fade."
          : !inter  ? LabTheme.Tag(LabTheme.Violet) + "<b>The button is not interactable.</b></color>\n\n" +
                      "The only one of the four that is visible: the button goes to its disabled tint. Easy to spot, " +
                      "which is why it is rarely the answer."
          : !target ? LabTheme.Tag(LabTheme.Blue) + "<b>Raycast Target is off on the button's own image.</b></color>\n\n" +
                      "Usually the result of an optimisation pass that turned it off everywhere - the advice is " +
                      "sound, but it has to skip the things that are meant to be clicked."
                    : LabTheme.Tag(LabTheme.Green) + "<b>All five links intact.</b></color>\n\n" +
                      "Turn each switch on in turn and watch the counter stop. Three of the four leave the button " +
                      "looking completely normal.";
    }
}
