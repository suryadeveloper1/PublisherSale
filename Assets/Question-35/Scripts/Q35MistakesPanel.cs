using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the four mistakes, with the state-reset one demonstrated on a
/// real object so the drift is visible.
/// </summary>
public class Q35MistakesPanel : LabPanel
{
    public override string TabName { get { return "Four mistakes"; } }

    GameObject _host;
    Q35Bullet  _bullet;
    bool _reset = true;
    int  _uses;
    LabChip _resetChip;
    Text _state, _stateNote;

    protected override void Build()
    {
        BuildLive();
        BuildOthers();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "Mistake one, on a real object", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "n", "Not resetting state", 24, LabTheme.Red,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 500, 32);
        LabUI.Label(card, "b",
            "A bullet comes back from the pool carrying last flight's velocity, its leftover lifetime and its used-up " +
            "pierce count.\n\n" +
            "And the reason it is so easy to miss: <b>Awake does not run again.</b>  All the setup you wrote once, " +
            "in the callback the engine used to call for you, is now your job on every Get.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 40f, 620, 140);

        LabUI.Chip(card, "Take one from the pool", 28, LabUI.CardTop + 190f, 260, 46, LabTheme.Blue, Take).AsAction();
        _resetChip = LabUI.Chip(card, "Call ResetState on Get", 304, LabUI.CardTop + 190f, 260, 46, LabTheme.Green,
                                () => { _reset = !_reset; Refresh(); }, 15);

        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(700, LabUI.CardTop, 520, 200);
        LabUI.Label(box.transform, "k", "THE BULLET, AS HANDED OUT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 472, 18);
        _state = LabUI.Label(box.transform, "v", "-", 22, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(24, 52, 472, 120);

        _stateNote = LabUI.Label(card, "sn", "", LabTheme.Body, LabTheme.InkMid)
            .At(1248, LabUI.CardTop, W - 1304, 240);
    }

    void BuildOthers()
    {
        var card = LabUI.Card(Root, "O", "And three more, all of them first-pool classics", 0, 360, W, 420);

        float cw = (W - 56f - 24f) / 3f;

        Mistake(card, 28, cw, LabTheme.Amber, "2", "Released twice",
            "The bullet hit a wall and its timer expired, and both called Release.",
            "Now the same object sits in the pool twice, and two different things will be handed it at once. One " +
            "bullet, in two places, doing two jobs.",
            "Keep an isInPool flag and check it first - or use ObjectPool's collectionCheck, which throws instead of " +
            "corrupting quietly.");

        Mistake(card, 28 + cw + 12f, cw, LabTheme.Violet, "3", "Subscribed but never unsubscribed",
            "OnEnable adds a listener; OnDisable does not remove it.",
            "Reuse a hundred times and you have a hundred subscriptions on one object. The event fires once and the " +
            "handler runs a hundred times.",
            "The matched pair from question one - and pooling is where it bites hardest, because the same object is " +
            "enabled again and again.");

        Mistake(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "4", "No answer for an empty pool",
            "Fifty bullets in the pool, and the player is holding the trigger.",
            "Grow it, and memory climbs exactly when the game is busiest. Recycle the oldest, and a bullet " +
            "disappears mid-flight.",
            "Both are legitimate. Not having decided is not - and saying which you chose, and why, is what makes " +
            "this a senior answer.");

        LabUI.Label(card, "f",
            "All four come from the same root: a pooled object has a lifetime you now own, rather than one the " +
            "engine manages. Everything Unity used to do for you at creation and destruction is now yours to do on " +
            "Get and Release.",
            LabTheme.Body, LabTheme.InkMid).At(28, 356, W - 56, 50);
    }

    void Mistake(Transform card, float x, float cw, Color c, string num, string name, string what, string why, string fix)
    {
        var box = LabUI.Round(card, "M", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 268);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 28, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 32, 36);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(56, 22, cw - 78, 50);
        LabUI.Label(box.transform, "w", what, LabTheme.Small, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Italic)
            .At(22, 78, cw - 44, 44);
        LabUI.Label(box.transform, "y", why, LabTheme.Small, LabTheme.InkMid).At(22, 126, cw - 44, 74);
        LabUI.Hairline(box.transform, 22, 206, cw - 44);
        LabUI.Label(box.transform, "f", fix, LabTheme.Caption, LabTheme.InkDim).At(22, 216, cw - 44, 44);
    }

    public override void OnShow()
    {
        if (_host != null) { Refresh(); return; }
        _host = new GameObject("Q35 Reuse Host");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        var go = new GameObject("ReusedBullet");
        go.transform.SetParent(_host.transform, false);
        _bullet = go.AddComponent<Q35Bullet>();
        _bullet.ResetState();
        Refresh();
    }

    void Take()
    {
        if (_bullet == null) return;
        _uses++;
        if (_reset) _bullet.ResetState();
        else        _bullet.UseDirty();
        Refresh();
    }

    void Refresh()
    {
        if (_resetChip != null) _resetChip.SetSelected(_reset);
        if (_bullet == null || _state == null) return;

        _state.text =
            "velocity   " + _bullet.Velocity.ToString("0.0") + "\n" +
            "life       " + _bullet.Life.ToString("0.00") + " s\n" +
            "pierce     " + _bullet.Pierce + "\n\n" +
            "taken from the pool " + _uses + " time" + (_uses == 1 ? "" : "s");

        _state.color = _reset ? LabTheme.Green : (_uses > 1 ? LabTheme.Red : LabTheme.Ink);

        _stateNote.text = _reset
            ? LabTheme.Tag(LabTheme.Green) + "<b>Identical every time.</b></color>\n\n" +
              "Take it a hundred times and it comes out the same, because ResetState puts back everything Awake " +
              "would have set if Awake were going to run.\n\n" +
              "Turn the switch off and press Take a few more times."
            : LabTheme.Tag(LabTheme.Red) + "<b>Drifting.</b></color>\n\n" +
              "The velocity is leaning further right on every reuse, the lifetime is shrinking, and the pierce count " +
              "has gone negative. A bullet that has been fired often enough now behaves nothing like a new one.\n\n" +
              "This is the bug that gets reported as \"sometimes bullets curve\" - and it is very hard to reproduce, " +
              "because it depends on how much has been fired before.";
    }
}
