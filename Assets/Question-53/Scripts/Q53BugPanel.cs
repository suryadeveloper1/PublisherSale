using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the one bug async brings into Unity, produced on demand: start
/// all three, destroy the object halfway, and read what each one did.
/// </summary>
public class Q53BugPanel : LabPanel
{
    public override string TabName { get { return "Destroy it halfway"; } }

    GameObject _host;
    Q53Runner  _runner;
    Transform  _log;
    Text _state, _verdict;
    float _since = -1f;

    protected override void Build()
    {
        BuildRun();
        BuildCode();
    }

    void BuildRun()
    {
        var card = LabUI.Card(Root, "R", "The same two-second wait, three ways", 0, 0, W, 452);
        LabUI.CardNote(card, "destroy the object at one second and watch what survives");

        LabUI.Chip(card, "Start all three", 28, LabUI.CardTop, 220, 46, LabTheme.Blue, StartAll).AsAction();
        LabUI.Chip(card, "Destroy the object now", 264, LabUI.CardTop, 270, 46, LabTheme.Red, DestroyNow).AsAction();
        LabUI.Chip(card, "Clear", 550, LabUI.CardTop, 130, 46, LabTheme.InkDim, ClearAll).AsAction();

        _state = LabUI.Label(card, "s", "", 20, LabTheme.InkDim).At(700, LabUI.CardTop + 10f, 500, 30);

        LabUI.Hairline(card, 28, LabUI.CardTop + 66f, W - 56);
        LabUI.Label(card, "h", "WHAT EACH ONE SAID, IN ORDER", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 78f, 900, 18);
        _log = LabUI.NewRect(card, "Log").At(28, LabUI.CardTop + 102f, 900, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 78f, W - 1024, 280);
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "And the version to actually write", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "async Awaitable LoadAndShow()\n" +
            "{\n" +
            "    try\n" +
            "    {\n" +
            "        var data = await FetchProfile(destroyCancellationToken);  <color=#4ADE80>// object dies, work stops</color>\n" +
            "        await Awaitable.MainThreadAsync();                        <color=#4ADE80>// before touching UI</color>\n" +
            "        nameText.text = data.name;\n" +
            "    }\n" +
            "    catch (OperationCanceledException) { /* the object went away - this is normal */ }\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 200);

        LabUI.Label(card, "b",
            "<b>Three rules, and they are the whole of the safe version.</b>\n\n" +
            "<b>Never async void</b> outside an event handler - exceptions inside one vanish without even being " +
            "logged. Use async Task or async Awaitable.\n\n" +
            "<b>Pass a CancellationToken to every await.</b>  On a MonoBehaviour, Unity gives you " +
            "destroyCancellationToken for free - so there is no excuse for not having one.\n\n" +
            "<b>Never touch a Unity API from a background thread.</b>  Transform, GameObject, UI - all main thread " +
            "only, and Awaitable.MainThreadAsync() is how you get back.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 220);
    }

    public override void OnShow()
    {
        Ensure();
        Draw();
    }

    void Ensure()
    {
        if (_runner != null) return;
        if (_host != null) Object.Destroy(_host);
        _host = new GameObject("Q53 Runner");
        _host.transform.position = new Vector3(0f, 0f, 400f);
        _runner = _host.AddComponent<Q53Runner>();
    }

    void StartAll()
    {
        Q53Runner.Clear();
        Ensure();
        _since = 0f;
        _runner.StartCoroutine(_runner.RunCoroutine());
        _runner.RunAsyncUnguarded();
        _runner.RunAsyncGuarded();
        Draw();
    }

    void DestroyNow()
    {
        if (_runner != null) Object.Destroy(_runner.gameObject);
        _runner = null;
        Draw();
    }

    void ClearAll()
    {
        Q53Runner.Clear();
        _since = -1f;
        Ensure();
        Draw();
    }

    public override void Tick()
    {
        if (_since >= 0f) _since += Time.deltaTime;
        Draw();
    }

    void Draw()
    {
        if (_log == null) return;

        _state.text = _since < 0f ? "not started"
                    : _runner == null ? "object destroyed  -  " + _since.ToString("0.0") + " s in"
                    : "running  -  " + _since.ToString("0.0") + " s";

        BeginPool();
        for (int i = 0; i < Q53Runner.Log.Count; i++)
        {
            string entry = Q53Runner.Log[i];
            int bar = entry.IndexOf('|');
            string kind = bar > 0 ? entry.Substring(0, bar) : "";
            string msg = bar > 0 ? entry.Substring(bar + 1) : entry;

            Color c = kind == "co" ? LabTheme.Green : kind == "as" ? LabTheme.Red : LabTheme.Cyan;
            string who = kind == "co" ? "coroutine" : kind == "as" ? "async void" : "async + token";

            var w = PoolText(_log);
            w.text = who; w.fontSize = 16; w.color = c;
            w.alignment = TextAnchor.MiddleLeft; w.fontStyle = FontStyle.Bold;
            w.At(0, i * 21f, 200, 20);

            var m = PoolText(_log);
            m.text = msg; m.fontSize = 16; m.color = LabTheme.InkMid;
            m.alignment = TextAnchor.MiddleLeft; m.fontStyle = FontStyle.Normal;
            m.At(210, i * 21f, 690, 20);
        }
        EndPool();

        bool asyncResumed = false;
        bool guardedCancelled = false;
        bool coroutineFinished = false;
        for (int i = 0; i < Q53Runner.Log.Count; i++)
        {
            string e = Q53Runner.Log[i];
            if (e.StartsWith("as|RESUMED")) asyncResumed = true;
            if (e.StartsWith("gu|cancelled")) guardedCancelled = true;
            if (e.StartsWith("co|finished")) coroutineFinished = true;
        }

        _verdict.text =
            _since < 0f
                ? "Press <b>Start all three</b>, then <b>Destroy the object now</b> before two seconds are up."
          : asyncResumed
                ? LabTheme.Tag(LabTheme.Red) + "<b>There it is.</b></color>\n\n" +
                  "The coroutine simply stopped - it is owned by the object, so it died with it, and its second " +
                  "message never appeared.\n\n" +
                  "The plain async method carried on. It resumed two seconds later on an object that no longer " +
                  "exists, and the only reason it did not throw is that it checked first. In real code the next " +
                  "line is usually <b>text.text = name</b>, and that is your NullReferenceException - two seconds " +
                  "and one scene away from the code that caused it.\n\n" +
                  (guardedCancelled
                    ? LabTheme.Tag(LabTheme.Green) + "<b>And the third one cancelled cleanly</b></color>, because " +
                      "it was told to stop when the object went away. That is the whole fix, and it is one argument."
                    : "")
          : coroutineFinished
                ? LabTheme.Tag(LabTheme.Green) + "<b>All three finished normally.</b></color>\n\n" +
                  "Nothing was destroyed, so there is nothing to see yet. Run it again and press Destroy within the " +
                  "first two seconds."
                : "Waiting... destroy the object before the two seconds are up.";
    }
}
