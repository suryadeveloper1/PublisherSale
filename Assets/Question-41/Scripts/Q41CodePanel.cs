using UnityEngine;

/// <summary>Section 2 - the before and after, and the whole machine in six lines.</summary>
public class Q41CodePanel : LabPanel
{
    public override string TabName { get { return "The 400 lines, and after"; } }

    protected override void Build()
    {
        BuildBefore();
        BuildAfter();
    }

    void BuildBefore()
    {
        var card = LabUI.Card(Root, "B", "What it grows into", 0, 0, W, 336);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "void Update()\n" +
            "{\n" +
            "    if (isDead) return;\n" +
            "    if (isStunned) { stunTimer -= dt; if (stunTimer <= 0) isStunned = false; return; }\n" +
            "    if (isAttacking && !isReloading && canSee && inRange && !isFleeing)\n" +
            "    {\n" +
            "        ...\n" +
            "    }\n" +
            "    else if (canSee && !inRange && !isFleeing && health > 20)\n" +
            "    {\n" +
            "        ...\n" +
            "    }\n" +
            "    else if (health <= 20 && canSee) { isFleeing = true; ... }\n" +
            "    <color=#97A6BE>// ... another three hundred lines</color>\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 880, 240);

        LabUI.Label(card, "b",
            "<b>Six booleans is sixty-four combinations</b>, and the code only handles the dozen somebody thought " +
            "of. The rest are reachable, and each one is a bug waiting to be reported as \"the enemy froze\".\n\n" +
            "And nobody - including the person who wrote it - can answer the question \"what is this enemy doing " +
            "right now?\" without reading all of it.\n\n" +
            "<b>The flags are the problem.</b>  Not the length, and not the nesting. A state machine replaces all " +
            "of them with a single answer: which state am I in.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 240);
    }

    void BuildAfter()
    {
        var card = LabUI.Card(Root, "A", "And the whole of the machinery", 0, 360, W, 420);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "public interface IState\n" +
            "{\n" +
            "    void Enter();  void Tick();  void Exit();\n" +
            "}\n" +
            "\n" +
            "public class ChaseState : IState\n" +
            "{\n" +
            "    readonly Enemy e;\n" +
            "    public ChaseState(Enemy e) => this.e = e;\n" +
            "\n" +
            "    public void Enter() { e.anim.SetBool(\"Run\", true); e.agent.speed = 4f; }\n" +
            "    public void Tick()  { e.agent.SetDestination(e.target.position); }\n" +
            "    public void Exit()  { e.anim.SetBool(\"Run\", false); }\n" +
            "}\n" +
            "\n" +
            "<color=#4ADE80>// and inside Enemy - this is the entire switching logic</color>\n" +
            "public void SetState(IState next) { current?.Exit(); current = next; current.Enter(); }\n" +
            "void Update() => current?.Tick();",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 900, 320);

        LabUI.Label(card, "b",
            "<b>Two lines of machinery.</b>  That is genuinely all of it - one method that swaps states and one " +
            "Update that ticks the current one.\n\n" +
            "Everything else is behaviour, and each behaviour is in a file of its own with a name that says what it " +
            "is.\n\n" +
            "<b>What you get back</b>\n\n" +
            "You can answer \"what is it doing?\" by reading one field.\n\n" +
            "A new behaviour is a new class. Nothing that already works is edited, so nothing that already works can " +
            "break.\n\n" +
            "And each state's setup and teardown sit next to each other, which is the fix for the whole family of " +
            "bugs on the first tab.",
            LabTheme.Body, LabTheme.InkMid).At(960, LabUI.CardTop, W - 1016, 320);
    }
}
