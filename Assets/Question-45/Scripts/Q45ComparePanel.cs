using UnityEngine;

/// <summary>Section 2 - what actually changed, and what the code looks like now.</summary>
public class Q45ComparePanel : LabPanel
{
    public override string TabName { get { return "What actually changed"; } }

    protected override void Build()
    {
        BuildTable();
        BuildCode();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "The old system did one thing well: keyboard and mouse", 0, 0, W, 452);

        LabUI.Label(card, "h1", "",               LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 280, 18);
        LabUI.Label(card, "h2", "OLD INPUT MANAGER", LabTheme.Caption, LabTheme.Red, TextAnchor.UpperLeft, FontStyle.Bold).At(328,  LabUI.CardTop, 520, 18);
        LabUI.Label(card, "h3", "NEW INPUT SYSTEM", LabTheme.Caption, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold).At(868, LabUI.CardTop, W - 924, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, "What the code says",
            "if (Input.GetKey(KeyCode.W)) - the device name is in your code",
            "OnMove(InputValue v) - only the name of the job");
        Row(card, 176, "Controller support",
            "A separate if for every device, everywhere input is read",
            "One action, several bindings. Keyboard, gamepad and touch together");
        Row(card, 244, "Rebinding",
            "Build it yourself, and store it yourself",
            "Built in: PerformInteractiveRebinding");
        Row(card, 312, "Local multiplayer",
            "Very difficult - devices are global",
            "PlayerInputManager, and each player gets their own device");
        Row(card, 380, "How you read it",
            "Polling only - ask every frame",
            "Polling or callbacks, whichever suits the action");
    }

    void Row(Transform card, float y, string what, string oldWay, string newWay)
    {
        LabUI.Box(card, "d", LabTheme.Line).At(28, y + 2, 3, 46);
        LabUI.Label(card, "w", what,   18, LabTheme.Ink,    TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 280, 46);
        LabUI.Label(card, "o", oldWay, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(328, y, 520, 46);
        LabUI.Label(card, "n", newWay, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(868, y, W - 924, 46);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Two ways to write it, and when to pick which", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, cw, 176);
        LabUI.Box(a.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "k", "PLAYERINPUT, SEND MESSAGES  -  QUICKEST", LabTheme.Caption, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(a.transform, "c",
            "Vector2 move;\n\n" +
            "void OnMove(InputValue v) => move = v.Get<Vector2>();\n" +
            "void OnJump()             => jumpQueued = true;",
            16, LabTheme.InkMid).At(24, 46, cw - 48, 118);

        var b = LabUI.Round(card, "B", LabTheme.Surface2, LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 176);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "k", "GENERATED C# CLASS  -  SAFER AT SCALE", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 20, cw - 48, 18);
        LabUI.Label(b.transform, "c",
            "controls.Gameplay.Fire.performed += ctx => Shoot();\n\n" +
            "void OnEnable()  => controls.Gameplay.Enable();\n" +
            "void OnDisable() => controls.Gameplay.Disable();",
            16, LabTheme.InkMid).At(24, 46, cw - 48, 118);

        LabUI.Label(card, "f",
            "Forgetting the <b>Disable</b> in OnDisable is a common bug - the map stays live, so a destroyed object " +
            "keeps handling input. It is the OnEnable/OnDisable pair again, in a third place.",
            LabTheme.Body, LabTheme.InkMid).At(28, 258, W - 56, 44);
    }
}
