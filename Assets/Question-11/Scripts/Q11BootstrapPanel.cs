using UnityEngine;

/// <summary>Section 3 - the arrangement that removes the need for any of it.</summary>
public class Q11BootstrapPanel : LabPanel
{
    public override string TabName { get { return "The better road"; } }

    protected override void Build()
    {
        BuildDiagram();
        BuildInterview();
    }

    void BuildDiagram()
    {
        var card = LabUI.Card(Root, "Boot", "The Bootstrap scene", 0, 0, W, 430);
        LabUI.CardNote(card, "how most studios avoid the question entirely");

        float cw = (W - 24f) / 2f;

        LabUI.Label(card, "t1", "WITH DontDestroyOnLoad", LabTheme.Caption, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, cw - 56, 20);
        var a = LabUI.Round(card, "a", LabTheme.Red.A(0.10f), 12).At(28, 96, cw - 56, 150);
        LabUI.Label(a.transform, "l",
            "Menu scene     ->  makes a manager, marks it undestroyable\n" +
            "Game scene     ->  the manager comes along\n" +
            "Menu again     ->  the scene makes a second one\n\n" +
            "Now: duplicates, dead references, and a manager that\n" +
            "dragged half a Canvas with it.",
            LabTheme.Small, LabTheme.InkMid).At(20, 18, cw - 96, 120);

        LabUI.Label(card, "t2", "WITH A BOOTSTRAP SCENE", LabTheme.Caption, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28 + cw, LabUI.CardTop, cw - 56, 20);
        var b = LabUI.Round(card, "b", LabTheme.Green.A(0.10f), 12).At(28 + cw, 96, cw - 56, 150);
        LabUI.Label(b.transform, "l",
            "Bootstrap      ->  loaded once, never unloaded\n" +
            "                    holds every manager and the audio\n" +
            "Menu, Level_1, Level_2  ->  loaded additively on top,\n" +
            "                    unloaded when you are done with them\n\n" +
            "The manager is never created twice, because nothing\n" +
            "ever reloads the scene it lives in.",
            LabTheme.Small, LabTheme.InkMid).At(20, 18, cw - 96, 120);

        LabUI.Label(card, "note",
            "The game always starts from Bootstrap. In the editor that is one line in a startup script, or the " +
            "habit of pressing Play from that scene. The managers are ordinary objects in an ordinary scene - " +
            "there is nothing special to reason about, no static instance to guard, and no lifetime rules to " +
            "remember. The duplicate bug is not fixed here so much as made impossible.",
            LabTheme.Body, LabTheme.InkMid).At(28, 274, W - 56, 130);
    }

    void BuildInterview()
    {
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", 0, 454, W, 326);

        LabUI.Label(card, "t",
            "\"DontDestroyOnLoad brings three problems with it.\n\n" +
            "<b>One:</b> if the manager also sits in a scene you return to, you end up with a duplicate - so in " +
            "Awake I check whether an instance already exists, destroy the new one and return.\n\n" +
            "<b>Two:</b> the surviving manager ends up holding references to objects from a scene that has been " +
            "unloaded, so they are destroyed and it crashes later. I keep the reference the other way round - scene " +
            "objects register with the manager and unregister when they go.\n\n" +
            "<b>Three:</b> it moves the object to the scene root, so calling it on a child drags the whole parent " +
            "along. I always put it on its own empty root object.\n\n" +
            "What I actually prefer is a Bootstrap scene holding the managers, with levels loaded additively on " +
            "top. Then DontDestroyOnLoad never comes up at all.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 1100, 240);

        LabUI.Label(card, "sum",
            "<b>The three fixes, short</b>\n\n" +
            "1.  Guard Awake, and do not forget the return.\n" +
            "2.  Never let a surviving object hold a scene reference.\n" +
            "3.  Put it on its own empty root object.\n" +
            "4.  Or use a Bootstrap scene and skip all three.",
            LabTheme.Small, LabTheme.InkMid).At(1180, LabUI.CardTop, 584, 240);
    }
}
