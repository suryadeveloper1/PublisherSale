using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 2 - the two bugs that arrive with the duplicate.
///
/// The broken reference is real: a live object holds a reference to one that
/// gets destroyed, and the exception on screen is the one Unity actually threw.
/// </summary>
public class Q11OtherBugsPanel : LabPanel
{
    public override string TabName { get { return "Two more bugs"; } }

    GameObject _sceneObject;
    Transform  _heldByManager;
    Text _refState, _refResult;

    protected override void Build()
    {
        BuildBrokenReference();
        BuildFamily();
        MakeScene();
    }

    void BuildBrokenReference()
    {
        var card = LabUI.Card(Root, "Ref", "Bug 2 - a reference that outlived the scene it pointed into", 0, 0, W, 380);
        LabUI.CardNote(card, "the exception below is the real one");

        LabUI.Label(card, "b",
            "The manager survives the scene change. The object it was holding onto does not. So the manager is " +
            "left with a reference that looks fine and is not, and it finds out at the worst possible moment.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 60);

        LabUI.Chip(card, "1.  Manager grabs the player", 28,  148, 340, 46, LabTheme.Blue,  MakeScene, 16).AsAction();
        LabUI.Chip(card, "2.  Change scene",             384, 148, 260, 46, LabTheme.Amber, ChangeScene, 16).AsAction();
        LabUI.Chip(card, "3.  Manager uses it",          660, 148, 260, 46, LabTheme.Red,   UseIt, 16).AsAction();

        _refState  = LabUI.Label(card, "s", "", 17, LabTheme.InkMid).At(28, 214, 890, 60);
        _refResult = LabUI.Label(card, "r", "", 17, LabTheme.Ink).At(28, 274, 890, 80);

        LabUI.Label(card, "fix",
            "<b>The fix is to turn the arrow round.</b>\n\n" +
            "A manager that outlives scenes should not hold references into them. Let the scene objects find the " +
            "manager when they wake up and register themselves, and let them unregister in OnDisable. Then a scene " +
            "change removes the reference as part of leaving, instead of leaving a dead one behind.",
            LabTheme.Small, LabTheme.InkMid).At(960, LabUI.CardTop, 804, 150);

        LabUI.Label(card, "fixcode",
            "<color=#FB7185>// manager reaching into the scene</color>\n" +
            "player = FindObjectOfType<Player>();\n\n" +
            "<color=#4ADE80>// scene object registering itself instead</color>\n" +
            "void OnEnable()  => GameManager.Instance.Register(this);\n" +
            "void OnDisable() => GameManager.Instance.Unregister(this);",
            LabTheme.Small, LabTheme.Ink).At(960, 230, 804, 130);
    }

    void BuildFamily()
    {
        var card = LabUI.Card(Root, "Family", "Bug 3 - it takes the whole family with it", 0, 404, W, 376);

        LabUI.Label(card, "b",
            "DontDestroyOnLoad moves the object to the root of its scene. If you call it on a child, Unity cannot " +
            "move the child on its own - so it moves the <b>topmost parent</b>, and everything under it comes along.\n\n" +
            "Call it on a manager sitting inside your Canvas and you have just kept the entire UI, permanently, " +
            "on top of every scene you load.\n\n" +
            "<b>Always put it on its own empty root object.</b> That is the whole fix.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 820, 180);

        float x = 960, cw = (W - 988f - 24f) / 2f;

        Tree(card, x, LabTheme.Red, "WHAT YOU MEANT",
             new[] { "Canvas", "   HUD", "      AudioManager  <- called it here" },
             new[] { LabTheme.InkDim, LabTheme.InkDim, LabTheme.Red }, cw);

        Tree(card, x + cw + 24f, LabTheme.Red, "WHAT UNITY KEPT",
             new[] { "Canvas          <- all of this", "   HUD", "      AudioManager" },
             new[] { LabTheme.Red, LabTheme.Red, LabTheme.Red }, cw);

        LabUI.Label(card, "good",
            "<color=#4ADE80><b>Do this instead</b></color>      a bare root object with nothing else on it:\n\n" +
            "Managers          <- DontDestroyOnLoad here\n" +
            "   AudioManager\n" +
            "   SaveManager",
            LabTheme.Small, LabTheme.Ink).At(960, 250, W - 988, 110);
    }

    void Tree(Transform card, float x, Color c, string title, string[] lines, Color[] tints, float cw)
    {
        LabUI.Label(card, "t", title, LabTheme.Caption, c, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(x, LabUI.CardTop, cw, 20);

        var box = LabUI.Round(card, "b", LabTheme.Surface2, 10).At(x, LabUI.CardTop + 26, cw, 130);
        for (int i = 0; i < lines.Length; i++)
            LabUI.Label(box.transform, "l", lines[i], 15, tints[i], TextAnchor.UpperLeft,
                        tints[i] == LabTheme.Red ? FontStyle.Bold : FontStyle.Normal)
                .At(18, 18 + i * 30, cw - 36, 26);
    }

    // =========================================================================
    void MakeScene()
    {
        if (_sceneObject != null) Object.Destroy(_sceneObject);
        _sceneObject = new GameObject("Player (lives in Level_1)");
        _sceneObject.transform.SetParent(Root, false);
        _heldByManager = _sceneObject.transform;   // the manager caches it

        _refState.text = LabTheme.Tag(LabTheme.Blue) +
            "The manager is holding a reference to the Player object in Level_1.</color>";
        _refResult.text = "<color=#97A6BE>Nothing has gone wrong yet. Now change the scene.</color>";
    }

    void ChangeScene()
    {
        if (_sceneObject != null) Object.Destroy(_sceneObject);
        _sceneObject = null;

        _refState.text = LabTheme.Tag(LabTheme.Amber) +
            "Level_1 is gone. The manager survived, and it is still holding that reference.</color>";
        _refResult.text = "<color=#97A6BE>Now ask the manager to use it.</color>";
    }

    void UseIt()
    {
        string line;
        try
        {
            // Deliberately not checking for null first - that is the bug.
            string n = _heldByManager.name;
            line = LabTheme.Tag(LabTheme.Green) + "Worked. name = \"" + n + "\"</color>";
        }
        catch (System.Exception e)
        {
            line = LabTheme.Tag(LabTheme.Red) + "<b>" + e.GetType().Name + "</b></color>\n" +
                   "<color=#97A6BE>The object it points to was destroyed with the scene. This is the crash, and it " +
                   "happens a long way from the line that caused it.</color>";
        }
        _refResult.text = line;
    }

    public override void OnShow() { MakeScene(); }
}
