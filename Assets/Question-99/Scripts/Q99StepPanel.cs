using UnityEngine;

/// <summary>Section 2 - the four steps, and the two habits that follow you around.</summary>
public class Q99StepPanel : LabPanel
{
    public override string TabName { get { return "Four steps, two habits"; } }

    protected override void Build()
    {
        BuildSteps();
        BuildHabits();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Four steps, and the first one does most of the work", 0, 0, W, 428);

        LabUI.Label(card, "h1", "STEP", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 340, 18);
        LabUI.Label(card, "h2", "HOW", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(388, LabUI.CardTop, W - 444, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 112, LabTheme.Blue, "1  Break it up",
            "Never estimate the whole feature. Data model, add and stack logic, UI grid, drag and drop, save and load, tooltips, sound. Each of those is easy to put a number on, and the total of the easy numbers is far better than one hard one.");

        Row(card, 188, LabTheme.Violet, "2  Separate what is new",
            "Split the parts you have built before from the parts you have not. For the unfamiliar ones ask for a timeboxed spike - \"give me half a day and I will give you a firm number\" - rather than guessing now.");

        Row(card, 264, LabTheme.Amber, "3  Count everything else",
            "Writing the code is often half the work. Bug fixing, code review, tuning with the designer, edge cases and a QA round routinely cost as much again - and leaving them out is the single most common reason estimates are wrong.");

        Row(card, 340, LabTheme.Green, "4  Give a range, with a condition",
            "\"Four to six days, and that depends on whether drag and drop is in scope.\"  The range is honest and the condition protects both of you - because scope is what actually moves.");
    }

    void Row(Transform card, float y, Color c, string step, string how)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 56);
        LabUI.Label(card, "s", step, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(46, y, 340, 56);
        LabUI.Label(card, "h", how, 16, LabTheme.InkMid, TextAnchor.UpperLeft).At(388, y, W - 444, 66);
    }

    void BuildHabits()
    {
        float cw = (W - 24f) / 2f;

        var a = LabUI.Card(Root, "H", "Habit one: never hide the buffer", 0, 452, cw, 328);
        LabUI.Box(a, "acc", LabTheme.Red).At(0, 0, cw, 3);
        LabUI.Label(a, "b",
            "Thinking three days and saying six is the most common estimating habit there is, and it works exactly " +
            "once.\n\n" +
            "<b>The moment anybody notices, none of your numbers are trusted again</b> - including the honest ones, " +
            "which is the part that costs you.\n\n" +
            "<b>Say the buffer out loud instead:</b>  \"three days of work, plus two for bugs and polish.\"  That is " +
            "the same six days, and it is a number somebody can plan around and challenge - which is what makes it " +
            "an estimate rather than a negotiating position.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);

        var b = LabUI.Card(Root, "L", "Habit two: say it the day you know", cw + 24f, 452, cw, 328);
        LabUI.Box(b, "acc", LabTheme.Amber).At(0, 0, cw, 3);
        LabUI.Label(b, "b",
            "The worst possible moment to learn something is late is the day it was due.\n\n" +
            "<b>Say it the day you first suspect it</b>, even if you are not certain. Four days of warning is a " +
            "scheduling problem somebody can solve; four hours is a crisis with your name on it.\n\n" +
            "This is what people mean by being reliable, and it is not about being fast. <b>A person whose estimates " +
            "are honest and whose bad news is early is worth more than a person who is quicker and neither.</b>",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop, cw - 56, 240);
    }
}
