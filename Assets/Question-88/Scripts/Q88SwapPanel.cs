using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the interface, with the implementation on a switch, and what
/// Unity already provides read from this machine.
/// </summary>
public class Q88SwapPanel : LabPanel
{
    public override string TabName { get { return "One interface, three answers"; } }

    static readonly IQ88Device[] Options =
    {
        new Q88Fake(), new Q88UnityDevice(), new Q88AndroidShape(), new Q88IosShape(),
    };

    readonly LabChip[] _chips = new LabChip[4];
    Text _out, _already;
    int _pick;

    protected override void Build()
    {
        BuildSwap();
        BuildAlready();
        Refresh();
    }

    void BuildSwap()
    {
        var card = LabUI.Card(Root, "S", "The game calls IDevice. Only one line decides what that is.", 0, 0, W, 428);
        LabUI.CardNote(card, "compiled choice: " + Q88Device.CompiledName);

        for (int i = 0; i < Options.Length; i++)
        {
            int k = i;
            _chips[i] = LabUI.Chip(card, Options[i].Name, 28 + i * 250f, 84, 238, 46,
                                   i == 0 ? LabTheme.Green : LabTheme.Blue,
                                   () => { _pick = k; Q88Device.Current = Options[k]; Refresh(); }, 17);
        }

        var box = LabUI.Round(card, "O", LabTheme.Bg, LabUI.CardRadius).At(28, 148, 1000, 220);
        LabUI.Label(box.transform, "k", "WHAT THE GAME GETS BACK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 952, 18);
        _out = LabUI.Label(box.transform, "v", "", 17, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 952, 150);

        LabUI.Label(card, "b",
            "<b>Nothing else in the project changes when you press these.</b>  The calling code is identical for " +
            "every one of them, which is the entire property being bought.\n\n" +
            "<b>The alternative is #if UNITY_ANDROID scattered through the game</b>, and it has two costs that are " +
            "easy to underrate: none of that code can run in the editor, so none of it can be tested until you make " +
            "a build - and adding a platform means finding every one of those blocks.\n\n" +
            "With the interface, the editor runs the whole game against a fake that returns sensible values, and a " +
            "new platform is one new class.",
            LabTheme.Body, LabTheme.InkMid).At(1060, 84, W - 1116, 300);
    }

    void Refresh()
    {
        for (int i = 0; i < _chips.Length; i++) _chips[i].SetSelected(i == _pick);

        var d = Options[_pick];
        float b = d.Battery();

        _out.text =
            "Device.I.Name\n" +
            "   " + d.Name + "\n\n" +
            "Device.I.Battery()\n" +
            "   " + (b < 0f ? "-1  (this platform does not report it)" : b.ToString("0.00")) + "\n\n" +
            "Device.I.Share(\"I beat level 4\")\n" +
            "   " + d.Share("I beat level 4") + "\n\n" +
            "Device.I.CanVibrate()\n" +
            "   " + d.CanVibrate();
    }

    void BuildAlready()
    {
        var card = LabUI.Card(Root, "A", "And check what Unity already gives you before writing anything",
                              0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        var box = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, 700, 220);
        LabUI.Box(box.transform, "acc", LabTheme.Cyan).At(0, 0, 700, 3);
        LabUI.Label(box.transform, "k", "READ FROM THIS MACHINE, RIGHT NOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 652, 18);

        _already = LabUI.Label(box.transform, "v",
            "SystemInfo.batteryLevel     " +
                (SystemInfo.batteryLevel < 0f ? "-1  (not reported here)" : SystemInfo.batteryLevel.ToString("0.00")) + "\n" +
            "SystemInfo.batteryStatus    " + SystemInfo.batteryStatus + "\n" +
            "SystemInfo.supportsVibration " + SystemInfo.supportsVibration + "\n" +
            "Application.platform        " + Application.platform + "\n" +
            "Application.OpenURL         exists - opens a link without any plugin\n" +
            "Handheld.Vibrate            exists - one call, no plugin",
            16, LabTheme.Ink, TextAnchor.UpperLeft).At(24, 56, 652, 150);

        LabUI.Label(card, "b",
            "<b>Half of this question is already answered by Unity.</b>  <b>SystemInfo.batteryLevel</b> is the " +
            "battery half, with no plugin at all - it returns -1 on a platform that does not report it, which is " +
            "what you can see above on a desktop.\n\n" +
            "The share sheet genuinely does need native code, or a maintained package. But saying <b>\"first I " +
            "check whether Unity or a maintained package already does this\"</b> reads as better judgement than " +
            "reaching straight for a plugin - and it is also what you would actually do.\n\n" +
            "Mobile Notifications, OpenURL and Handheld.Vibrate cover a surprising amount of what people write " +
            "plugins for.",
            LabTheme.Body, LabTheme.InkMid).At(760, LabUI.CardTop, W - 816, 240);
    }
}
