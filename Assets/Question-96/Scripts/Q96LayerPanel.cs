using UnityEngine;

/// <summary>Section 2 - the questions to ask first, and the three layers.</summary>
public class Q96LayerPanel : LabPanel
{
    public override string TabName { get { return "Ask first, then draw"; } }

    protected override void Build()
    {
        BuildQuestions();
        BuildLayers();
    }

    void BuildQuestions()
    {
        var card = LabUI.Card(Root, "Q", "Thirty seconds of questions before a single class", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "The biggest mistake in a design round is starting to write classes immediately.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 44);

        float cw = (W - 56f - 36f) / 4f;

        Ask(card, 28 + (cw + 12f) * 0f, cw, LabTheme.Blue, "1", "A grid, or a list?",
            "Diablo's grid where a sword takes two by four cells, or Minecraft's flat slots? These are different data structures, and picking the wrong one is expensive later.");
        Ask(card, 28 + (cw + 12f) * 1f, cw, LabTheme.Green, "2", "Do items have their own stats?",
            "\"A +3 sword with 40 durability\" needs per-instance data. If every sword is identical, the whole instance layer disappears.");
        Ask(card, 28 + (cw + 12f) * 2f, cw, LabTheme.Amber, "3", "Is it multiplayer?",
            "If it is, the inventory has to be server-authoritative and cannot be a MonoBehaviour - which changes the design before anything is drawn.");
        Ask(card, 28 + (cw + 12f) * 3f, cw, LabTheme.Violet, "4", "How big?",
            "Twenty slots or two thousand? At twenty, almost anything works. At two thousand, the UI approach and the save format both change.");

        LabUI.Label(card, "f",
            "<b>Asking these is your first mark, not a delay before it.</b>  The four answers genuinely change the " +
            "design, and an interviewer who has set this question knows that - so somebody who starts drawing " +
            "classes without asking has told them how they will start a real feature.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 246f, W - 56, 130);
    }

    void Ask(Transform card, float x, float cw, Color c, string n, string q, string why)
    {
        var box = LabUI.Round(card, "A", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop + 60f, cw, 170);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", n, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(22, 20, 22, 24);
        LabUI.Label(box.transform, "q", q, 18, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, 20, cw - 68, 48);
        LabUI.Label(box.transform, "w", why, LabTheme.Small, LabTheme.InkMid).At(22, 76, cw - 44, 82);
    }

    void BuildLayers()
    {
        var card = LabUI.Card(Root, "L", "Three layers, and the middle one is where people go wrong", 0, 452, W, 328);

        float cw = 420f;

        Layer(card, 28, cw, LabTheme.Violet, "ItemDefinition",
              "a ScriptableObject asset",
              "id, name, icon, maxStack, and the stat modifiers.\n\nOne copy, shared by everything. The save file " +
              "stores only its id, so a balance patch reaches old saves.");

        Layer(card, 28 + cw + 16f, cw, LabTheme.Green, "ItemStack",
              "plain C#",
              "definition, count, and any per-instance data.\n\n\"Three potions\", or \"this sword at 40 " +
              "durability\". Player data, not asset data.");

        Layer(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Blue, "Inventory",
              "plain C#, no MonoBehaviour",
              "Add, Remove, Move, Split - and an event carrying the changed slot index.\n\nNo MonoBehaviour means " +
              "it is fully testable, and it can run on a server.");

        LabUI.Label(card, "b",
            "<b>Mixing the first two is the most common design mistake in an inventory system.</b>\n\n" +
            "Copying a potion's name, icon and effect into every potion the player owns bloats the save file and " +
            "means a balance patch never reaches anybody's existing game - their old data still says what the item " +
            "used to do.\n\n" +
            "<b>And the UI and the save both listen to the inventory.</b>  The inventory does not know either of " +
            "them exists, which is what makes it testable at all.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (cw + 16f) * 3f, LabUI.CardTop, W - 56 - (cw + 16f) * 3f, 240);
    }

    void Layer(Transform card, float x, float cw, Color c, string name, string kind, string body)
    {
        var box = LabUI.Round(card, "L", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 240);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 28);
        LabUI.Label(box.transform, "k", kind, LabTheme.Caption, LabTheme.InkDim).At(24, 52, cw - 48, 20);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 82, cw - 48, 142);
    }
}
