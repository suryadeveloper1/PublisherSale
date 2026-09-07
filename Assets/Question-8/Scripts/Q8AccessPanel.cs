using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - both look identical in the Inspector. The difference is who else
/// is allowed to write to them.
/// </summary>
public class Q8AccessPanel : LabPanel
{
    public override string TabName { get { return "Who can change it"; } }

    static readonly string[] Callers = { "EnemyAI.cs", "PowerUp.cs", "CheatMenu.cs" };
    static readonly float[]  Writes  = { 99f, 0f, 1000f };

    float _publicSpeed = 5f;
    Text _publicValue, _privateValue, _log, _error;
    readonly List<string> _history = new List<string>();
    float _errorFade;

    protected override void Build()
    {
        var card = LabUI.Card(Root, "Access", "The same field, declared two ways", 0, 0, W, 470);
        LabUI.CardNote(card, "both show up in the Inspector - that part is identical");

        float cw = (W - 24f) / 2f;

        BuildSide(card, 0, cw, LabTheme.Red, "public float speed = 5f;",
                  "Shows in the Inspector. And every script in the project can write to it.", true);
        BuildSide(card, cw + 24f, cw, LabTheme.Green, "[SerializeField] private float speed = 5f;",
                  "Shows in the Inspector. Nothing outside this class can touch it.", false);

        BuildWhy();
        Refresh();
    }

    void BuildSide(Transform card, float x, float cw, Color c, string decl, string sub, bool isPublic)
    {
        LabUI.Label(card, "d", decl, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(x, LabUI.CardTop, cw, 26);
        LabUI.Label(card, "s", sub, LabTheme.Caption, LabTheme.InkDim).At(x, LabUI.CardTop + 28, cw, 20);

        // a small mock Inspector row, identical on both sides
        var insp = LabUI.Round(card, "insp", LabTheme.Surface2, 10).At(x, 126, cw, 62);
        LabUI.Label(insp.transform, "l", "Speed", 17, LabTheme.InkMid, TextAnchor.MiddleLeft).At(18, 0, 200, 62);
        var val = LabUI.Label(insp.transform, "v", "", 22, LabTheme.Ink, TextAnchor.MiddleRight, FontStyle.Bold)
            .At(cw - 238, 0, 220, 62);

        if (isPublic) _publicValue = val; else _privateValue = val;

        LabUI.Label(card, "wl", "OTHER SCRIPTS TRYING TO WRITE TO IT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(x, 204, cw, 20);

        for (int i = 0; i < Callers.Length; i++)
        {
            int idx = i;
            float y = 230 + i * 52;
            string label = Callers[i] + "   speed = " + Writes[i].ToString("0");
            var chip = LabUI.Chip(card, label, x, y, cw, 44, isPublic ? LabTheme.Red : LabTheme.InkDim,
                                  isPublic ? (UnityEngine.Events.UnityAction)(() => Write(idx))
                                           : (UnityEngine.Events.UnityAction)ShowError, 16);
            chip.AsAction();
        }

        if (isPublic)
        {
            LabUI.Label(card, "lh", "WHO CHANGED IT", LabTheme.Caption, LabTheme.InkDim,
                        TextAnchor.UpperLeft, FontStyle.Bold).At(x, 392, cw, 20);
            _log = LabUI.Label(card, "lg", "", LabTheme.Small, LabTheme.InkMid).At(x, 414, cw, 44);
        }
        else
        {
            _error = LabUI.Label(card, "er", "", LabTheme.Small, LabTheme.Red).At(x, 392, cw, 66);
        }
    }

    void BuildWhy()
    {
        var card = LabUI.Card(Root, "Why", "What a public field actually costs you", 0, 494, W, 286);

        LabUI.Label(card, "body",
            "Both declarations look the same in the Inspector, so it is easy to read this as a style argument. " +
            "It is not. <b>public</b> hands every script in the project permission to write to your field.\n\n" +
            "The cost shows up the day the value is wrong. With a private field there is exactly one file to read. " +
            "With a public one, the answer could be anywhere, and nothing in the code tells you where to look.\n\n" +
            "It also locks you in. The moment you want to clamp the value, or fire an event when it changes, a " +
            "public field gives you nowhere to put that.",
            LabTheme.Body, LabTheme.InkMid).At(LabUI.CardPad, LabUI.CardTop, 900, 190);

        LabUI.Label(card, "code",
            "[SerializeField] private float speed = 5f;\n\n" +
            "<color=#97A6BE>// let the outside read it, never write it</color>\n" +
            "public float Speed => speed;\n\n" +
            "<color=#97A6BE>// or open one deliberate door, with rules attached</color>\n" +
            "public void ApplySlow(float factor)\n" +
            "{\n" +
            "    speed = Mathf.Max(1f, speed * factor);\n" +
            "}",
            LabTheme.Small, LabTheme.Ink).At(960, LabUI.CardTop, 804, 190);
    }

    // =========================================================================
    void Write(int i)
    {
        _publicSpeed = Writes[i];
        _history.Insert(0, LabTheme.Tag(LabTheme.Red) + Callers[i] + "</color> set it to " + Writes[i].ToString("0"));
        while (_history.Count > 2) _history.RemoveAt(_history.Count - 1);
        Refresh();
    }

    void ShowError() { _errorFade = 4f; }

    public override void OnShow()
    {
        _publicSpeed = 5f;
        _history.Clear();
        _errorFade = 0f;
        Refresh();
    }

    public override void Tick()
    {
        if (_errorFade > 0f)
        {
            _errorFade -= Time.unscaledDeltaTime;
            _error.text = "error CS0122:  'Player.speed' is inaccessible due to its protection level\n\n" +
                          "<color=#97A6BE>It does not compile. The bug never gets written.</color>";
        }
        else
        {
            _error.text = "<color=#97A6BE>Try one. None of them compile.</color>";
        }
    }

    void Refresh()
    {
        _publicValue.text = _publicSpeed.ToString("0");
        _publicValue.color = Mathf.Approximately(_publicSpeed, 5f) ? LabTheme.Ink : LabTheme.Red;
        _privateValue.text = "5";
        _privateValue.color = LabTheme.Green;

        _log.text = _history.Count == 0
            ? "<color=#97A6BE>Nobody yet. Press one of the buttons.</color>"
            : string.Join("\n", _history.ToArray());
    }
}
