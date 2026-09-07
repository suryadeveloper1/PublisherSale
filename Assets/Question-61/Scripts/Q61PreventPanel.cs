using UnityEngine;

/// <summary>Section 3 - preventing it, and the other things GUIDs explain.</summary>
public class Q61PreventPanel : LabPanel
{
    public override string TabName { get { return "Prevention"; } }

    protected override void Build()
    {
        BuildRules();
        BuildAlso();
    }

    void BuildRules()
    {
        var card = LabUI.Card(Root, "R", "Four rules, and a team that follows them never sees this", 0, 0, W, 396);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 36f) / 4f;
        Rule(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Green, "Commit every .meta",
             "They are not generated noise - they are the identity of every asset in the project. Unity's own " +
             "gitignore template includes them for exactly this reason.");
        Rule(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Blue, "Rename inside Unity",
             "Rename, move and delete from the Project window, always. Unity then keeps the .meta with the file " +
             "and nothing loses its GUID.");
        Rule(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "Keep the base GUID on a conflict",
             "A .meta merge conflict is not a real conflict - both sides want the asset to keep its identity. " +
             "Take the original.");
        Rule(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "Turn on Force Text",
             "Project Settings, Editor, Asset Serialization. Without it, none of this is even readable when it " +
             "goes wrong.");

        LabUI.Label(card, "f",
            "None of these is technical. They are all habits - which is why this question is a good test of whether " +
            "somebody has worked in a team rather than alone.",
            LabTheme.Body, LabTheme.InkMid).At(28, 342, W - 56, 44);
    }

    void Rule(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 244);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 56);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 86, cw - 44, 140);
    }

    void BuildAlso()
    {
        var card = LabUI.Card(Root, "A", "And the same GUID explains three other things", 0, 420, W, 360);

        float cw = (W - 56f - 24f) / 3f;

        Also(card, 28, cw, LabTheme.Cyan, "Why renaming is safe",
             "The reference is to a number, not to a path - so a script, a texture or a prefab can be renamed and " +
             "reorganised freely without breaking anything, as long as Unity does the moving.");

        Also(card, 28 + cw + 12f, cw, LabTheme.Blue, "Why two projects cannot share assets by copying",
             "Copy a folder from another project without its .meta files and every internal reference inside it " +
             "breaks. Export a .unitypackage instead - it carries the GUIDs.");

        Also(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Violet, "Why a duplicated GUID is worse",
             "Copying a .meta file to a new asset gives two assets the same identity, and Unity resolves it " +
             "arbitrarily. The symptom is references that point at the wrong thing rather than at nothing.");

        LabUI.Label(card, "f",
            "<b>Four minutes, and the whole system becomes obvious:</b> make a small script, put it on a prefab, " +
            "close Unity, delete only that script's .meta from Explorer, and reopen. Missing (Mono Script). Now open " +
            "the prefab in Notepad, take the guid, paste it into the new .meta, and refresh. Everything comes back.",
            LabTheme.Body, LabTheme.InkMid).At(28, 300, W - 56, 66);
    }

    void Also(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 200);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 22, cw - 44, 56);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 86, cw - 44, 100);
    }
}
