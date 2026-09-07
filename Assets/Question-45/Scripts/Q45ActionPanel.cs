using System.Text;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Section 1 - the layer the new system adds, and a live read of the devices
/// actually attached to this machine.
/// </summary>
public class Q45ActionPanel : LabPanel
{
    public override string TabName { get { return "The Action layer"; } }

    Text _devices, _move, _moveSource, _verdict;
    Image _moveDot;

    protected override void Build()
    {
        BuildDiagram();
        BuildLive();
    }

    void BuildDiagram()
    {
        var card = LabUI.Card(Root, "D", "One layer, and it is the whole idea", 0, 0, W, 336);

        string[] devs = { "Keyboard  WASD", "Gamepad  left stick", "Touch  on-screen stick" };
        Color[] cols = { LabTheme.Blue, LabTheme.Amber, LabTheme.Violet };

        for (int i = 0; i < 3; i++)
        {
            var box = LabUI.Round(card, "D" + i, LabTheme.Surface2, LabUI.CardRadius)
                .At(28, LabUI.CardTop + i * 68f, 340, 56);
            LabUI.Box(box.transform, "acc", cols[i]).At(0, 0, 4, 56);
            LabUI.Label(box.transform, "t", devs[i], 17, cols[i], TextAnchor.MiddleLeft, FontStyle.Bold).At(20, 0, 300, 56);
            LabUI.Box(card, "w", LabTheme.Line).At(378, LabUI.CardTop + i * 68f + 27f, 90, 2);
        }

        var act = LabUI.Round(card, "A", LabTheme.Cyan.A(0.14f), LabUI.CardRadius).At(478, LabUI.CardTop + 34f, 300, 124);
        LabUI.Box(act.transform, "acc", LabTheme.Cyan).At(0, 0, 300, 3);
        LabUI.Label(act.transform, "n", "Action:  \"Move\"", 22, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 26, 252, 30);
        LabUI.Label(act.transform, "b", "gives you a Vector2, and never mentions a device",
                    LabTheme.Small, LabTheme.InkMid).At(24, 62, 252, 50);

        LabUI.Box(card, "w2", LabTheme.Line).At(788, LabUI.CardTop + 94f, 90, 2);

        var code = LabUI.Round(card, "C", LabTheme.Surface2, LabUI.CardRadius).At(888, LabUI.CardTop + 34f, 420, 124);
        LabUI.Box(code.transform, "acc", LabTheme.Green).At(0, 0, 420, 3);
        LabUI.Label(code.transform, "n", "Your PlayerController", 20, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 372, 28);
        LabUI.Label(code.transform, "c", "void OnMove(InputValue v)\n    => move = v.Get<Vector2>();",
                    16, LabTheme.InkMid).At(24, 58, 372, 54);

        LabUI.Label(card, "b",
            "<b>Three words to remember.</b>\n\n" +
            "<b>Action Map</b> - all the actions for one situation. Gameplay and UI are two maps, and opening a menu " +
            "switches between them, which is why shooting stops.\n\n" +
            "<b>Action</b> - one job. Move, Jump, Fire.\n\n" +
            "<b>Binding</b> - one real button or stick attached to an action. An action can have many, and that is " +
            "the entire answer to controller support.",
            LabTheme.Body, LabTheme.InkMid).At(1348, LabUI.CardTop, W - 1404, 250);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And this machine, right now", 0, 360, W, 420);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "dk", "DEVICES THE INPUT SYSTEM CAN SEE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 600, 18);
        _devices = LabUI.Label(card, "d", "", 18, LabTheme.Ink).At(28, LabUI.CardTop + 24f, 600, 230);

        LabUI.Label(card, "mk", "THE \"MOVE\" ACTION, COMPOSED LIVE", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(680, LabUI.CardTop, 400, 18);
        _move = LabUI.Label(card, "m", "(0.00, 0.00)", 40, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(680, LabUI.CardTop + 22f, 400, 56);
        _moveSource = LabUI.Label(card, "ms", "", LabTheme.Small, LabTheme.InkDim).At(680, LabUI.CardTop + 82f, 400, 24);

        // a little stick visualiser
        var pad = LabUI.Round(card, "P", LabTheme.Bg, LabUI.CardRadius).At(680, LabUI.CardTop + 116f, 180, 180);
        LabUI.Box(pad.transform, "hx", LabTheme.Line).At(0, 89, 180, 2);
        LabUI.Box(pad.transform, "vx", LabTheme.Line).At(89, 0, 2, 180);
        _moveDot = LabUI.Round(pad.transform, "dot", LabTheme.Cyan, 8).At(82, 82, 16, 16);

        LabUI.Label(card, "note",
            "Press <b>W A S D</b> or the arrow keys, or move a gamepad stick if one is plugged in. The vector above " +
            "is composed from whichever device is talking - and nothing in this panel asks which one it was.",
            LabTheme.Body, LabTheme.InkMid).At(900, LabUI.CardTop + 116f, W - 956, 90);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(900, LabUI.CardTop + 216f, W - 956, 120);
    }

    public override void Tick()
    {
#if ENABLE_INPUT_SYSTEM
        var sb = new StringBuilder();
        var devs = InputSystem.devices;
        for (int i = 0; i < devs.Count && i < 8; i++)
            sb.Append("- ").Append(devs[i].displayName).Append("   (").Append(devs[i].GetType().Name).Append(")\n");
        if (devs.Count == 0) sb.Append("(none reported)");
        _devices.text = sb.ToString();

        Vector2 move = Vector2.zero;
        string source = "nothing";

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  move.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  move.y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    move.y += 1f;
            if (move.sqrMagnitude > 0f) source = "keyboard";
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 stick = gp.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.02f) { move = stick; source = "gamepad left stick"; }
        }

        move = Vector2.ClampMagnitude(move, 1f);
        _move.text = "(" + move.x.ToString("0.00") + ", " + move.y.ToString("0.00") + ")";
        _moveSource.text = "coming from: " + source;
        _moveDot.At(82 + move.x * 78f, 82 - move.y * 78f, 16, 16);
        _moveDot.color = move.sqrMagnitude > 0.01f ? LabTheme.Cyan : LabTheme.InkDim;

        _verdict.text = gp != null
            ? LabTheme.Tag(LabTheme.Green) + "<b>A gamepad is attached.</b></color>  Move the stick, then use the " +
              "keys. The same vector, from two devices, and the code above would not change by a character."
            : "No gamepad is attached right now. Plug one in while this is running - the Input System hot-plugs, so " +
              "it will appear in the list above without a restart, and the same action will start reading from it.";
#else
        _devices.text = "This project is not using the Input System package.";
#endif
    }
}
