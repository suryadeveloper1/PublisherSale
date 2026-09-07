using UnityEngine;

/// <summary>Section 2 - the checklist, in the order that finds it fastest.</summary>
public class Q32ChecklistPanel : LabPanel
{
    public override string TabName { get { return "The checklist, in order"; } }

    protected override void Build()
    {
        var card = LabUI.Card(Root, "C", "Seven checks, ordered by how often each one is the answer", 0, 0, W, 596);

        LabUI.Label(card, "h1", "CHECK",         LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,   LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h2", "WHERE TO LOOK", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(468,  LabUI.CardTop, 420, 18);
        LabUI.Label(card, "h3", "WHY IT IS IN THIS POSITION", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(908, LabUI.CardTop, W - 964, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Red,    "1", "Is something invisible on top of it?",
            "Look for a full-screen Image, or a panel faded to alpha 0",
            "By a wide margin the most common cause, and the only one that leaves no visible trace at all.");
        Row(card, 176, LabTheme.Amber,  "2", "Does a parent CanvasGroup have blocksRaycasts off?",
            "Walk up the hierarchy from the button",
            "Second most common, and the hardest to find by eye - the culprit can be five levels up.");
        Row(card, 244, LabTheme.Blue,   "3", "Is there an EventSystem in the scene?",
            "Hierarchy - it is a root object",
            "Rarer, but total: no EventSystem and no UI in the scene responds to anything. Easily deleted by accident.");
        Row(card, 312, LabTheme.Cyan,   "4", "Does the Canvas have a Graphic Raycaster?",
            "The Canvas object's Inspector",
            "Usually only missing on a canvas that was built from script - which is exactly when you will not think to look.");
        Row(card, 380, LabTheme.Green,  "5", "Is Raycast Target ticked on the button's Image?",
            "The Image component on the button",
            "Often turned off by an over-enthusiastic optimisation pass that did not skip the clickable things.");
        Row(card, 448, LabTheme.Violet, "6", "Is the button interactable?",
            "The Button component",
            "Last of the likely ones because it is the only one you can see - a non-interactable button is visibly tinted.");
        Row(card, 516, LabTheme.InkDim, "7", "Are two canvases in the wrong sort order?",
            "Sort Order on each Canvas",
            "Only when two canvases overlap. The one with the higher order is on top, and takes the click.");
    }

    void Row(Transform card, float y, Color c, string num, string check, string where, string why)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 44);
        LabUI.Label(card, "n", num, 20, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 32, 26);
        LabUI.Label(card, "k", check, 18, LabTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold).At(82, y, 380, 48);
        LabUI.Label(card, "w", where, 16, LabTheme.InkMid).At(468, y, 430, 48);
        LabUI.Label(card, "y", why, 16, LabTheme.InkDim).At(908, y, W - 964, 48);
    }
}
