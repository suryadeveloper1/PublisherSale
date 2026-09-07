using UnityEngine;

/// <summary>Section 2 - the table, and the three things a pause has to handle itself.</summary>
public class Q46StopsPanel : LabPanel
{
    public override string TabName { get { return "What stops, what does not"; } }

    protected override void Build()
    {
        BuildTable();
        BuildChecklist();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "T", "At timeScale zero", 0, 0, W, 452);

        LabUI.Label(card, "h1", "THING",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 460, 18);
        LabUI.Label(card, "h2", "STOPS?", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(508, LabUI.CardTop, 180, 18);
        LabUI.Label(card, "h3", "WHY",    LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(708, LabUI.CardTop, W - 764, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, true,  "FixedUpdate, and all of physics",     "Physics runs on the game clock.");
        Row(card, 156, true,  "Time.deltaTime becomes 0",            "So anything moved by deltaTime stops without being asked to.");
        Row(card, 204, true,  "WaitForSeconds",                      "It counts game time. WaitForSecondsRealtime does not.");
        Row(card, 252, true,  "Animator on Normal update mode",      "The default mode is game time. Unscaled Time is the other option.");
        Row(card, 300, false, "Update itself",                       "It runs every frame regardless. Only deltaTime changed.");
        Row(card, 348, false, "Input, UI and buttons",               "Which is exactly why a pause menu can be clicked.");
        Row(card, 396, false, "Audio",                               "It runs on its own clock entirely, and has to be stopped by hand.");
    }

    void Row(Transform card, float y, bool stops, string what, string why)
    {
        Color c = stops ? LabTheme.Amber : LabTheme.Green;
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 30);
        LabUI.Label(card, "w", what, 18, LabTheme.Ink, TextAnchor.UpperLeft).At(46, y, 460, 30);
        LabUI.Label(card, "s", stops ? "stops" : "keeps running", 18, c,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(508, y, 200, 30);
        LabUI.Label(card, "y", why, 16, LabTheme.InkMid).At(708, y, W - 764, 30);
    }

    void BuildChecklist()
    {
        var card = LabUI.Card(Root, "C", "So a pause has to handle three things itself", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Item(card, 28, cw, LabTheme.Blue, "1", "UI animation",
             "If the menu fades in with an Animator, set its <b>Update Mode</b> to <b>Unscaled Time</b> - otherwise " +
             "the animation that is supposed to show the pause menu is itself paused.");
        Item(card, 28 + cw + 12f, cw, LabTheme.Violet, "2", "Coroutines",
             "Anything that has to keep counting while paused needs <b>WaitForSecondsRealtime</b>. Plain " +
             "WaitForSeconds will simply never finish.");
        Item(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Green, "3", "Audio",
             "<b>AudioListener.pause = true</b> stops everything - or pause only the gameplay mixer group, so menu " +
             "clicks still make a noise.");

        LabUI.Label(card, "code",
            "public void SetPaused(bool paused)\n" +
            "{\n" +
            "    Time.timeScale = paused ? 0f : 1f;\n" +
            "    AudioListener.pause = paused;\n" +
            "    pauseMenu.SetActive(paused);\n" +
            "    input.SwitchCurrentActionMap(paused ? \"UI\" : \"Gameplay\");\n" +
            "}",
            16, LabTheme.InkMid).At(28, 204, 900, 90);
    }

    void Item(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "I", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 120);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 22, c.A(0.5f), TextAnchor.UpperLeft, FontStyle.Bold).At(20, 18, 26, 28);
        LabUI.Label(box.transform, "h", name, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(48, 20, cw - 70, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Caption, LabTheme.InkMid).At(20, 52, cw - 40, 60);
    }
}
