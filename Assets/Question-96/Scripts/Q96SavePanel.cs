using UnityEngine;

/// <summary>Section 3 - saving, the two follow-up questions, and the answer.</summary>
public class Q96SavePanel : LabPanel
{
    public override string TabName { get { return "Saving, and the answer"; } }

    protected override void Build()
    {
        BuildSave();
        BuildAnswer();
    }

    void BuildSave()
    {
        var card = LabUI.Card(Root, "S", "Three rules for the save format, decided on day one", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Amber).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;

        Rule(card, 28, cw, LabTheme.Green, "1", "Save the id and the count, not the item",
             "Store what the player has, never what the item is. Copy the whole definition in and a balance patch " +
             "will never reach anybody's existing save - their file still describes the old version.");
        Rule(card, 28 + cw + 12f, cw, LabTheme.Red, "2", "A string id, never an index",
             "Remove one item from the middle of a list and every index after it shifts. Every old save then hands " +
             "the player the wrong item, and it looks like a save-corruption bug rather than a data one.");
        Rule(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Blue, "3", "Put a version number in it",
             "When the format changes - and it will - a version number is what lets you write a migration. Without " +
             "one, the only options are guessing or losing everybody's progress.");

        LabUI.Label(card, "f",
            "<b>The save format has to be thought about at the start</b>, because changing it later destroys " +
            "players' data. It is the one part of an inventory system where the cost of getting it wrong lands on " +
            "somebody other than you - and mentioning that unprompted is worth a great deal in a design round.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Rule(Transform card, float x, float cw, Color c, string n, string name, string body)
    {
        var box = LabUI.Round(card, "R", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 230);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, 24, 26);
        LabUI.Label(box.transform, "t", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(50, 22, cw - 74, 56);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 88, cw - 48, 126);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The two questions they will interrupt with, and the answer", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        var box = LabUI.Round(card, "I", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop, 520, 250);
        LabUI.Box(box.transform, "acc", LabTheme.Violet).At(0, 0, 520, 3);
        LabUI.Label(box.transform, "k", "THE INTERRUPTIONS", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, 472, 18);
        LabUI.Label(box.transform, "b",
            "<b>\"How does one item show in the bag and the equipment slot at once?\"</b>\n" +
            "It does not - an item is in exactly one container, and equipping is a move between them.\n\n" +
            "<b>\"What if two players pick up the same item?\"</b>\n" +
            "In single player it cannot happen. In multiplayer the decision is made on the server, and it gives it " +
            "to whoever arrived first.\n\n" +
            "Both are asked to find out whether you think about edge cases before they are pointed out.",
            LabTheme.Body, LabTheme.InkMid).At(24, 56, 472, 180);

        LabUI.Label(card, "q",
            "\"<b>First I would ask four things</b> - grid or list, do items have per-instance stats, is it " +
            "multiplayer, and what scale - because the answers change the design.\n\n" +
            "Then three layers: <b>ItemDefinition</b> as a ScriptableObject template that everything shares; " +
            "<b>ItemStack</b>, a plain object with the definition, a count and any instance data; and " +
            "<b>Inventory</b>, also plain C#, with Add, Remove, Move and Split and no MonoBehaviour - so it is " +
            "testable and can run on a server.\n\n" +
            "The inventory does not know about the UI; it raises an event carrying the <b>changed slot index</b>, so " +
            "the grid is not rebuilt on every pickup. The save stores item ids and counts with a version number, " +
            "never indices. <b>And Add returns the leftover rather than being void</b>, because a full bag must not " +
            "make items quietly disappear.\"",
            18, LabTheme.Green).At(580, LabUI.CardTop, W - 636, 260);
    }
}
