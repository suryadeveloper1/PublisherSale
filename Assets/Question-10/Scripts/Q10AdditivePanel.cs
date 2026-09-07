using UnityEngine;

/// <summary>Section 3 - the rules that change once you load additively.</summary>
public class Q10AdditivePanel : LabPanel
{
    public override string TabName { get { return "Additive rules"; } }

    protected override void Build()
    {
        BuildTable();
        BuildAsync();
        BuildInterview();
    }

    void BuildTable()
    {
        var card = LabUI.Card(Root, "Table", "What changes once more than one scene is loaded", 0, 0, W, 330);

        LabUI.Label(card, "h1", "THE JOB", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 460, 20);
        LabUI.Label(card, "h2", "HOW IT WORKS IN ADDITIVE", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(520, LabUI.CardTop, 1244, 20);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 106, LabTheme.Amber,  "Removing a scene",
            "UnloadSceneAsync(scene), then Resources.UnloadUnusedAssets() - the second call is where memory really drops.");
        Row(card, 154, LabTheme.Blue,   "Where a new object lands",
            "In whichever scene is active. SceneManager.SetActiveScene() decides that, and it is not automatic.");
        Row(card, 202, LabTheme.Violet, "Lighting and skybox",
            "Taken from the active scene, which is another reason to make the level the active one after loading it.");
        Row(card, 250, LabTheme.Green,  "Finding objects",
            "scene.GetRootGameObjects() on the scene you mean, rather than a Find across everything that is loaded.");
    }

    void Row(Transform card, float y, Color c, string job, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 4, 4, 22);
        LabUI.Label(card, "j", job, 18, c,              TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 470, 26);
        LabUI.Label(card, "h", how, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(520, y, 1244, 26);
    }

    void BuildAsync()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Async", "Async does not mean a background thread", 0, 354, cw, 426);

        LabUI.Label(card, "b",
            "LoadSceneAsync will not keep your game perfectly smooth, and saying so in an interview lands well.\n\n" +
            "Reading the files off disk and decompressing them does happen off the main thread. But <b>building the " +
            "objects, running their Awake and warming up shaders happens on the main thread</b>, like everything " +
            "else. So a hitch during loading is normal, not a sign you did it wrong.\n\n" +
            "The practical consequence: keep the loading screen cheap. A heavy animated background on a loading " +
            "screen is competing with the thing it is meant to be hiding. A simple spinner is the right call.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 230);

        LabUI.Hairline(card, 28, 316, cw - 56);
        LabUI.Label(card, "q",
            "<b>\"I unloaded the scene and memory did not go down. Why?\"</b>\n\n" +
            "The GameObjects went, but their assets - textures, meshes, audio - are still resident. They are " +
            "released by Resources.UnloadUnusedAssets(), which a Single load calls for you and an additive unload " +
            "does not. And if a static field or a surviving manager still holds a reference to one, it will never " +
            "be released at all. That one is a real leak.",
            LabTheme.Small, LabTheme.InkMid).At(28, 332, cw - 56, 110);
    }

    void BuildInterview()
    {
        float cw = (W - 24f) / 2f;
        var card = LabUI.Card(Root, "Iv", "Say this in an interview", cw + 24f, 354, cw, 426);

        LabUI.Label(card, "t",
            "\"Single destroys every object in the loaded scenes and brings the new one up on its own. Additive " +
            "loads on top and destroys nothing.\n\n" +
            "On anything sizeable I go additive: a Bootstrap scene with the managers and audio that stays loaded, " +
            "a UI scene, and levels arriving and leaving on top. That removes the need for DontDestroyOnLoad " +
            "entirely.\n\n" +
            "For a loading bar I use LoadSceneAsync with allowSceneActivation false. progress stops at 0.9, so I " +
            "divide by 0.9 to get a real 0 to 1, hold the bar at 100% for a moment, then allow activation.\n\n" +
            "And I keep in mind that async is not a full background thread - activation runs on the main thread, so " +
            "a small hitch at the end is expected.\"",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 320);
    }
}
