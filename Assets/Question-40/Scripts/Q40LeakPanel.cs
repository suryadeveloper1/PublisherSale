using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 3 - the channel written out, and the static-event leak run for real
/// so the listener count can be watched climbing.
/// </summary>
public class Q40LeakPanel : LabPanel
{
    public override string TabName { get { return "The channel, and the leak"; } }

    static event Action Leaky;      // deliberately static, deliberately never cleared

    GameObject _host;
    bool _unsubscribe = true;
    int  _created;
    LabChip _unsubChip;
    Text _listeners, _verdict;

    protected override void Build()
    {
        BuildChannel();
        BuildLeak();
        Refresh();
    }

    void BuildChannel()
    {
        var card = LabUI.Card(Root, "C", "The whole channel, and both halves that use it", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#97A6BE>// ---- the asset. Written once, used everywhere ----</color>\n" +
            "[CreateAssetMenu(menuName = \"Events/Void Event\")]\n" +
            "public class VoidEventChannel : ScriptableObject\n" +
            "{\n" +
            "    public event Action OnRaised;\n" +
            "    public void Raise() => OnRaised?.Invoke();\n" +
            "}\n" +
            "\n" +
            "<color=#4ADE80>// ---- the speaker. Does not know who listens ----</color>\n" +
            "[SerializeField] VoidEventChannel playerDied;\n" +
            "void Die() => playerDied.Raise();\n" +
            "\n" +
            "<color=#58B6FF>// ---- the listener. Does not know who speaks ----</color>\n" +
            "[SerializeField] VoidEventChannel playerDied;\n" +
            "void OnEnable()  => playerDied.OnRaised += ShowGameOver;\n" +
            "void OnDisable() => playerDied.OnRaised -= ShowGameOver;",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 860, 300);

        LabUI.Label(card, "b",
            "<b>Open both scripts and look for the connection.</b>\n\n" +
            "There is not one. Neither file contains the other's name. The only thing they share is a drag-and-drop " +
            "reference to the same asset - which a designer can also change, and which works perfectly well when " +
            "the two objects are in scenes that never exist at the same time.\n\n" +
            "That is the strongest demonstration of decoupling available in Unity, and it takes about eight minutes " +
            "to build. Worth doing once, precisely so you can describe it.",
            LabTheme.Body, LabTheme.InkMid).At(920, LabUI.CardTop, W - 976, 300);
    }

    void BuildLeak()
    {
        var card = LabUI.Card(Root, "L", "And the bug that comes with all three: the subscription that never ends", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "b",
            "A <b>static</b> event lives for the whole session. Subscribe to it and never unsubscribe, and the event " +
            "keeps a reference to your object forever.\n\n" +
            "Two consequences, and the second is the nasty one. The object is never collected - so it leaks. And its " +
            "handler still runs after the object has been destroyed, touching a destroyed object, which throws in a " +
            "place a long way from the cause.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, 620, 150);

        LabUI.Chip(card, "Create a listener, then destroy it", 28, LabUI.CardTop + 162f, 330, 46, LabTheme.Blue, Cycle).AsAction();
        _unsubChip = LabUI.Chip(card, "unsubscribe in OnDisable", 374, LabUI.CardTop + 162f, 274, 46, LabTheme.Green,
                                () => { _unsubscribe = !_unsubscribe; Refresh(); }, 15);

        LabUI.Label(card, "k", "LISTENERS STILL ATTACHED TO THE STATIC EVENT", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(700, LabUI.CardTop, 500, 18);
        _listeners = LabUI.Label(card, "l", "0", 62, LabTheme.Green, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(700, LabUI.CardTop + 22f, 500, 76);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(700, LabUI.CardTop + 104f, W - 756, 190);
    }

    void Cycle()
    {
        if (_host == null)
        {
            _host = new GameObject("Q40 Listeners");
            _host.transform.position = new Vector3(0f, 0f, 400f);
        }

        var go = new GameObject("Listener " + (++_created));
        go.transform.SetParent(_host.transform, false);
        var l = go.AddComponent<Q40Listener>();
        l.Unsubscribe = _unsubscribe;
        l.Subscribe(h => Leaky += h, h => Leaky -= h);

        UnityEngine.Object.Destroy(go);      // straight away, the way a scene reload would
        Refresh();
    }

    public override void Tick() { Refresh(); }

    void Refresh()
    {
        if (_listeners == null) return;
        _unsubChip.SetSelected(_unsubscribe);

        int n = Leaky == null ? 0 : Leaky.GetInvocationList().Length;
        _listeners.text = n.ToString();
        _listeners.color = n == 0 ? LabTheme.Green : LabTheme.Red;

        _verdict.text = n == 0
            ? LabTheme.Tag(LabTheme.Green) + "<b>Nothing left attached.</b></color>  " + _created + " listener" +
              (_created == 1 ? " has" : "s have") + " been created and destroyed, and the event is empty each time " +
              "because OnDisable removed the handler.\n\n" +
              "Turn the switch off and press the button a few times."
            : LabTheme.Tag(LabTheme.Red) + "<b>" + n + " handler" + (n == 1 ? "" : "s") + " still attached to " +
              "destroyed objects.</b></color>\n\n" +
              "Every one of them keeps its object alive in memory, and every one of them will run the next time this " +
              "event is raised - reaching into an object Unity has already destroyed.\n\n" +
              "This is the same rule as question one, and a static event is where it hurts most, because there is " +
              "nothing that ever clears it for you.";
    }
}

/// <summary>A listener that can be told whether to clean up after itself.</summary>
public class Q40Listener : MonoBehaviour
{
    public bool Unsubscribe = true;

    Action<Action> _detach;
    Action _handler;

    public void Subscribe(Action<Action> attach, Action<Action> detach)
    {
        _detach = detach;
        _handler = () => { /* would touch this object's state */ };
        attach(_handler);
    }

    void OnDisable()
    {
        if (Unsubscribe && _detach != null && _handler != null) _detach(_handler);
    }
}
