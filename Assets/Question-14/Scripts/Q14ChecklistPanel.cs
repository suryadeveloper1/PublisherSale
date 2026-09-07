using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the checklist, as something you can break and repair.
///
/// Eight conditions. All eight have to hold or nothing fires, and the panel
/// names the first one that is wrong - in the order you should check them.
/// </summary>
public class Q14ChecklistPanel : LabPanel
{
    public override string TabName { get { return "The checklist"; } }

    static readonly string[] Ok =
    {
        "Both objects have a Collider",
        "At least one of them has a Rigidbody",
        "isTrigger is ticked on one of the colliders",
        "The script is on the object that has the collider",
        "Both layers are ticked in the Layer Collision Matrix",
        "The method signature is exactly right",
        "The object is active and the script is enabled",
        "It is not moving fast enough to pass straight through",
    };
    static readonly string[] Broken =
    {
        "One of them has no Collider at all",
        "Neither one has a Rigidbody",
        "isTrigger is off - you will get OnCollisionEnter instead",
        "Collider on the child, script on the parent",
        "Those two layers are unticked in Project Settings > Physics",
        "OnTriggerEnter(Collider other) is misspelt - Unity says nothing",
        "The GameObject is inactive, or the script is unchecked",
        "It crosses the collider inside one physics step (see Q15)",
    };

    const int N = 8;
    readonly bool[] _good = new bool[N];
    readonly LabChip[] _chips = new LabChip[N];
    readonly Text[] _rowText = new Text[N];

    Image _verdictBox;
    Text  _verdict, _detail;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Chk", "Eight things, in the order you should check them", 0, 0, W, 470);
        LabUI.CardNote(card, "click a row to break it or fix it");

        for (int i = 0; i < N; i++)
        {
            int idx = i;
            float y = LabUI.CardTop + i * 44;
            var chip = LabUI.Chip(card, "", 28, y, 1140, 38, LabTheme.Green, () => Toggle(idx));
            chip.Label.gameObject.SetActive(false);
            _chips[i] = chip;

            LabUI.Label(chip.Root, "n", (i + 1).ToString(), 15, LabTheme.InkDim,
                        TextAnchor.MiddleLeft, FontStyle.Bold).At(14, 0, 30, 38);
            _rowText[i] = LabUI.Label(chip.Root, "t", "", 16, LabTheme.Ink,
                                      TextAnchor.MiddleLeft).At(46, 0, 1080, 38);
        }

        _verdictBox = LabUI.Round(card, "v", LabTheme.Surface2, 12).At(1196, LabUI.CardTop, 568, 200);
        LabUI.Label(_verdictBox.transform, "k", "DOES OnTriggerEnter FIRE?", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, 500, 20);
        _verdict = LabUI.Label(_verdictBox.transform, "vv", "", 34, LabTheme.Ink,
                               TextAnchor.UpperLeft, FontStyle.Bold).At(24, 46, 520, 44);
        _detail = LabUI.Label(_verdictBox.transform, "d", "", LabTheme.Small, LabTheme.InkMid)
            .At(24, 96, 520, 90);

        LabUI.Chip(card, "Break a few at random", 1196, 300, 320, 44, LabTheme.Red, BreakSome, 16).AsAction();
        LabUI.Chip(card, "Fix everything", 1196, 352, 320, 44, LabTheme.Green, FixAll, 16).AsAction();

        BuildNote();
        FixAll();
    }

    void BuildNote()
    {
        var card = LabUI.Card(Root, "Note", "Why this order", 0, 494, W, 286);

        LabUI.Label(card, "b",
            "The order is not arbitrary. It goes from the thing that is wrong most often to the thing that is " +
            "wrong least often, and from what you can see in the Inspector to what you have to go looking for.\n\n" +
            "Numbers 1 and 2 are the same rule stated twice, and between them they cause most of these bugs: " +
            "<b>nothing is checked unless something can move.</b> Two static colliders are invisible to each other.\n\n" +
            "Number 4 catches people who put the collider on a child model and the script on the parent. Number 6 " +
            "is the cruel one: a misspelt callback compiles perfectly and simply never runs.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "iv",
            "<b>In an interview, say it as a list:</b>  \"Colliders on both. A Rigidbody on at least one, because " +
            "two static colliders are never tested. isTrigger if I want a trigger. The script on the object that " +
            "actually has the collider - people often put the collider on a child. Then the Layer Collision Matrix. " +
            "Then the signature, because with a 2D collider you need OnTriggerEnter2D and the 3D one will compile " +
            "and never fire. Then whether the object is even active. And last, whether it is moving fast enough to " +
            "tunnel through.\"",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 200);
    }

    // =========================================================================
    void Toggle(int i) { _good[i] = !_good[i]; Refresh(); }

    void FixAll()   { for (int i = 0; i < N; i++) _good[i] = true;  Refresh(); }

    void BreakSome()
    {
        for (int i = 0; i < N; i++) _good[i] = true;
        int a = Random.Range(0, N);
        int b = Random.Range(0, N);
        _good[a] = false;
        _good[b] = false;
        Refresh();
    }

    public override void OnShow() { FixAll(); }

    void Refresh()
    {
        int firstBad = -1;
        for (int i = 0; i < N; i++)
        {
            _rowText[i].text = _good[i] ? Ok[i] : Broken[i];
            _rowText[i].color = _good[i] ? LabTheme.Ink : LabTheme.Red;
            _chips[i].Bg.color = _good[i] ? LabTheme.Green.A(0.12f) : LabTheme.Red.A(0.14f);
            if (!_good[i] && firstBad < 0) firstBad = i;
        }

        bool all = firstBad < 0;
        _verdictBox.color = all ? LabTheme.Green.A(0.12f) : LabTheme.Red.A(0.12f);
        _verdict.text = all ? "Yes" : "No";
        _verdict.color = all ? LabTheme.Green : LabTheme.Red;

        _detail.text = all
            ? "All eight hold, so the callback runs. Break one and see which."
            : "The first thing to fix is <b>number " + (firstBad + 1) + "</b>:\n" +
              LabTheme.Tag(LabTheme.Red) + Broken[firstBad] + "</color>";
    }
}
