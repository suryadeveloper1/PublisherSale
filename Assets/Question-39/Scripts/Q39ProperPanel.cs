using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the singleton written properly, running, with both of its
/// defensive lines switchable so you can watch what each one prevents.
/// </summary>
public class Q39ProperPanel : LabPanel
{
    public override string TabName { get { return "Written properly"; } }

    GameObject _host;
    LabChip _guardChip, _clearChip;
    Text _alive, _rejected, _instance, _verdict;

    protected override void Build()
    {
        BuildCode();
        BuildLive();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "The version that survives contact with a real project", 0, 0, W, 420);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public class AudioManager : MonoBehaviour\n" +
            "{\n" +
            "    <color=#4ADE80>// private setter - nothing outside this class can reassign it</color>\n" +
            "    public static AudioManager Instance { get; private set; }\n" +
            "\n" +
            "    void Awake()\n" +
            "    {\n" +
            "        if (Instance != null && Instance != this)\n" +
            "        {\n" +
            "            Destroy(gameObject);\n" +
            "            return;                <color=#4ADE80>// not optional - Awake carries on without it</color>\n" +
            "        }\n" +
            "        Instance = this;\n" +
            "        DontDestroyOnLoad(gameObject);\n" +
            "    }\n" +
            "\n" +
            "    <color=#FFB454>// the line that catches people out</color>\n" +
            "    void OnDestroy() { if (Instance == this) Instance = null; }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 330);

        LabUI.Label(card, "b",
            "<b>Why OnDestroy matters more than it looks</b>\n\n" +
            "A static field is not cleared when you leave Play mode - not if <b>Enter Play Mode Options</b> is on " +
            "with domain reload disabled, which plenty of teams turn on for faster iteration.\n\n" +
            "So the next time you press Play, <b>Instance</b> is still pointing at last session's object. It is not " +
            "null, and it is not alive: it is Unity's fake null, and the first thing that touches it throws.\n\n" +
            "Mentioning this detail unprompted lands very well, because it is the difference between having read " +
            "about singletons and having debugged one at half past six on a Friday.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 330);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And the same thing, running", 0, 444, W, 336);

        LabUI.Chip(card, "Spawn another AudioManager", 28, LabUI.CardTop, 300, 46, LabTheme.Blue, Spawn).AsAction();
        LabUI.Chip(card, "Destroy the current one",     344, LabUI.CardTop, 270, 46, LabTheme.Red, DestroyCurrent).AsAction();
        _guardChip = LabUI.Chip(card, "the Awake guard",   630, LabUI.CardTop, 220, 46, LabTheme.Green,
                                () => { Q39Audio.Guarded = !Q39Audio.Guarded; Refresh(); }, 15);
        _clearChip = LabUI.Chip(card, "null out on destroy", 866, LabUI.CardTop, 240, 46, LabTheme.Amber,
                                () => { Q39Audio.ClearOnDestroy = !Q39Audio.ClearOnDestroy; Refresh(); }, 15);

        float bw = (W - 56f - 24f) / 3f;
        _alive    = Stat(card, 28,                 bw, "MANAGERS ALIVE",  LabTheme.Green);
        _rejected = Stat(card, 28 + bw + 12f,      bw, "DUPLICATES REFUSED", LabTheme.Blue);
        _instance = Stat(card, 28 + (bw + 12f) * 2, bw, "Instance POINTS AT", LabTheme.Cyan);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid).At(28, 260, W - 56, 60);
    }

    Text Stat(Transform card, float x, float w, string kicker, Color c)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop + 62f, w, 176);
        LabUI.Box(box.transform, "acc", c).At(0, 0, w, 3);
        LabUI.Label(box.transform, "k", kicker, LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(22, 24, w - 44, 18);
        return LabUI.Label(box.transform, "v", "-", 34, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 52, w - 44, 100);
    }

    public override void OnShow()
    {
        if (_host == null)
        {
            _host = new GameObject("Q39 Managers");
            _host.transform.position = new Vector3(0f, 0f, 400f);
            Spawn();
        }
        Refresh();
    }

    void Spawn()
    {
        if (_host == null) return;
        var go = new GameObject("AudioManager");
        go.transform.SetParent(_host.transform, false);
        go.AddComponent<Q39Audio>();
        Refresh();
    }

    void DestroyCurrent()
    {
        if (Q39Audio.Instance != null) Object.Destroy(Q39Audio.Instance.gameObject);
        Refresh();
    }

    public override void Tick() { Refresh(); }

    void Refresh()
    {
        if (_alive == null) return;

        _guardChip.SetSelected(Q39Audio.Guarded);
        _guardChip.SetText(Q39Audio.Guarded ? "guard  on" : "guard  OFF");
        _clearChip.SetSelected(Q39Audio.ClearOnDestroy);
        _clearChip.SetText(Q39Audio.ClearOnDestroy ? "null out  on" : "null out  OFF");

        _alive.text = Q39Audio.Alive.ToString();
        _alive.color = Q39Audio.Alive == 1 ? LabTheme.Green : LabTheme.Red;

        _rejected.text = Q39Audio.Rejected.ToString();

        bool stale = Q39Audio.InstanceIsStale();
        _instance.text = stale ? "a destroyed\nobject"
                       : ReferenceEquals(Q39Audio.Instance, null) ? "nothing"
                       : "a live\nmanager";
        _instance.fontSize = 26;
        _instance.color = stale ? LabTheme.Red
                        : ReferenceEquals(Q39Audio.Instance, null) ? LabTheme.InkDim
                        : LabTheme.Cyan;

        _verdict.text =
            stale
                ? LabTheme.Tag(LabTheme.Red) + "<b>Instance is a fake null.</b></color>  It is not a null reference " +
                  "- it points at an object Unity has destroyed. Anything that touches it now throws, and the stack " +
                  "trace will blame the caller rather than this."
          : Q39Audio.Alive > 1
                ? LabTheme.Tag(LabTheme.Red) + "<b>" + Q39Audio.Alive + " managers.</b></color>  With the guard off, " +
                  "every spawn claims Instance for itself. Whichever ran last wins, every sound plays several times, " +
                  "and nothing in the console mentions it."
          : Q39Audio.Alive == 0
                ? LabTheme.Tag(LabTheme.Amber) + "<b>None left.</b></color>  Spawn one. Note that with the null-out " +
                  "turned off, Instance is now stale rather than empty - which is the state the editor leaves you in " +
                  "between play sessions when domain reload is disabled."
                : LabTheme.Tag(LabTheme.Green) + "<b>Exactly one, and Instance is valid.</b></color>  " +
                  Q39Audio.Rejected + " duplicate" + (Q39Audio.Rejected == 1 ? " has" : "s have") + " been refused so " +
                  "far. Turn the guard off and press Spawn to see the other version.";
    }
}
