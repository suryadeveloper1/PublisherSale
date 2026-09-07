using UnityEngine;

/// <summary>Section 3 - the custom editor, and two attributes people forget.</summary>
public class Q58EditorPanel : LabPanel
{
    public override string TabName { get { return "Custom editors, gizmos"; } }

    protected override void Build()
    {
        BuildEditor();
        BuildTwo();
    }

    void BuildEditor()
    {
        var card = LabUI.Card(Root, "E", "A custom editor, and the two lines that make it actually work", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "// Put this in an Editor/ folder, or the build will fail\n" +
            "#if UNITY_EDITOR\n" +
            "using UnityEditor;\n" +
            "\n" +
            "[CustomEditor(typeof(EnemyConfig))]\n" +
            "public class EnemyConfigEditor : Editor\n" +
            "{\n" +
            "    public override void OnInspectorGUI()\n" +
            "    {\n" +
            "        DrawDefaultInspector();                    <color=#97A6BE>// keep the normal fields</color>\n" +
            "        var cfg = (EnemyConfig)target;\n" +
            "\n" +
            "        if (GUILayout.Button(\"Reset to default\"))\n" +
            "        {\n" +
            "            Undo.RecordObject(cfg, \"Reset enemy\");  <color=#4ADE80>// or the change cannot be undone</color>\n" +
            "            cfg.speed = 3f; cfg.hp = 30;\n" +
            "            EditorUtility.SetDirty(cfg);            <color=#4ADE80>// or the scene never saves it</color>\n" +
            "        }\n" +
            "    }\n" +
            "}\n" +
            "#endif",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 880, 340);

        LabUI.Label(card, "b",
            "<b>Undo.RecordObject and EditorUtility.SetDirty are not optional.</b>\n\n" +
            "Without the first, your button's change cannot be undone - and a designer who loses work to a tool " +
            "stops using the tool.\n\n" +
            "Without the second, Unity does not know the object changed, so the scene or prefab is never marked " +
            "dirty and the change is quietly lost on the next save. This is the single most common bug in a " +
            "first custom editor.\n\n" +
            "<b>And the Editor/ folder matters.</b>  Anything referencing UnityEditor has to live in one, or the " +
            "build fails to compile - which is cause six on the previous question, arriving from your own tools.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 340);
    }

    void BuildTwo()
    {
        var card = LabUI.Card(Root, "T", "And two attributes that are forgotten far too often", 0, 476, W, 304);

        float cw = (W - 56f - 24f) / 3f;

        Att(card, 28, cw, LabTheme.Green, "[RequireComponent]",
            "[RequireComponent(typeof(Rigidbody))]",
            "Adds the component automatically, and refuses to let anybody remove it while your script is there.\n\n" +
            "It stops the mistake happening rather than reporting it afterwards, which is always better.");

        Att(card, 28 + cw + 12f, cw, LabTheme.Blue, "[ExecuteAlways]",
            "[ExecuteAlways] public class Placer",
            "The script runs outside Play mode, which is how level-design tools are built: auto-alignment, " +
            "procedural placement, live previews.\n\n" +
            "Guard anything gameplay-ish with Application.isPlaying inside it.");

        Att(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "Gizmos, again",
            "Gizmos.DrawWireSphere(pos, viewRange)",
            "Two lines, and it is reliably the most popular thing you will build for your team.\n\n" +
            "A designer who can see the radius does not have to hold the number in their head at all.");

        LabUI.Label(card, "f",
            "<b>The framing worth using in an interview:</b> a good Unity developer does not only write gameplay - " +
            "they make their team's mistakes impossible. And the cheapest way to do that is almost never a " +
            "custom editor.",
            LabTheme.Body, LabTheme.InkMid).At(28, 254, W - 56, 44);
    }

    void Att(Transform card, float x, float cw, Color c, string name, string code, string body)
    {
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 172);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, cw - 44, 26);
        LabUI.Label(box.transform, "c", code, LabTheme.Caption, LabTheme.Ink).At(22, 48, cw - 44, 24);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 78, cw - 44, 84);
    }
}
