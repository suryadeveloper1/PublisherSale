using UnityEngine;

/// <summary>Section 2 - the shape of the code, and what may be predicted.</summary>
public class Q75CodePanel : LabPanel
{
    public override string TabName { get { return "The loop, and its limits"; } }

    protected override void Build()
    {
        BuildCode();
        BuildWhat();
    }

    void BuildCode()
    {
        var card = LabUI.Card(Root, "C", "Two methods, and that is the whole technique", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "struct Input { public int tick; public Vector2 move; }\n" +
            "Input[]   history  = new Input[256];      <color=#97A6BE>// what I sent</color>\n" +
            "Vector3[] statesAt = new Vector3[256];    <color=#97A6BE>// and where I thought I was</color>\n" +
            "\n" +
            "void FixedUpdate()                        <color=#97A6BE>// networking always on a fixed tick</color>\n" +
            "{\n" +
            "    var inp = new Input { tick = tick, move = ReadMove() };\n" +
            "    history[tick % 256] = inp;\n" +
            "    Simulate(inp);                        <color=#4ADE80>// 1  move now - PREDICTION</color>\n" +
            "    statesAt[tick % 256] = transform.position;\n" +
            "    SendInputServerRpc(inp);              <color=#4ADE80>// 2  and tell the server</color>\n" +
            "    tick++;\n" +
            "}\n" +
            "\n" +
            "void OnServerState(int srvTick, Vector3 srvPos)\n" +
            "{\n" +
            "    if ((statesAt[srvTick % 256] - srvPos).sqrMagnitude < 0.0001f) return;   <color=#97A6BE>// guess was right</color>\n" +
            "    transform.position = srvPos;          <color=#A78BFA>// 3  RECONCILE to the truth</color>\n" +
            "    for (int t = srvTick + 1; t < tick; t++)\n" +
            "        Simulate(history[t % 256]);       <color=#A78BFA>//    and replay the rest, this frame</color>\n" +
            "}",
            15, LabTheme.InkMid).At(28, LabUI.CardTop, 1000, 340);

        LabUI.Label(card, "b",
            "<b>The early return is doing most of the work.</b>  Most of the time the guess is right, because both " +
            "sides ran the same maths on the same input - so nothing happens at all, and the player sees nothing.\n\n" +
            "<b>How much history?</b>  Enough ticks to cover a round trip. At 60 Hz and 200 ms that is about twelve, " +
            "so a ring of 128 or 256 is comfortable at any ping you will meet. If the buffer is too small the " +
            "reconciliation cannot run and the player slides around permanently.\n\n" +
            "<b>And the replay is one frame, not one per tick.</b>  Twelve simulation steps in a single frame is " +
            "cheap; it only looks alarming written down.",
            LabTheme.Body, LabTheme.InkMid).At(1060, LabUI.CardTop, W - 1116, 340);
    }

    void BuildWhat()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "P", "What to predict, and what never to", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "<b>Yes:</b>  movement, jumping, aim, weapon switching, the reload animation - anything that has to feel " +
            "immediate.\n\n" +
            "<b>Never:</b>  damage, kills, picking up loot, currency, anything in a shop. A wrong prediction here " +
            "shows the player something and then takes it away, and that feels worse than the lag ever did.\n\n" +
            "<b>In between:</b>  muzzle flash and sound - play them at once. They harm nobody if the shot turns out " +
            "not to have counted.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "S", "And prediction only works if both sides agree", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "The client's guess is only useful because it runs <b>exactly the same simulation</b> the server will. " +
            "So the movement logic has to live in one shared function, not written twice.\n\n" +
            "<b>Which is why predicting Unity's physics is hard.</b>  It is not deterministic, so the same input on " +
            "two machines can produce slightly different results - and every one of those becomes a correction.\n\n" +
            "That is the real reason competitive shooters so often move characters with their own small maths rather " +
            "than a Rigidbody.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
