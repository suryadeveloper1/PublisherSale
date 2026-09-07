using UnityEngine;

/// <summary>Section 2 - is-a against can-do, and why the real answer is usually both.</summary>
public class Q42ChoosePanel : LabPanel
{
    public override string TabName { get { return "Is-a, or can-do"; } }

    protected override void Build()
    {
        BuildTwo();
        BuildBoth();
    }

    void BuildTwo()
    {
        var card = LabUI.Card(Root, "T", "The rote answer is about syntax. The real one is about the relationship.", 0, 0, W, 396);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Cyan.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 268);
        LabUI.Box(a.transform, "acc", LabTheme.Cyan).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Interface  -  \"can do\"", 22, LabTheme.Cyan,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        Points(a.transform, cw, LabTheme.Cyan, new[] {
            "A class can implement as many as it likes",
            "No data, and no shared implementation",
            "Lets completely unrelated things answer the same question",
            "Unity example: IDamageable - enemy, barrel, window, and a destructible wall" });
        LabUI.Label(a.transform, "f", "Ask: do these things need to share behaviour, or only to be asked the same thing?",
                    LabTheme.Small, LabTheme.InkDim).At(24, 218, cw - 48, 44);

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 268);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "Abstract class  -  \"is a\"", 22, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        Points(b.transform, cw, LabTheme.Green, new[] {
            "Only one parent, ever",
            "Can hold fields and finished methods",
            "For things that genuinely are the same kind of thing",
            "Unity example: Weapon - Pistol and Rifle share ammo, reload timer and recoil" });
        LabUI.Label(b.transform, "f", "Ask: would a stranger reading this agree that one is a kind of the other?",
                    LabTheme.Small, LabTheme.InkDim).At(24, 218, cw - 48, 44);

        LabUI.Label(card, "big",
            "<b>Abstract class says what a thing is. Interface says what it can do.</b>  Answering with that " +
            "sentence, rather than \"an interface has no implementation\", is what turns half marks into full ones.",
            LabTheme.Body, LabTheme.InkMid).At(28, 348, W - 56, 44);
    }

    void Points(Transform parent, float cw, Color c, string[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 62f + i * 38f;
            LabUI.Box(parent, "d", c).At(24, y + 6, 3, 18);
            LabUI.Label(parent, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 34);
        }
    }

    void BuildBoth()
    {
        var card = LabUI.Card(Root, "B", "And in a real project the answer is nearly always both", 0, 420, W, 360);
        LabUI.Box(card, "acc", LabTheme.Violet).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#4ADE80>// the abstract class supplies what enemies share</color>\n" +
            "public abstract class Enemy : MonoBehaviour, IDamageable\n" +
            "{\n" +
            "    [SerializeField] protected int maxHealth = 100;\n" +
            "    protected int health;\n" +
            "\n" +
            "    void Awake() => health = maxHealth;\n" +
            "\n" +
            "    public void TakeDamage(int amount)      <color=#97A6BE>// same for every enemy</color>\n" +
            "    {\n" +
            "        health -= amount;\n" +
            "        if (health <= 0) Die();\n" +
            "    }\n" +
            "\n" +
            "    protected virtual void Die() { DropLoot(); Destroy(gameObject); }\n" +
            "\n" +
            "    public abstract void Attack();          <color=#97A6BE>// every enemy does this differently</color>\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 880, 280);

        LabUI.Label(card, "b",
            "<b>The abstract class</b> holds what enemies genuinely share: health, dying, dropping loot. Written " +
            "once.\n\n" +
            "<b>The interface</b> is the window the rest of the game looks through. A bullet, a trap and an " +
            "explosion all talk to IDamageable and never mention Enemy at all - which means a barrel can join in " +
            "without becoming an enemy.\n\n" +
            "Saying \"both, and here is why\" is a noticeably better answer than picking one, because it is what the " +
            "code in front of you actually looks like.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 280);
    }
}
