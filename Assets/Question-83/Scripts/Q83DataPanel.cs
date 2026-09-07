using UnityEngine;

/// <summary>Section 3 - caching, where the item data lives, and the answer.</summary>
public class Q83DataPanel : LabPanel
{
    public override string TabName { get { return "Cache it, and where data lives"; } }

    protected override void Build()
    {
        BuildTwo();
        BuildAnswer();
    }

    void BuildTwo()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "C", "Do not recalculate on every read", 0, 0, cw, 428);
        LabUI.Box(a, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "The UI reads this value and so does the damage formula, several times a frame each.\n\n" +
            "<b>A dirty flag is the whole fix:</b>  set it when the list changes, and let the getter recompute only " +
            "then. Everything else returns the cached number.\n\n" +
            "<b>A hundred characters, eight stats each, every frame</b> - without the flag that turns up in the " +
            "Profiler as a line nobody expected, doing arithmetic whose answer has not changed since the last time " +
            "it was asked.\n\n" +
            "The first tab counts both: how many times the value was read, and how many times it was actually " +
            "recalculated. The gap between those two numbers is what the flag is worth.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 300);

        var b = LabUI.Card(Root, "D", "And the item is data, not a prefab", cw + 24f, 0, cw, 428);
        LabUI.Box(b, "acc", LabTheme.Violet).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "A sword should be a <b>ScriptableObject asset</b> holding a name, an icon and a list of modifiers - not " +
            "a prefab, and not a class with the numbers typed into it.\n\n" +
            "<b>Three things follow, and all three matter on a real team:</b>\n\n" +
            "A designer can make a new item without a programmer. The item's data lives in exactly one place " +
            "instead of being copied into every prefab that uses it. And the save file stores only the item's " +
            "<b>id</b> - so a balance patch changes the numbers for existing save files too, rather than leaving " +
            "old saves holding the old values forever.\n\n" +
            "That last one is worth saying out loud: it is a live-game problem, and it shows you have thought past " +
            "shipping day one.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 320);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, in the order the interviewer is listening for", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>I never change the base stat.</b>  Every buff, item and curse is a modifier entry added to or " +
            "removed from a list, and the final value is always recalculated from the base - which removes the " +
            "classic drift bug entirely, where one missed removal leaves the number permanently wrong.\n\n" +
            "<b>I fix the order and document it</b> - flat bonuses first, then all the additive percentages " +
            "together, then multiplicative - otherwise a designer can never predict what two buffs will do " +
            "together. Every modifier carries its <b>source</b>, so when a buff ends all of its modifiers come out " +
            "in one call.\n\n" +
            "I cache the value behind a dirty flag, because the UI and the damage formula read it constantly. And " +
            "the item data lives in a <b>ScriptableObject</b>, so designers can author items and the save file only " +
            "stores an id.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Red).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "WHY THIS QUESTION IS ASKED", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "It looks like a design question and it is really a bug question.\n\n" +
            "Almost everybody writes <b>attack += bonus</b> first, and almost everybody has then spent a day " +
            "chasing a number that was wrong for two weeks.\n\n" +
            "Saying the words <b>stat drift</b> and explaining why the modifier list makes it impossible - rather " +
            "than unlikely - is the whole answer.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
